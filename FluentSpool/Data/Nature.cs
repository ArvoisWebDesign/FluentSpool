using System.ComponentModel.DataAnnotations;

namespace FluentSpool.Data
{
    public class Nature
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
    }
}
