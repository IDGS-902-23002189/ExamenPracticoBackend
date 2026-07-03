using ExamenPractico.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamenPractico.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly ClaseContext _context;

        public ProductosController(ClaseContext context)
        {
            _context = context;
        }

        // Mostrar todos los productos
        //api/Productos
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductoDTO>>> Get()
        {
            var productos = await _context.Productos
                .AsNoTracking()
                .Include(p => p.Categoria)
                .Select(p => new ProductoDTO
                {
                    ProductoId = p.ProductoId,
                    Nombre = p.Nombre,
                    Descripcion = p.Descripcion,
                    Precio = p.Precio,
                    Imagen = p.Imagen,
                    CategoriaId = p.CategoriaId,
                    Categoria = p.Categoria.Nombre
                })
                .ToListAsync();

            return Ok(productos);
        }

    
        //api/Productos/Categoria/{categoriaId}
        
        [HttpGet("Categoria/{categoriaId}")]
        public async Task<ActionResult<IEnumerable<ProductoDTO>>> Categoria(Guid categoriaId)
        {
            var productos = await _context.Productos
                .AsNoTracking()
                .Include(p => p.Categoria)
                .Where(p => p.CategoriaId == categoriaId)
                .Select(p => new ProductoDTO
                {
                    ProductoId = p.ProductoId,
                    Nombre = p.Nombre,
                    Descripcion = p.Descripcion,
                    Precio = p.Precio,
                    Imagen = p.Imagen,
                    CategoriaId = p.CategoriaId,
                    Categoria = p.Categoria.Nombre
                })
                .ToListAsync();

            return Ok(productos);
        }

        [HttpGet("/api/Categorias")]
        public async Task<ActionResult> GetCategorias()
        {
            var categorias = await _context.Categorias
                .AsNoTracking()
                .Select(c => new {
                    c.CategoriaId,
                    c.Nombre
                })
                .ToListAsync();

            return Ok(categorias);
        }

        //api/Productos/Buscar?nombre=nike

        [HttpGet("Buscar")]
        public async Task<ActionResult<IEnumerable<ProductoDTO>>> Buscar([FromQuery] string nombre)
        {
            nombre = nombre?.Trim() ?? "";

            var productos = await _context.Productos
                .AsNoTracking()
                .Include(p => p.Categoria)
                .Where(p => p.Nombre != null &&
                            p.Nombre.ToLower().Contains(nombre.ToLower()))
                .Select(p => new ProductoDTO
                {
                    ProductoId = p.ProductoId,
                    Nombre = p.Nombre,
                    Descripcion = p.Descripcion,
                    Precio = p.Precio,
                    Imagen = p.Imagen,
                    CategoriaId = p.CategoriaId,
                    Categoria = p.Categoria.Nombre
                })
                .ToListAsync();

            return Ok(productos);
        }

    
        // api/Productos/CategoriaNombre?categoriaId=&nombre=nike
      
        [HttpGet("CategoriaNombre")]
        public async Task<ActionResult<IEnumerable<ProductoDTO>>> CategoriaNombre(
            [FromQuery] Guid categoriaId,
            [FromQuery] string nombre)
        {
            nombre = nombre?.Trim() ?? "";

            var productos = await _context.Productos
                .AsNoTracking()
                .Include(p => p.Categoria)
                .Where(p => p.CategoriaId == categoriaId &&
                            p.Nombre != null &&
                            p.Nombre.ToLower().Contains(nombre.ToLower()))
                .Select(p => new ProductoDTO
                {
                    ProductoId = p.ProductoId,
                    Nombre = p.Nombre,
                    Descripcion = p.Descripcion,
                    Precio = p.Precio,
                    Imagen = p.Imagen,
                    CategoriaId = p.CategoriaId,
                    Categoria = p.Categoria.Nombre
                })
                .ToListAsync();

            return Ok(productos);
        }

        [HttpGet("Ultimos")]
        public async Task<ActionResult<IEnumerable<ProductoDTO>>> GetUltimos()
        {
            var productos = await _context.Productos
                .AsNoTracking()
                .Include(p => p.Categoria)
                .OrderByDescending(p => p.ProductoId)
                .Take(3)
                .Select(p => new ProductoDTO
                {
                    ProductoId = p.ProductoId,
                    Nombre = p.Nombre,
                    Descripcion = p.Descripcion,
                    Precio = p.Precio,
                    Imagen = p.Imagen,
                    CategoriaId = p.CategoriaId,
                    Categoria = p.Categoria.Nombre
                })
                .ToListAsync();

            return Ok(productos);
        }
    }



}
