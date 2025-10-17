using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CW15.DTOs
{
    public class ProductSearchDto
    {
        public string? Name { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? Color { get; set; }
        public string? Brand { get; set; }
        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }

        // Multiple sort levels supported (Price, Name, Stock, etc.)
        public List<ProductSortDto> Sort { get; set; } = new();

        // Pagination
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class ProductSortDto
    {
        public string? SortBy { get; set; }           // "price", "name", "stock"
        public bool IsDescending { get; set; } = false;
    }
}
