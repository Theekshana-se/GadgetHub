using GadgetHub.Core.Entities;
using GadgetHub.Core.Interfaces;

namespace GadgetHub.Application.Services;

public class ProductService : IProductService
{
    private static readonly List<Product> _products = new()
    {
        new Product 
        { 
            Id = Guid.Parse("d28888e9-2ce9-4fa8-b9a6-b5d84869502b"), 
            Name = "iPhone 15 Pro", 
            Price = 999, 
            Description = "Titanium design, A17 Pro chip.", 
            ImageUrl = "https://images.unsplash.com/photo-1695048133142-1a20484d2569?auto=format&fit=crop&q=80&w=300&h=300" 
        },
        new Product 
        { 
            Id = Guid.Parse("f47ac10b-58cc-4372-a567-0e02b2c3d479"), 
            Name = "MacBook Air M2", 
            Price = 1199, 
            Description = "Supercharged by M2. Strikingly thin.", 
            ImageUrl = "https://images.unsplash.com/photo-1611186871348-b1ce696e52c9?auto=format&fit=crop&q=80&w=300&h=300" 
        },
        new Product 
        { 
            Id = Guid.Parse("8675309b-a456-4266-993a-97733221c70e"), 
            Name = "Sony WH-1000XM5", 
            Price = 349, 
            Description = "Industry-leading noise cancellation.", 
            ImageUrl = "https://images.unsplash.com/photo-1618366712010-f4ae9c647dcb?auto=format&fit=crop&q=80&w=300&h=300" 
        },
        new Product 
        { 
            Id = Guid.Parse("90d61b8f-1234-4567-89ab-cdef01234567"), 
            Name = "Samsung S24 Ultra", 
            Price = 1299, 
            Description = "Galaxy AI is here.", 
            ImageUrl = "https://images.unsplash.com/photo-1610945415295-d9bbf067e59c?auto=format&fit=crop&q=80&w=300&h=300" 
        },
        new Product 
        { 
            Id = Guid.Parse("a1b2c3d4-e5f6-7890-1234-567890abcdef"), 
            Name = "iPad Pro M4", 
            Price = 999, 
            Description = "The ultimate iPad experience.", 
            ImageUrl = "https://images.unsplash.com/photo-1544244015-0df4b3ffc6b0?auto=format&fit=crop&q=80&w=300&h=300"
        },
        new Product 
        { 
            Id = Guid.Parse("b2c3d4e5-f678-9012-3456-7890abcdef12"), 
            Name = "Apple Watch Ultra 2", 
            Price = 799, 
            Description = "Rugged. Capable. Built for potential.", 
            ImageUrl = "https://images.unsplash.com/photo-1546868871-7041f2a55e12?auto=format&fit=crop&q=80&w=300&h=300"
        },
        new Product 
        { 
            Id = Guid.Parse("c3d4e5f6-7890-1234-5678-90abcdef1234"), 
            Name = "Nintendo Switch OLED", 
            Price = 349, 
            Description = "7-inch OLED screen. Play anytime, anywhere.", 
            ImageUrl = "https://images.unsplash.com/photo-1578303512597-8147061c2c0e?auto=format&fit=crop&q=80&w=300&h=300"
        },
        new Product 
        { 
            Id = Guid.Parse("d4e5f678-9012-3456-7890-abcdef123456"), 
            Name = "GoPro Hero 12", 
            Price = 399, 
            Description = "Incredible image quality + stabilization.", 
            ImageUrl = "https://images.unsplash.com/photo-1564466013183-b596d112d622?auto=format&fit=crop&q=80&w=300&h=300"
        }
    };

    public Task<List<Product>> GetAllProductsAsync()
    {
        return Task.FromResult(_products);
    }

    public Task<Product?> GetProductByIdAsync(Guid id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        return Task.FromResult(product);
    }
}
