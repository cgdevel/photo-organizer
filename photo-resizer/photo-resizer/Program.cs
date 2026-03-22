using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Processing;

internal class Program
{
    private static async Task Main(string[] args)
    {
        string carpetaOrigen = "";
        string carpetaDestino = "";

        if (args.Length > 0)
        {
            carpetaOrigen = args[0];
        }
        else
        {
            Console.WriteLine("Ruta Origen:");
            carpetaOrigen = Console.ReadLine();
        }

        if (string.IsNullOrEmpty(carpetaOrigen))
        {
            Console.WriteLine("No se indicó la carpeta de las fotos.");
            return;
        }


        carpetaDestino = carpetaOrigen + "\\reizer";

        int anchoMaximo = 2048;
        int altoMaximo = 2048;
        int calidadJpeg = 90;

        if (!Directory.Exists(carpetaOrigen))
        {
            Console.WriteLine("La carpeta de origen no existe.");
            return;
        }

        Directory.CreateDirectory(carpetaDestino);

        string[] extensionesPermitidas = [".jpg", ".jpeg", ".png", ".bmp", ".webp"];

        var archivos = Directory
            .GetFiles(carpetaOrigen)
            .Where(a => extensionesPermitidas.Contains(Path.GetExtension(a).ToLower()))
            .ToList();

        if (archivos.Count == 0)
        {
            Console.WriteLine("No se encontraron imágenes.");
            return;
        }

        foreach (var archivo in archivos)
        {
            try
            {
                using Image image = Image.Load(archivo);

                image.Mutate(x =>
                {
                    x.Resize(new ResizeOptions
                    {
                        Size = new Size(anchoMaximo, altoMaximo),
                        Mode = ResizeMode.Max
                    });
                });

                string nombreArchivo = Path.GetFileNameWithoutExtension(archivo);
                string extension = Path.GetExtension(archivo).ToLower();
                string rutaSalida = Path.Combine(carpetaDestino, $"{nombreArchivo}_resize{extension}");

                if (extension == ".jpg" || extension == ".jpeg")
                {
                    await image.SaveAsJpegAsync(rutaSalida, new JpegEncoder
                    {
                        Quality = calidadJpeg
                    });
                }
                else
                {
                    await image.SaveAsync(rutaSalida);
                }

                Console.WriteLine($"OK: {Path.GetFileName(archivo)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error con {Path.GetFileName(archivo)}: {ex.Message}");
            }
        }

        Console.WriteLine("Proceso terminado.");
    }
}