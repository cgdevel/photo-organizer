namespace photo_resizer.Models
{
    public class FacePhotoResult
    {
        public string FilePath { get; set; } = "";
        public int FaceCount { get; set; }
        public float[]? Embedding { get; set; }
    }
}
