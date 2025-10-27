namespace ResumeAnalyzerAI.Models
{
    public class ResumeResult
    {
        public string CandidateName { get; set; } = "";
        public string TargetRole { get; set; } = "";
        public List<string> MatchedSkills { get; set; } = new();
        public List<string> MissingSkills { get; set; } = new();
        public double FitPercentage { get; set; }
    }
}
