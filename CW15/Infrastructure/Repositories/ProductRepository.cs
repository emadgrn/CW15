using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CW15.DTOs;
using CW15.Entities;
using Microsoft.EntityFrameworkCore;

namespace CW15.Infrastructure.Repositories
{
    public class ProductRepository
    {
        private readonly AppDbContext _db;
        public ProductRepository()
        {
            _db = new AppDbContext();
        }


        public (List<Product> Items, int TotalCount) SearchProducts(ProductSearchDto filter)
        {
            var query = _db.Products
                .Include(p => p.Category)
                .AsQueryable();

            // === Filtering ===
            if (!string.IsNullOrEmpty(filter.Name))
                query = query.Where(p => p.Name.Contains(filter.Name));

            if (filter.MinPrice.HasValue)
                query = query.Where(p => p.Price >= filter.MinPrice.Value);

            if (filter.MaxPrice.HasValue)
                query = query.Where(p => p.Price <= filter.MaxPrice.Value);

            if (!string.IsNullOrEmpty(filter.Color))
                query = query.Where(p => p.Color == filter.Color);

            if (!string.IsNullOrEmpty(filter.Brand))
                query = query.Where(p => p.Brand == filter.Brand);

            if (filter.CategoryId.HasValue)
                query = query.Where(p => p.CategoryId == filter.CategoryId.Value);

            if (!string.IsNullOrEmpty(filter.CategoryName))
                query = query.Where(p => p.Category != null &&
                                         p.Category.Name.Contains(filter.CategoryName));



            // === Sorting ===
            if (filter.Sort != null && filter.Sort.Count > 0)
            {
                IOrderedQueryable<Product>? orderedQuery = null;

                for (int i = 0; i < filter.Sort.Count; i++)
                {
                    var sort = filter.Sort[i];

                    if (i == 0)
                    {
                        // First sort — use OrderBy
                        orderedQuery = sort.SortBy?.ToLower() switch
                        {
                            "price" => sort.IsDescending ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
                            "name" => sort.IsDescending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
                            "stock" => sort.IsDescending ? query.OrderByDescending(p => p.Stock) : query.OrderBy(p => p.Stock),
                            _ => query.OrderBy(p => p.Id)
                        };
                    }
                    else
                    {
                        // Additional sorts — use ThenBy
                        orderedQuery = sort.SortBy?.ToLower() switch
                        {
                            "price" => sort.IsDescending ? orderedQuery!.ThenByDescending(p => p.Price) : orderedQuery!.ThenBy(p => p.Price),
                            "name" => sort.IsDescending ? orderedQuery!.ThenByDescending(p => p.Name) : orderedQuery!.ThenBy(p => p.Name),
                            "stock" => sort.IsDescending ? orderedQuery!.ThenByDescending(p => p.Stock) : orderedQuery!.ThenBy(p => p.Stock),
                            _ => orderedQuery
                        };
                    }
                }

                query = orderedQuery!;
            }

            // === Pagination ===
            var totalCount = query.Count();

            var items = query
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToList();

            return (items, totalCount);
        }


    }
}
