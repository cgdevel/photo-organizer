using photo_resizer.Models;
using photo_resizer.Services;
using FaceAiSharp;

internal class Program
{
    private static async Task Main(string[] args)
    {
        var settings = new AppSettings
        {
            InputFolder = "",
            OutputFolder = "",
            MaxWidth = 2048,
            MaxHeight = 2048,
            IncludeSubfolders = true,
            SimilarityThreshold = 0.60,
            CopyInsteadOfMove = true
        };

        if (args.Length > 0)
        {
            settings.InputFolder = args[0];
        }
        else
        {
            Console.WriteLine("Ruta Origen:");
            settings.InputFolder = Console.ReadLine();
        }

        if (string.IsNullOrEmpty(settings.InputFolder))
        {
            Console.WriteLine("No se indicó la carpeta de las fotos.");
            return;
        }

        settings.OutputFolder = settings.InputFolder + "\\resize";

        if (!Directory.Exists(settings.InputFolder))
        {
            Console.WriteLine("La carpeta de origen no existe.");
            return;
        }

        Directory.CreateDirectory(settings.OutputFolder);

        // Si FaceAiSharpBundleFactory no existe, debes crear esta clase o instalar el paquete que la contiene.
        // Si el nombre correcto es otro (por ejemplo, FaceAiSharpFactory), reemplázalo aquí.
        var faceDetector = FaceAiSharpBundleFactory.CreateFaceDetectorWithLandmarks();
        var faceEmbeddingsGenerator = FaceAiSharpBundleFactory.CreateFaceEmbeddingsGenerator();

        var resizeService = new ImageResizeService();
        var analysisService = new FaceAnalysisService(faceDetector, faceEmbeddingsGenerator);
        var groupingService = new FaceGroupingService(settings.SimilarityThreshold);
        var organizerService = new FileOrganizerService();

        var processor = new PhotoProcessorService(
                        resizeService,
                        analysisService,
                        groupingService,
                        organizerService);

        var summary = processor.Process(settings);

        Console.WriteLine();
        Console.WriteLine("Proceso terminado.");
        Console.WriteLine($"Total: {summary.TotalFiles}");
        Console.WriteLine($"Sin rostro: {summary.NoFaceFiles}");
        Console.WriteLine($"Varios rostros: {summary.MultiFaceFiles}");
        Console.WriteLine($"Agrupadas: {summary.GroupedFiles}");
        Console.WriteLine($"Errores: {summary.ErrorFiles}");
    }
}