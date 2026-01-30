namespace violinanalysis.Models
{
    public class ScoreDocument
    {
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public int PageCount { get; set; }
        public DateTime ImportedDate { get; set; }
    }
}
