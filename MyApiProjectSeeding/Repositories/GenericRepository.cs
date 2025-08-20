using Microsoft.EntityFrameworkCore;
using MyApiProjectSeeding.Data;
using MyApiProjectSeeding.Models;
using MyApiProjectSeeding.Repositories;

namespace MyApiProjectSeeding.Repositories
{
	public class GenericRepository<T> : IGenericRepository<T> where T : class
	{
		private readonly AppDbContext _context;
		private readonly DbSet<T> _dbSet;

		public GenericRepository(AppDbContext context)
		{
			_context = context;
			_dbSet = _context.Set<T>();
		}

		public async Task<IEnumerable<T>> GetAll()
		{
			var ss = _context.Products.ToList();
			Console.WriteLine(ss);
			return await _dbSet.ToListAsync();
		}

		public async Task<T> GetById(int id)
		{
			return await _dbSet.FindAsync(id);
		}

		public async Task Add(T entity)
		{
			_dbSet.Add(entity);
			await _context.SaveChangesAsync();
		}

		public async Task Update(T entity)
		{
			_dbSet.Update(entity);
			await _context.SaveChangesAsync();
		}

		public async Task Delete(int id)
		{
			var entity = await GetById(id);
			_dbSet.Remove(entity);
			await _context.SaveChangesAsync();
		}
	}
}
