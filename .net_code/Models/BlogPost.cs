namespace Opdracht3_wpfw.Models
{
    public class BlogPost
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Text { get; set; } = string.Empty;

        public DateTime PublicationDate { get; set; }
    }
}
