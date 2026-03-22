using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace photo_resizer.Services
{
    public class ImageResizeService
    {
        public string ResizeImage(string inputPath, string resizedFolder, int maxWidth, int maxHeight)
        {
            Directory.CreateDirectory(resizedFolder);

            string fileName = Path.GetFileName(inputPath);
            string outputPath = Path.Combine(resizedFolder, fileName);

            using Image image = Image.Load(inputPath);

            image.Mutate(x =>
            {
                x.Resize(new ResizeOptions
                {
                    Size = new Size(maxWidth, maxHeight),
                    Mode = ResizeMode.Max
                });
            });

            image.Save(outputPath);
            return outputPath;
        }
    }
}
