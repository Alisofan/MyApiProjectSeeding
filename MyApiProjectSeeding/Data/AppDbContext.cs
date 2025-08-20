namespace MyApiProjectSeeding.Data;
using Microsoft.EntityFrameworkCore;
using MyApiProjectSeeding.Models;


public class AppDbContext : DbContext
	{
	public DbSet<Product> Products { get; set; }

	public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
	{
	}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<Product>().HasData(
			new Product { Id = 1, Name = "Laptop", Price = 1000 },
			new Product { Id = 2, Name = "Mouse", Price = 50 }
		);
		base.OnModelCreating(modelBuilder);
	}



}

