using Microsoft.AspNetCore.Mvc;
using MyApiProjectSeeding.Models;
using MyApiProjectSeeding.Repositories;

namespace MyApiProjectSeeding.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class ProductsController(IGenericRepository<Product> repository) : ControllerBase
	{
		private readonly IGenericRepository<Product> _repository = repository;

		[HttpGet]
		public async Task<IActionResult> GetAll()
		{
			var products = await _repository.GetAll();
			return Ok(products);
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> Get(int id)
		{
			var product = await _repository.GetById(id);
			if (product == null)
				return NotFound();

			return Ok(product);
		}

		[HttpPost]
		public async Task<IActionResult> Create([FromBody] Product product)
		{
			await _repository.Add(product);
			return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> Update(int id, [FromBody] Product product)
		{
			if (id != product.Id)
				return BadRequest("ID mismatch");

			await _repository.Update(product);
			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> Delete(int id)
		{
			await _repository.Delete(id);
			return NoContent();
		}
	}
}
