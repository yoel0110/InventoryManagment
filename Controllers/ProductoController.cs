using InventoryManagment.Context;
using InventoryManagment.Models.DTOs;
using InventoryManagment.Models.Entities;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace InventoryManagment.Controllers
{

    [ApiController]
    [Route("api/[Controller]")]
    public class ProductoController : ControllerBase
    {

        private readonly AppDbContext _context;


        public ProductoController(AppDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<ActionResult<Producto>> GetAll()
        {
            return Ok(await (_context.Productos.Where(p=>  p.Activo != false )).ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Producto>> Get(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return NotFound(new { message = $"The item with id {id} couldn't be found " });
            return Ok(producto);
        }

        [HttpPost]
        public async Task<ActionResult<Producto>> Create(CreateProductDTO dto)
        {

            var producto = new Producto
            {
                Descripcion = dto.Descripcion,
                Activo = dto.Activo,
                Fecha = DateTime.Now,
                Precio = dto.Precio,
                Stock = dto.Stock
            };


            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = producto.Id }, producto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(UpdateProduct dto, int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) NotFound(new { message = $"The item with id {id} couldn't be found " });

            producto.Nombre = dto.Nombre;
            producto.Descripcion = dto.Descripcion;
            producto.Precio = dto.Precio;
            producto.Stock = dto.Stock;
            producto.Activo = dto.Activo;
            
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteById([Required] int id)
        {
            var product = await _context.Productos.FindAsync(id);
            if (product == null) return NotFound(new { message = $"The item with id {id} couldn't be found " });
            product.Activo = false;
            await _context.SaveChangesAsync();
            return Ok(new { message = "The item have been deleted" });
        }
    }

}