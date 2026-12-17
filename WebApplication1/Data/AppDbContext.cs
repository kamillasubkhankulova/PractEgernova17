using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using WebApplication1.Models;

namespace WebApplication1.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<Tag> Tags => Set<Tag>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.Property(u => u.Name).IsRequired().HasMaxLength(100);
            e.Property(u => u.Email).IsRequired().HasMaxLength(200);
            e.HasIndex(u => u.Email).IsUnique();
        });
        modelBuilder.Entity<Category>(e =>
        {
            e.Property(c => c.Name).IsRequired().HasMaxLength(100);
            e.HasOne(c => c.User)
             .WithMany(u => u.Categories)
             .HasForeignKey(c => c.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<Expense>(e =>
        {
            e.Property(x => x.Title).IsRequired().HasMaxLength(200);
            e.Property(x => x.Amount).HasColumnType("decimal(18,2)");

            e.HasOne(x => x.User)
             .WithMany(u => u.Expenses)
             .HasForeignKey(x => x.UserId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Category)
             .WithMany(c => c.Expenses)
             .HasForeignKey(x => x.CategoryId)
             .OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<Tag>(e =>
        {
            e.Property(t => t.Name).IsRequired().HasMaxLength(50);
            e.HasIndex(t => t.Name).IsUnique();

            e.HasMany(t => t.Expenses)
             .WithMany(x => x.Tags);
        });

        modelBuilder.Entity<User>().HasData(
            new User { Id = 1,Name = "Иван", Email = "ivan@mail.ru" },
            new User { Id = 2, Name = "Мария", Email = "maria@mail.ru" },
            new User { Id = 3, Name = "Пётр", Email = "petr@mail.ru" },
            new User { Id = 4, Name = "Анна", Email = "anna@mail.ru" },
            new User { Id = 5, Name = "Олег", Email = "oleg@mail.ru" }
        );
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Еда", UserId = 1 },
            new Category { Id = 2, Name = "Транспорт", UserId = 1 },
            new Category { Id = 3, Name = "Развлечения", UserId = 2 },
            new Category { Id = 4, Name = "Жильё", UserId = 3 },
            new Category { Id = 5, Name = "Здоровье", UserId = 4 }
        );
        modelBuilder.Entity<Tag>().HasData(
            new Tag { Id = 1, Name = "важное" },
            new Tag { Id = 2, Name = "разовое" },
            new Tag { Id = 3, Name = "ежемесячное" },
            new Tag { Id = 4, Name = "кэшбэк" },
            new Tag { Id = 5, Name = "командировка" }
        );
        modelBuilder.Entity<Expense>().HasData(
            new Expense { Id = 1, Title = "Обед в столовой", Amount = 350m, Date = new DateTime(2024, 10, 1), UserId = 1, CategoryId = 1 },
            new Expense { Id = 2, Title = "Метро", Amount = 60m, Date = new DateTime(2024, 10, 1), UserId = 1, CategoryId = 2 },
            new Expense { Id = 3, Title = "Кино", Amount = 500m, Date = new DateTime(2024, 10, 2), UserId = 2, CategoryId = 3 },
            new Expense { Id = 4, Title = "Аренда квартиры", Amount = 25000m, Date = new DateTime(2024, 10, 3), UserId = 3, CategoryId = 4 },
            new Expense { Id = 5, Title = "Аптека", Amount = 1200m, Date = new DateTime(2024, 10, 4), UserId = 4, CategoryId = 5 }
        );
    }
}