using System.ComponentModel.DataAnnotations;

namespace DBUnoescII.Models
{
    public class Flower
    {
        [Key]
        public int ID { get; set; }
        public string? Name { get; set; }

        public List<Flower>? FlowerClientss { get; set; }
    }
}
