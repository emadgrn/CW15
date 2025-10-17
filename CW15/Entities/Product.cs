using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CW15.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Color { get; set; }
        public string Brand { get; set; }
        public int Stock { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }



    // public class SearchProductDto
    // {
    //     public string? Name { get; set; }
    //     public double? MinPrice { get; set; }
    //     public double? MaxPrice { get; set; }
    //     public int? CategoryId { get; set; }
    //     public string? CategoryName { get; set; }
    //     public string? Color { get; set; }
    //     public string? Brand { get; set; }
    //     public int? MinStock { get; set; }
    // }

    // public class ProductDto
    // {
    //     public int Id { get; set; }
    //     public string Name { get; set; }
    //     public double Price { get; set; }
    //     public string Color { get; set; }
    //     public string Brand { get; set; }
    //     public int Stock { get; set; }
    //     public string CategoryName { get; set; }
    //     public List<SortInfoDto> SortInfoDto { get; set; }
    // }
    //
    // public class SortInfoDto
    // {
    //     public bool IsPriceSorted { get; set; }
    //     public bool IsPriceSortingDecsending { get; set; }
    //     public bool IsNameSorted { get; set; }
    // }


    
}
