using System;
using System.Windows.Forms;

namespace SkillGeneratorApp {
    internal static class Program {
        /// <summary>
        /// 應用程式主要進入點。
        /// </summary>
        [STAThread]
        static void Main() {
            // High DPI（System Aware）在 .NET Framework 4.8 由 app.manifest 宣告，
            // 而非 Application.SetHighDpiMode()（該 API 僅存在於 .NET Core 3.0+）。
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ThreadException += (s, e) => {
                MessageBox.Show("發生未預期的錯誤：" + e.Exception.Message, "錯誤",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            };
            Application.Run(new MainForm());
        }
    }
}