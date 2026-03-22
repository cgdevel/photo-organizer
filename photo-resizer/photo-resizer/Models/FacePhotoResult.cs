namespace photo_resizer.Models
{
    public class FacePhotoResult
    {
        public string OriginalFilePath { get; set; } = "";
        public string ResizedFilePath { get; set; } = "";
        public int FaceCount { get; set; }
        public float[]? Embedding { get; set; }
    }
}
