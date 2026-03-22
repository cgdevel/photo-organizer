namespace photo_resizer.Models
{
    public class FaceGroup
    {
        public string GroupName { get; set; } = "";
        public List<float[]> Embeddings { get; set; } = new();
    }
}
