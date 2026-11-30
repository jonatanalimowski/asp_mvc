using ASPMVC.Models;

namespace ASPMVC.Service
{
    public class ProductRepository
    {
        private List<Product> _products = new() 
        { 
            new Product{Id = 1, Name = "Produkt1", Description = "Opis pierwszego produktu", Price=9.99m, Category = "Kategoria1", Stock = 1},
            new Product{Id = 2, Name = "Produkt2", Description = "Opis drugiego produktu", Price=3.50m, Category = "Kategoria2", Stock = 2},
            new Product{Id = 3, Name = "Produkt3", Description = "Opis trzeciego produktu", Price=10.0m, Category = "Kategoria3", Stock = 3},
            new Product{Id = 4, Name = "Produkt4", Description = "Opis czwartego produktu", Price=67.67m, Category = "Kategoria1", Stock = 4},
            new Product{Id = 5, Name = "Produkt5", Description = "Opis piątego produktu", Price=20.0m, Category = "Kategoria2", Stock = 5}
        };

        private int _nextId = 6;

        public List<Product> GetAll()
        {
            return _products;
        }

        public Product? GetById(int id)
        {
            return _products.FirstOrDefault(prod => prod.Id == id);
        }

        public void Add(Product product)
        {
            product.Id = _nextId++;
            _products.Add(product);
        }
    }
}
