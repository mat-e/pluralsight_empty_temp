using Microsoft.EntityFrameworkCore.Metadata;

namespace pluralsight_empty_temp.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        // nav prop
        public List<Pie> Pie { get; set; } = new();
    }
}
