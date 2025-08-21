using System.Runtime.InteropServices;

namespace KeycodeView
{
    public partial class MainForm : Form
    {
        const int KEY_PRESS = 256;
        const int KEY_RELEASE = 257;
        Hook hook;
        public MainForm()
        {
            InitializeComponent();
            hook = new Hook();
        }


        int HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            switch ((int)wParam)
            {
                case KEY_PRESS:
                    richTextBox1.AppendText($"[{DateTime.Now:HHmmss.fff}] Code: 0x{(short)Marshal.ReadInt32(lParam):X}  (Keyname: {(Keys)(short)Marshal.ReadInt32(lParam)}) pressed.\n");
                    break;
                case KEY_RELEASE:
                    richTextBox1.AppendText($"[{DateTime.Now:HHmmss.fff}] Code: 0x{(short)Marshal.ReadInt32(lParam):X}  (Keyname: {(Keys)(short)Marshal.ReadInt32(lParam)}) released.\n");
                    break;
            }

            // 1を戻すとフックしたキーが捨てられる
            return 1;
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
        }

        private void HookStartButton_Click(object sender, EventArgs e)
        {
            hook.SetHook(HookCallback);
            richTextBox1.AppendText("Hook start.\n");
        }

        private void HookEndButton_Click(object sender, EventArgs e)
        {
            hook.HookEnd();
            richTextBox1.AppendText("Hook end.\n");
        }
    }
}
