namespace ResumeAnalyzerAI.Models
{
    public class JobRole
    {
        public string RoleName { get; set; } = "";
        public List<string> RequiredSkills { get; set; } = new();
    }
}
