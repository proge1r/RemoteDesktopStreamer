using System;
using System.Drawing;
using System.Windows.Forms;
using SharedLibrary;

namespace DesktopServer
{
    public partial class ServerForm : Form
    {
        private readonly FrameReceiver _receiver;

        public ServerForm()
        {
            InitializeComponent();

            // Если PictureBox создан в дизайнере с именем pbDesktop, 
            // этот код просто подстроит его под окно.
            if (pbDesktop != null)
            {
                pbDesktop.SizeMode = PictureBoxSizeMode.StretchImage;
                pbDesktop.Dock = DockStyle.Fill;
            }

            _receiver = new FrameReceiver();
            this.Load += ServerForm_Load;
        }

        private async void ServerForm_Load(object? sender, EventArgs e)
        {
            try
            {
                await _receiver.StartAsync(frame =>
                {
                    if (pbDesktop != null && !pbDesktop.IsDisposed)
                    {
                        if (pbDesktop.InvokeRequired)
                        {
                            pbDesktop.Invoke(new Action(() => UpdateDisplay(frame)));
                        }
                        else
                        {
                            UpdateDisplay(frame);
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Server Error: " + ex.Message);
            }
        }

        private void UpdateDisplay(Image frame)
        {
            // Добавь эту строку в начало метода
            if (frame == null || pbDesktop == null) return;

            var oldImage = pbDesktop.Image;
            pbDesktop.Image = frame;
            oldImage?.Dispose();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _receiver.Stop();
            base.OnFormClosing(e);
        }
    }
}