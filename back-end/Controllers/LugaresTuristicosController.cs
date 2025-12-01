using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using back_end.DTOs;
using back_end.Models;
using back_end.Services;

namespace back_end.Controllers
{
    [ApiController]
    [Route("api/LugaresTuristicos")]
    public class LugaresTuristicosController : ControllerBase
    {
        private readonly TurismoDbContext db;
        private readonly IMapper mapper;
        private readonly IAlmacenamiento almacenador;

        public LugaresTuristicosController(TurismoDbContext db, IMapper mapper, IAlmacenamiento a)
        {
            this.db = db;
            this.mapper = mapper;
            this.almacenador = a;
        }

        // GET: api/LugaresTuristicos
        [HttpGet]
        public async Task<List<LugarTuristicoDTO>> Get()
        {
            var lugares = await db.Lugaresturisticos.OrderBy(x => x.Idlugar).ToListAsync();
            return mapper.Map<List<LugarTuristicoDTO>>(lugares);
        }

        // GET: api/LugaresTuristicos/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetLugar(int id)
        {
            var lugar = await db.Lugaresturisticos.FirstOrDefaultAsync(x => x.Idlugar == id);
            if (lugar == null)
            {
                return NotFound();
            }
            return Ok(mapper.Map<LugarTuristicoDTO>(lugar));
        }

        // GET: api/LugaresTuristicos/MostrarTodos
        [HttpGet("MostrarTodos")]
        public async Task<IActionResult> MostrarTodos()
        {
            return Ok(await db.Lugaresturisticos.Include(x => x.IdcategoriaNavigation)
                .Select(x => new
                {
                    idLugar = x.Idlugar,
                    nombre = x.Nombre,
                    descripcion = x.Descripcion,
                    precioEntrada = x.Precioentrada,
                    direccion = x.Direccion,
                    latitud = x.Latitud,
                    longitud = x.Longitud,
                    imagen = x.Imagen,
                    categoria = x.IdcategoriaNavigation!.Nombre
                }
            ).ToListAsync());
        }

        // GET: api/LugaresTuristicos/PorCategoria/1
        [HttpGet("PorCategoria/{idCategoria:int}")]
        public async Task<IActionResult> GetPorCategoria(int idCategoria)
        {
            var lugares = await db.Lugaresturisticos
                .Where(x => x.Idcategoria == idCategoria)
                .Select(x => new
                {
                    idLugar = x.Idlugar,
                    nombre = x.Nombre,
                    descripcion = x.Descripcion,
                    precioEntrada = x.Precioentrada,
                    direccion = x.Direccion,
                    imagen = x.Imagen
                })
                .ToListAsync();

            return Ok(lugares);
        }

        // POST: api/LugaresTuristicos
        [HttpPost]
        public async Task<IActionResult> Post([FromForm] LugarTuristicoDTOCrear lugarDTO)
        {
            var lugar = mapper.Map<LugarTuristico>(lugarDTO);
            string urlImagen = "";
            if (lugarDTO.Imagen is not null)
            {
                urlImagen = await almacenador.AlmacenarImagen("LugaresTuristicos", lugarDTO.Imagen);
                lugar.Imagen = urlImagen;
            }
            await db.Lugaresturisticos.AddAsync(lugar);
            await db.SaveChangesAsync();
            return Ok();
        }

        // PUT: api/LugaresTuristicos/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromForm] LugarTuristicoDTOCrear lugarDTO)
        {
            var existe = await db.Lugaresturisticos.AnyAsync(x => x.Idlugar == id);
            if (!existe)
            {
                return NotFound();
            }
            var lugar = mapper.Map<LugarTuristico>(lugarDTO);
            lugar.Idlugar = id;

            string urlImagen = "";
            if (lugarDTO.Imagen is not null)
            {
                urlImagen = await almacenador.AlmacenarImagen("LugaresTuristicos", lugarDTO.Imagen);
                lugar.Imagen = urlImagen;
            }

            db.Update(lugar);
            await db.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/LugaresTuristicos/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existe = await db.Lugaresturisticos.AnyAsync(x => x.Idlugar == id);
            if (!existe)
            {
                return NotFound();
            }
            db.Remove(new LugarTuristico { Idlugar = id });
            await db.SaveChangesAsync();
            return NoContent();
        }
    }
}