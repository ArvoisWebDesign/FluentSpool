using System.Text.RegularExpressions;

namespace FluentSpool.Data
{
    public class Spool
    {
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
        public Nature? Nature { get; set; }
        public required ApplicationUser ApplicationUser { get; set; }
    }
}
