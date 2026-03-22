using photo_resizer.Models;

namespace photo_resizer.Services
{
    public class PhotoProcessorService
    {
        private readonly ImageResizeService _imageResizeService;
        private readonly FaceAnalysisService _faceAnalysisService;
        private readonly FaceGroupingService _faceGroupingService;
        private readonly FileOrganizerService _fileOrganizerService;

        public PhotoProcessorService(
            ImageResizeService imageResizeService,
            FaceAnalysisService faceAnalysisService,
            FaceGroupingService faceGroupingService,
            FileOrganizerService fileOrganizerService)
        {
            _imageResizeService = imageResizeService;
            _faceAnalysisService = faceAnalysisService;
            _faceGroupingService = faceGroupingService;
            _fileOrganizerService = fileOrganizerService;
        }

        public ProcessSummary Process(AppSettings settings)
        {
            var summary = new ProcessSummary();

            string resizedFolder = Path.Combine(settings.OutputFolder, "_resized_temp");

            var searchOption = settings.IncludeSubfolders
                ? SearchOption.AllDirectories
                : SearchOption.TopDirectoryOnly;

            var allowedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".bmp", ".webp"
        };

            var files = Directory
                .GetFiles(settings.InputFolder, "*.*", searchOption)
                .Where(f => allowedExtensions.Contains(Path.GetExtension(f)))
                .ToList();

            summary.TotalFiles = files.Count;

            foreach (var file in files)
            {
                try
                {
                    Console.WriteLine($"Procesando: {Path.GetFileName(file)}");

                    string resizedPath = _imageResizeService.ResizeImage(
                        file,
                        resizedFolder,
                        settings.MaxWidth,
                        settings.MaxHeight);

                    var analysis = _faceAnalysisService.Analyze(file, resizedPath);

                    if (analysis.FaceCount == 0)
                    {
                        _fileOrganizerService.SaveToCategory(
                            file,
                            settings.OutputFolder,
                            "SinRostro",
                            settings.CopyInsteadOfMove);

                        summary.NoFaceFiles++;
                        continue;
                    }

                    if (analysis.FaceCount > 1)
                    {
                        _fileOrganizerService.SaveToCategory(
                            file,
                            settings.OutputFolder,
                            "VariosRostros",
                            settings.CopyInsteadOfMove);

                        summary.MultiFaceFiles++;
                        continue;
                    }

                    if (analysis.Embedding is null)
                    {
                        summary.ErrorFiles++;
                        continue;
                    }

                    string groupName = _faceGroupingService.AssignGroup(analysis.Embedding);

                    _fileOrganizerService.SaveToCategory(
                        file,
                        settings.OutputFolder,
                        groupName,
                        settings.CopyInsteadOfMove);

                    summary.GroupedFiles++;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error con {Path.GetFileName(file)}: {ex.Message}");
                    summary.ErrorFiles++;
                }
            }

            if (Directory.Exists(resizedFolder))
            {
                Directory.Delete(resizedFolder, true);
            }

            return summary;

        }
    }
}