using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.IO;

namespace DesktopClient
{
    public class ScreenCapturer
    {
        public byte[] GetScreenAsByteArray()
        {
            // Берем основной экран. Если его нет — выдаем ошибку.
            var primaryScreen = Screen.PrimaryScreen ?? throw new Exception("Primary screen not found");
            Rectangle bounds = primaryScreen.Bounds;

            using (Bitmap bitmap = new Bitmap(bounds.Width, bounds.Height))
            {
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    // Делаем снимок экрана
                    g.CopyFromScreen(Point.Empty, Point.Empty, bounds.Size);
                }

                using (MemoryStream ms = new MemoryStream())
                {
                    // Сжимаем в JPEG (качество по умолчанию)
                    bitmap.Save(ms, ImageFormat.Jpeg);
                    return ms.ToArray();
                }
            }
        }
    }
}