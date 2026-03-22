using FaceAiSharp;
using photo_resizer.Models;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System.Linq;

namespace photo_resizer.Services
{
    public class FaceAnalysisService
    {
        private readonly IFaceDetector _faceDetector;
        private readonly IFaceEmbeddingsGenerator _faceEmbeddingsGenerator;

        public FaceAnalysisService(
            IFaceDetector faceDetector,
            IFaceEmbeddingsGenerator faceEmbeddingsGenerator)
        {
            _faceDetector = faceDetector;
            _faceEmbeddingsGenerator = faceEmbeddingsGenerator;
        }

        public FacePhotoResult Analyze(string originalPath, string resizedPath)
        {
            using var image = Image.Load<Rgb24>(resizedPath);

            var faces = _faceDetector.DetectFaces(image);

            var result = new FacePhotoResult
            {
                OriginalFilePath = originalPath,
                ResizedFilePath = resizedPath,
                FaceCount = faces.Count
            };

            if (faces.Count == 1)
            {
                var face = faces.First();

                result.Embedding = _faceEmbeddingsGenerator.GenerateEmbedding(
                    image
                );
            }

            return result;
        }
    }
}
