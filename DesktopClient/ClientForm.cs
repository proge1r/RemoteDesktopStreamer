using System;
using System.Net.Sockets;
using System.Windows.Forms;
using SharedLibrary;

namespace DesktopClient
{
    public partial class ClientForm : Form
    {
        private ScreenCapturer _capturer = new ScreenCapturer();
        private bool _isStreaming = false;

        public ClientForm()
        {
            InitializeComponent();
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            _isStreaming = true;
            using (TcpClient client = new TcpClient())
            {
                try
                {
                    await client.ConnectAsync(NetworkConfig.DefaultIp, NetworkConfig.Port);
                    using (NetworkStream stream = client.GetStream())
                    {
                        while (_isStreaming)
                        {
                            byte[] screenData = _capturer.GetScreenAsByteArray();
                            byte[] sizeData = BitConverter.GetBytes(screenData.Length);

                            // Send size then image
                            await stream.WriteAsync(sizeData, 0, sizeData.Length);
                            await stream.WriteAsync(screenData, 0, screenData.Length);

                            // Interval between frames (e.g., 100ms for ~10 FPS)
                            await Task.Delay(100);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}