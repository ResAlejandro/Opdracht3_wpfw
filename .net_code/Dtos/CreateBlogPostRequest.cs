using System.ComponentModel.DataAnnotations;

namespace Opdracht3_wpfw.Dtos
{
    public class CreateBlogPostRequest
    {
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Text { get; set; } = string.Empty;

        public DateTime PublicationDate { get; set; }
    }
}