using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SkillGeneratorApp
{
    /// <summary>
    /// 代表要傳送給 Claude 的一張圖片（Base64 編碼）。
    /// </summary>
    public class ImageAttachment
    {
        /// <summary>Base64 編碼後的圖片內容（不含 data:xxx;base64, 前綴）。</summary>
        public string Base64Data { get; set; }

        /// <summary>圖片的 MIME 類型，例如 image/png、image/jpeg。</summary>
        public string MediaType { get; set; }
    }

    /// <summary>
    /// 簡易的 Anthropic /v1/messages API 呼叫封裝。
    /// </summary>
    public class AnthropicApiClient
    {
        private const string ApiUrl = "https://api.anthropic.com/v1/messages";
        private const string ApiVersion = "2023-06-01";

        private readonly string _apiKey;
        private readonly string _model;

        public AnthropicApiClient(string apiKey, string model)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
                throw new ArgumentException("API Key 不可為空白。", nameof(apiKey));
            if (string.IsNullOrWhiteSpace(model))
                throw new ArgumentException("Model 不可為空白。", nameof(model));

            _apiKey = apiKey.Trim();
            _model = model.Trim();
        }

        /// <summary>
        /// 傳送訊息給 Claude，可選擇附加一張圖片，回傳模型產生的純文字內容。
        /// </summary>
        /// <param name="systemPrompt">系統提示詞，用來設定角色與輸出格式規則。</param>
        /// <param name="userText">使用者要傳送的文字內容。</param>
        /// <param name="image">選擇性圖片附件；不需要時傳入 null。</param>
        /// <param name="maxTokens">回應的最大 token 數。</param>
        public async Task<string> SendMessageAsync(
            string systemPrompt,
            string userText,
            ImageAttachment image = null,
            int maxTokens = 4000)
        {
            var contentBlocks = new List<object>();

            if (image != null && !string.IsNullOrEmpty(image.Base64Data))
            {
                contentBlocks.Add(new
                {
                    type = "image",
                    source = new
                    {
                        type = "base64",
                        media_type = image.MediaType,
                        data = image.Base64Data
                    }
                });
            }

            contentBlocks.Add(new
            {
                type = "text",
                text = userText
            });

            var requestBody = new
            {
                model = _model,
                max_tokens = maxTokens,
                system = systemPrompt,
                messages = new object[]
                {
                    new
                    {
                        role = "user",
                        content = contentBlocks
                    }
                }
            };

            string json = JsonConvert.SerializeObject(requestBody);

            using (var httpClient = new HttpClient())
            {
                httpClient.Timeout = TimeSpan.FromMinutes(5);
                httpClient.DefaultRequestHeaders.Add("x-api-key", _apiKey);
                httpClient.DefaultRequestHeaders.Add("anthropic-version", ApiVersion);

                using (var content = new StringContent(json, Encoding.UTF8, "application/json"))
                {
                    HttpResponseMessage response;
                    try
                    {
                        response = await httpClient.PostAsync(ApiUrl, content).ConfigureAwait(false);
                    }
                    catch (HttpRequestException ex)
                    {
                        throw new ApplicationException("無法連線到 Anthropic API，請確認網路連線設定：" + ex.Message, ex);
                    }

                    string responseText = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                    if (!response.IsSuccessStatusCode)
                    {
                        string errorDetail = TryExtractErrorMessage(responseText) ?? responseText;
                        throw new ApplicationException(
                            $"Claude API 呼叫失敗（HTTP {(int)response.StatusCode}）：{errorDetail}");
                    }

                    return ExtractTextFromResponse(responseText);
                }
            }
        }

        /// <summary>
        /// 從 Anthropic API 的 JSON 回應中取出所有 text 區塊並串接成單一字串。
        /// </summary>
        private static string ExtractTextFromResponse(string responseJson)
        {
            var root = JObject.Parse(responseJson);
            var contentArray = root["content"] as JArray;
            if (contentArray == null)
                return string.Empty;

            var sb = new StringBuilder();
            foreach (var block in contentArray)
            {
                if ((string)block["type"] == "text")
                {
                    sb.Append((string)block["text"]);
                }
            }
            return sb.ToString();
        }

        private static string TryExtractErrorMessage(string responseJson)
        {
            try
            {
                var root = JObject.Parse(responseJson);
                return (string)root["error"]?["message"];
            }
            catch
            {
                return null;
            }
        }
    }
}
