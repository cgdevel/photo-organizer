namespace photo_resizer.Models
{
    public class AppSettings
    {
        public string InputFolder { get; set; } = "";
        public string OutputFolder { get; set; } = "";
        public int MaxWidth { get; set; } = 1280;
        public int MaxHeight { get; set; } = 1280;
        public bool IncludeSubfolders { get; set; } = false;
        public double SimilarityThreshold { get; set; } = 0.60;
        public bool CopyInsteadOfMove { get; set; } = true;
    }
}
