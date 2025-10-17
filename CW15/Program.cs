using CW15.DTOs;
using CW15.Entities;
using CW15.Infrastructure;
using CW15.Infrastructure.Repositories;
using Microsoft.IdentityModel.Tokens;

namespace CW15
{
    internal class Program
    {
        private static readonly ProductRepository _productRepo = new ProductRepository();

        static void Main(string[] args)
        {
            var dto = new ProductSearchDto();

            Console.WriteLine("=== Product Search ===\n");

            // --- Filters ---
            Console.Write("Enter Name (or leave empty): ");
            dto.Name = Console.ReadLine();

            Console.Write("Enter Min Price (or leave empty): ");
            if (decimal.TryParse(Console.ReadLine(), out var minP))
                dto.MinPrice = minP;

            Console.Write("Enter Max Price (or leave empty): ");
            if (decimal.TryParse(Console.ReadLine(), out var maxP))
                dto.MaxPrice = maxP;

            Console.Write("Enter Category Name (or leave empty): ");
            dto.CategoryName = Console.ReadLine();

            Console.Write("Enter Color (or leave empty): ");
            dto.Color = Console.ReadLine();

            Console.Write("Enter Brand (or leave empty): ");
            dto.Brand = Console.ReadLine();

            Console.Write("Enter Category Id (or leave empty): ");
            if (int.TryParse(Console.ReadLine(), out var catId))
                dto.CategoryId = catId;

            // --- Sorting ---
            Console.WriteLine("\nEnter sorting fields (Price / Name / Stock). Leave empty to stop.");
            while (true)
            {
                Console.Write("Sort by: ");
                var sortBy = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(sortBy)) break;

                Console.Write("Descending? (y/n): ");
                var desc = Console.ReadLine()?.Trim().ToLower() == "y";

                dto.Sort.Add(new ProductSortDto
                {
                    SortBy = sortBy,
                    IsDescending = desc
                });
            }

            // --- Pagination ---
            Console.Write("\nEnter Page Number (default 1): ");
            if (int.TryParse(Console.ReadLine(), out var pageNum))
                dto.PageNumber = pageNum;

            Console.Write("Enter Page Size (default 10): ");
            if (int.TryParse(Console.ReadLine(), out var pageSize))
                dto.PageSize = pageSize;

            // --- Search Execution ---
            var (items, totalCount) = _productRepo.SearchProducts(dto);

            // --- Display Results ---
            Console.WriteLine("\n=== Search Results ===");
            if (items.Any())
            {
                foreach (var p in items)
                {
                    Console.WriteLine($"{p.Name} | {p.Brand} | {p.Color} | {p.Price:C} | Stock: {p.Stock} | Category: {p.Category?.Name}");
                }

                Console.WriteLine($"\nTotal Products Found: {totalCount}");
                Console.WriteLine($"Showing Page {dto.PageNumber} of {Math.Ceiling((double)totalCount / dto.PageSize)}");
            }
            else
            {
                Console.WriteLine("No products found matching the filters.");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }



    }
}

        







