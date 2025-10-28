using Microsoft.EntityFrameworkCore;
using Veebipood.Models;

namespace Veebipood.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Client> Clients => Set<Client>();
        public DbSet<ContactInfo> ContactInfos => Set<ContactInfo>();
        public DbSet<Address> Addresses => Set<Address>();
        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<InvoiceLine> InvoiceLines => Set<InvoiceLine>();
        public DbSet<PaymentStatus> PaymentStatuses => Set<PaymentStatus>();
    }

    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            if (context.Products.Any()) return; // Уже есть данные

            // Категории
            var categories = new[]
            {
                new Category { Name = "Elektroonika" },
                new Category { Name = "Riie" },
                new Category { Name = "Tooted" }
            };
            context.Categories.AddRange(categories);
            context.SaveChanges();

            // Товары
            var products = new[]
            {
                new Product { Name = "Sülearvuti", Price = 1200, ImageUrl = "https://via.placeholder.com/100", IsActive = true, StockQuantity = 10, ExpirationDate = DateTime.Now.AddYears(2), CategoryId = categories[0].Id },
                new Product { Name = "Telefon", Price = 800, ImageUrl = "https://via.placeholder.com/100", IsActive = true, StockQuantity = 20, ExpirationDate = DateTime.Now.AddYears(1), CategoryId = categories[0].Id },
                new Product { Name = "T-sark", Price = 25, ImageUrl = "https://via.placeholder.com/100", IsActive = true, StockQuantity = 50, ExpirationDate = DateTime.Now.AddYears(3), CategoryId = categories[1].Id },
                new Product { Name = "Leib", Price = 2, ImageUrl = "https://via.placeholder.com/100", IsActive = true, StockQuantity = 100, ExpirationDate = DateTime.Now.AddDays(5), CategoryId = categories[2].Id },
                new Product { Name = "Piim", Price = 1, ImageUrl = "https://via.placeholder.com/100", IsActive = true, StockQuantity = 80, ExpirationDate = DateTime.Now.AddDays(7), CategoryId = categories[2].Id }
            };
            context.Products.AddRange(products);
            context.SaveChanges();

            // Контакты
            var contacts = new[]
            {
                new ContactInfo { Phone = "555-1234", Email = "client1@mail.com" },
                new ContactInfo { Phone = "555-5678", Email = "client2@mail.com" }
            };
            context.ContactInfos.AddRange(contacts);
            context.SaveChanges();

            // Адреса
            var addresses = new[]
            {
                new Address { Street = "Main", House = "10", City = "Tallinn", PostalCode = "10123" },
                new Address { Street = "Narva mnt", House = "22", City = "Tartu", PostalCode = "51004" }
            };
            context.Addresses.AddRange(addresses);
            context.SaveChanges();

            // Клиенты
            var clients = new[]
            {
                new Client { Name = "Aleksandr Aleksejev", ContactInfoId = contacts[0].Id, AddressId = addresses[0].Id },
                new Client { Name = "David Myrseth", ContactInfoId = contacts[1].Id, AddressId = addresses[1].Id }
            };
            context.Clients.AddRange(clients);
            context.SaveChanges();

            // Статус платежей
            var payStatuses = new[]
            {
                new PaymentStatus { IsPaid = false, DueDate = DateTime.Now.AddDays(-1), PaidAmount = 0, PaymentDate = null },
                new PaymentStatus { IsPaid = true, DueDate = DateTime.Now.AddDays(-10), PaidAmount = 200, PaymentDate = DateTime.Now.AddDays(-5) }
            };
            context.PaymentStatuses.AddRange(payStatuses);
            context.SaveChanges();

            // Счета
            var invoices = new[]
            {
                new Invoice { Date = DateTime.Now.AddDays(-3), TotalAmount = 100, ClientId = clients[0].Id, PaymentStatusId = payStatuses[0].Id },
                new Invoice { Date = DateTime.Now.AddDays(-1), TotalAmount = 200, ClientId = clients[1].Id, PaymentStatusId = payStatuses[1].Id }
            };
            context.Invoices.AddRange(invoices);
            context.SaveChanges();
        }
    }
}
