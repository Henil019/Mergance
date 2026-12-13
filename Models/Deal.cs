using System.ComponentModel.DataAnnotations;

namespace Mergance.Models
{
    public class Deal
    {
        public int Id { get; set; }

        [Required]
        public string DealName { get; set; }

        public string DealType { get; set; }

        public string Industry { get; set; }

        public string Description { get; set; }

        public DateTime CreatedDate { get; set; }

    }
}
