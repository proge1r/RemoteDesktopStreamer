using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using SharedLibrary;

namespace DesktopServer
{
    public class FrameReceiver
    {
        private TcpListener _listener;
        public bool IsRunning { get; private set; }

        public async Task StartAsync(Action<Image> onFrameReceived)
        {
            _listener = new TcpListener(IPAddress.Any, NetworkConfig.Port);
            _listener.Start();
            IsRunning = true;

            while (IsRunning)
            {
                try
                {
                    using (TcpClient client = await _listener.AcceptTcpClientAsync())
                    using (NetworkStream stream = client.GetStream())
                    {
                        while (client.Connected && IsRunning)
                        {
                            byte[] sizeBuffer = new byte[4];
                            int read = await stream.ReadAsync(sizeBuffer, 0, 4);
                            if (read < 4) break;

                            int dataSize = BitConverter.ToInt32(sizeBuffer, 0);

                            byte[] imageBuffer = new byte[dataSize];
                            int offset = 0;
                            while (offset < dataSize)
                            {
                                int currentRead = await stream.ReadAsync(imageBuffer, offset, dataSize - offset);
                                if (currentRead == 0) break;
                                offset += currentRead;
                            }

                            using (MemoryStream ms = new MemoryStream(imageBuffer))
                            {
                                Image frame = Image.FromStream(ms);
                                onFrameReceived?.Invoke(frame);
                            }
                        }
                    }
                }
                catch (Exception) { }
            }
        }

        public void Stop() => IsRunning = false;
    }
}