using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using back_end.DTOs;
using back_end.Models;

namespace back_end.Controllers
{
    [ApiController]
    [Route("api/Categorias")]
    public class CategoriasController : ControllerBase
    {
        private readonly TurismoDbContext db;
        private readonly IMapper mapper;

        public CategoriasController(TurismoDbContext db, IMapper mapper)
        {
            this.db = db;
            this.mapper = mapper;
        }

        // GET: api/Categorias
        [HttpGet]
        public async Task<List<CategoriaDTO>> Get()
        {
            var categorias = await db.Categorias.OrderBy(x => x.Idcategoria).ToListAsync();
            return mapper.Map<List<CategoriaDTO>>(categorias);
        }

        // GET: api/Categorias/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCategoria(int id)
        {
            var categoria = await db.Categorias.FirstOrDefaultAsync(x => x.Idcategoria == id);
            if (categoria == null)
            {
                return NotFound();
            }
            return Ok(mapper.Map<CategoriaDTO>(categoria));
        }

        // GET: api/Categorias/MostrarConLugares
        [HttpGet("MostrarConLugares")]
        public async Task<IActionResult> MostrarConLugares()
        {
            return Ok(await db.Categorias.Include(x => x.Lugaresturisticos)
                .Select(x => new
                {
                    idCategoria = x.Idcategoria,
                    nombre = x.Nombre,
                    descripcion = x.Descripcion,
                    cantidadLugares = x.Lugaresturisticos.Count
                }
            ).ToListAsync());
        }

        // POST: api/Categorias
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CategoriaDTOCrear categoriaDTO)
        {
            var categoria = mapper.Map<Categoria>(categoriaDTO);
            await db.Categorias.AddAsync(categoria);
            await db.SaveChangesAsync();
            return Ok();
        }

        // PUT: api/Categorias/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromBody] CategoriaDTO categoriaDTO)
        {
            var existe = await db.Categorias.AnyAsync(x => x.Idcategoria == id);
            if (!existe)
            {
                return NotFound();
            }
            var categoria = mapper.Map<Categoria>(categoriaDTO);
            categoria.Idcategoria = id;
            db.Update(categoria);
            await db.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Categorias/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existe = await db.Categorias.AnyAsync(x => x.Idcategoria == id);
            if (!existe)
            {
                return NotFound();
            }
            db.Remove(new Categoria { Idcategoria = id });
            await db.SaveChangesAsync();
            return NoContent();
        }
    }
}