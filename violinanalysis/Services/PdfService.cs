using System.IO;
using System.Windows.Media.Imaging;
using Docnet.Core;
using Docnet.Core.Models;

namespace violinanalysis.Services
{
    public class PdfService
    {
        public int GetPageCount(string filePath)
        {
            using var docReader = DocLib.Instance.GetDocReader(filePath, new PageDimensions(1080, 1920));
            return docReader.GetPageCount();
        }

        public BitmapImage RenderPage(string filePath, int pageIndex, int width = 1080)
        {
            using var docReader = DocLib.Instance.GetDocReader(filePath, new PageDimensions(width, width * 2));
            using var pageReader = docReader.GetPageReader(pageIndex);

            var rawBytes = pageReader.GetImage();
            var width_actual = pageReader.GetPageWidth();
            var height = pageReader.GetPageHeight();

            var bitmap = new BitmapImage();
            using (var stream = new MemoryStream())
            {
                var stride = width_actual * 4;
                var bitmapSource = BitmapSource.Create(
                    width_actual,
                    height,
                    96,
                    96,
                    System.Windows.Media.PixelFormats.Bgra32,
                    null,
                    rawBytes,
                    stride);

                var encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(bitmapSource));
                encoder.Save(stream);
                stream.Position = 0;

                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.StreamSource = stream;
                bitmap.EndInit();
                bitmap.Freeze();
            }

            return bitmap;
        }

        public List<BitmapImage> RenderAllPages(string filePath)
        {
            var pages = new List<BitmapImage>();
            var pageCount = GetPageCount(filePath);

            for (int i = 0; i < pageCount; i++)
            {
                pages.Add(RenderPage(filePath, i));
            }

            return pages;
        }
    }
}
