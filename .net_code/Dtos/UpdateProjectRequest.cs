using System.ComponentModel.DataAnnotations;

namespace Opdracht3_wpfw.Dtos
{
    public class UpdateProjectRequest
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = string.Empty;

        [Required]
        public string GitHubUrl { get; set; } = string.Empty;

        public DateTime Date { get; set; }
    }
}