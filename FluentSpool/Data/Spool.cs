using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FluentSpool.Data
{
    public class Spool
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Reference { get; set; }
        public double OuterDiameter { get; set; }
        public double InnerDiameter { get; set; }
        public double CentralAxisDiameter { get; set; }
        public double OuterWidth { get; set; }
        public double InnerWidth { get; set; }
        public double Weight { get; set; }
        public double MaxWeight { get; set; }

        [ForeignKey("Nature")]
        [Required]
        public int NatureId { get; set; }
        public Nature? Nature { get; set; }

        [ForeignKey("ApplicationUser")]
        public string? ApplicationUserId { get; set; }
        public ApplicationUser? ApplicationUser { get; set; }
    }
}
