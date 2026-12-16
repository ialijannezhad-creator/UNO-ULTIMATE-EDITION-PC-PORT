using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace IliyaGames.UltimateUNO
{
    public sealed class GameForm : Form
    {
        private readonly WebView2 browser;
        private bool fullScreen;
        private FormBorderStyle previousBorder;
        private FormWindowState previousState;
        private string previousTitle;

        public GameForm()
        {
            Text = "ULTIMATE UNO · ILIYA GAMES";
            StartPosition = FormStartPosition.CenterScreen;
            Width = 1280;
            Height = 800;
            MinimumSize = new System.Drawing.Size(900, 600);
            BackColor = System.Drawing.Color.FromArgb(10, 12, 18);
            KeyPreview = true;
            browser = new WebView2 { Dock = DockStyle.Fill, AllowExternalDrop = false };
            Controls.Add(browser);
            Load += async (s, e) => await InitializeGameAsync();
            KeyDown += HandleWindowKeys;
        }

        private async Task InitializeGameAsync()
        {
            string html = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Game", "index.html");
            if (!File.Exists(html))
            {
                MessageBox.Show("فایل بازی پیدا نشد:\n" + html, "ULTIMATE UNO", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            try
            {
                string data = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "IliyaGames", "UltimateUNO", "WebView2");
                Directory.CreateDirectory(data);
                var environment = await CoreWebView2Environment.CreateAsync(null, data);
                await browser.EnsureCoreWebView2Async(environment);
                browser.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
                browser.CoreWebView2.Settings.AreDevToolsEnabled = false;
                browser.CoreWebView2.Settings.IsStatusBarEnabled = false;
                browser.CoreWebView2.Settings.IsZoomControlEnabled = true;
                browser.CoreWebView2.Settings.AreBrowserAcceleratorKeysEnabled = true;
                browser.CoreWebView2.NewWindowRequested += (s, e) => { e.Handled = true; };
                browser.CoreWebView2.ProcessFailed += (s, e) =>
                    MessageBox.Show("موتور نمایش بازی با خطا روبه‌رو شد. برنامه را دوباره اجرا کن.", "ULTIMATE UNO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                browser.Source = new Uri(html);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "راه‌اندازی موتور WebView2 ناموفق بود.\n\nلطفاً WebView2 Runtime نسخه x86 را نصب کن و دوباره اجرا کن.\n\nجزئیات: " + ex.Message,
                    "نیاز به WebView2 Runtime",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Close();
            }
        }

        private void HandleWindowKeys(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F11)
            {
                ToggleFullScreen();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Escape && fullScreen)
            {
                ToggleFullScreen();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void ToggleFullScreen()
        {
            if (!fullScreen)
            {
                previousBorder = FormBorderStyle;
                previousState = WindowState;
                previousTitle = Text;
                FormBorderStyle = FormBorderStyle.None;
                WindowState = FormWindowState.Maximized;
                Text = "ULTIMATE UNO";
                fullScreen = true;
            }
            else
            {
                FormBorderStyle = previousBorder;
                WindowState = previousState;
                Text = previousTitle;
                fullScreen = false;
            }
        }
    }
}
