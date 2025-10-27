using System.Text.RegularExpressions;
using ResumeAnalyzerAI.Models;
using System.Text.Json;

namespace ResumeAnalyzerAI.Services
{
    public class SkillAnalyzer
    {
        private readonly List<JobRole> _roles;

        public SkillAnalyzer()
        {
            var json = File.ReadAllText("Data/JobRoles.json");
            _roles = JsonSerializer.Deserialize<List<JobRole>>(json) ?? new();
        }

        public ResumeResult Analyze(string resumeText, string targetRole)
        {
            var role = _roles.FirstOrDefault(r =>
                r.RoleName.Equals(targetRole, StringComparison.OrdinalIgnoreCase));

            if (role == null)
                throw new Exception("Role not found.");

            var textLower = resumeText.ToLower();
            var matched = role.RequiredSkills
                .Where(s => Regex.IsMatch(textLower, $@"\b{s.ToLower()}\b"))
                .ToList();

            var missing = role.RequiredSkills
                .Where(s => !matched.Contains(s))
                .ToList();

            var fit = (matched.Count * 100.0) / role.RequiredSkills.Count;

            return new ResumeResult
            {
                CandidateName = ExtractCandidateName(resumeText),
                TargetRole = role.RoleName,
                MatchedSkills = matched,
                MissingSkills = missing,
                FitPercentage = Math.Round(fit, 2)
            };
        }

        private string ExtractCandidateName(string text)
        {
            var lines = text.Split('\n').Select(l => l.Trim()).ToList();
            return lines.FirstOrDefault(l => l.Length > 2 && !l.Contains("@")) ?? "Unknown";
        }
    }
}
