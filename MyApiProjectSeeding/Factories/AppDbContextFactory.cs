//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Design;
//using MyApiProjectSeeding.Data;

//namespace MyApiProjectSeeding.Factories
//{
//	public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
//	{
//		public AppDbContext CreateDbContext(string[] args)
//		{
//			var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
//			optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=MyApiDb;Trusted_Connection=True;");

//			return new AppDbContext(optionsBuilder.Options);
//		}
//	}
//}
