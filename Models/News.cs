namespace Mergance.Models
{
    public class News
    {
        public int Id { get; set; }

        public int CompanyId { get; set; }

        public string Title { get; set; }

        public string Link { get; set; }

        public DateTime PublishedDate { get; set; }
        public string Signal { get; set; }

    }
}
