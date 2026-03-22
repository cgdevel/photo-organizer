namespace photo_resizer.Models
{
    public class ProcessSummary
    {
        public int TotalFiles { get; set; }
        public int NoFaceFiles { get; set; }
        public int MultiFaceFiles { get; set; }
        public int GroupedFiles { get; set; }
        public int ErrorFiles { get; set; }
    }
}
