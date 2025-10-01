using System.ComponentModel.DataAnnotations;

namespace DemoWebAPI4std.Models
{
    public class Issue
    {
        public int id { get; set; }
        [Required]
        public string title { get; set; }
        [Required]
        public string description { get; set; }
        public Priority priority { get; set; }
        public IssueType Issuetype { get; set; }
        public DateTime Creatat { get; set; }
        public DateTime? Completed { get; set; }

    }
    public enum Priority
    {
        Low, Medium, High
    }
    public enum IssueType
    {
        Feature, Documentation, Bug
    }
}
