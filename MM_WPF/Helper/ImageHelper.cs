using System.IO;
using System.Windows.Media.Imaging;

namespace MM_WPF.Helper
{
    public static class ImageHelper
    {
        public static BitmapImage? ByteArrayToImage(byte[]? bytes)
        {
            if (bytes == null || bytes.Length == 0)
                return null;

            try
            {
                using (var stream = new MemoryStream(bytes))
                {
                    var image = new BitmapImage();
                    image.BeginInit();
                    image.CacheOption = BitmapCacheOption.OnLoad;
                    image.StreamSource = stream;
                    image.EndInit();
                    image.Freeze(); // Make it cross-thread accessible
                    return image;
                }
            }
            catch
            {
                return null;
            }
        }
    }

}
