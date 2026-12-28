using ProductManagement.Application.Interfaces;
using ProductManagement.Domain.Entities;
using ProductManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using ProductManagement.Application.DTOs;
using ProductManagement.Application.Queries;

namespace ProductManagement.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ProductManagementDbContext _db;

    public ProductRepository(ProductManagementDbContext db)
    {
        _db = db;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _db.Products
            .Where(x => x.IsActive)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _db.Products
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Product> CreateAsync(Product product)
    {
        _db.Products.Add(product);

        await _db.SaveChangesAsync();

        return product;
    }

    public async Task<bool> UpdateAsync(Product product)
    {
        var existing = await _db.Products
            .FirstOrDefaultAsync(x => x.Id == product.Id);

        if (existing == null)
            return false;

        existing.Name = product.Name;
        existing.Description = product.Description;
        existing.Price = product.Price;
        existing.StockQuantity = product.StockQuantity;
        existing.ModifiedDate = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _db.Products
            .FirstOrDefaultAsync(x => x.Id == id);

        if (product == null)
            return false;

        _db.Products.Remove(product);

        await _db.SaveChangesAsync();

        return true;
    }


    public async Task<PagedResultDto<ProductDto>> SearchAsync(
        SearchProductsQuery query)
    {
        // Step 1: Start with active products
        var products = _db.Products
            .Where(p => p.IsActive)
            .AsQueryable();

        // Step 2: Search by product name
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            products = products.Where(p =>
                p.Name.Contains(query.Search));
        }

        // Step 3: Filter by minimum price
        if (query.MinPrice.HasValue)
        {
            products = products.Where(p =>
                p.Price >= query.MinPrice.Value);
        }

        // Step 4: Filter by maximum price
        if (query.MaxPrice.HasValue)
        {
            products = products.Where(p =>
                p.Price <= query.MaxPrice.Value);
        }

        // Step 5: Count records before pagination
        var totalRecords = await products.CountAsync();

        // Step 6: Sorting
        products = query.SortBy?.ToLower() switch
        {
            "name" => query.SortDescending
                ? products.OrderByDescending(p => p.Name)
                : products.OrderBy(p => p.Name),

            "price" => query.SortDescending
                ? products.OrderByDescending(p => p.Price)
                : products.OrderBy(p => p.Price),

            "stockquantity" => query.SortDescending
                ? products.OrderByDescending(p => p.StockQuantity)
                : products.OrderBy(p => p.StockQuantity),

            _ => products.OrderBy(p => p.Id)
        };

        // Step 7: Pagination
        var items = await products
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                StockQuantity = p.StockQuantity
            })
            .ToListAsync();

        // Step 8: Return paginated response
        return new PagedResultDto<ProductDto>
        {
            Items = items,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                (double)totalRecords / query.PageSize)
        };
    }

}
