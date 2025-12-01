using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using back_end.DTOs;
using back_end.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace back_end.Controllers
{
    [ApiController]
    [Route("api/Visitas")]
    public class VisitasController : ControllerBase
    {
        private readonly TurismoDbContext db;
        private readonly IMapper mapper;

        public VisitasController(TurismoDbContext db, IMapper mapper)
        {
            this.db = db;
            this.mapper = mapper;
        }

        // GET: api/Visitas
        [HttpGet]
        public async Task<List<VisitaDTO>> Get()
        {
            var visitas = await db.Visita.OrderByDescending(x => x.Fechavisita).ToListAsync();
            return mapper.Map<List<VisitaDTO>>(visitas);
        }

        // GET: api/Visitas/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetVisita(int id)
        {
            var visita = await db.Visita.FirstOrDefaultAsync(x => x.Idvisita == id);
            if (visita == null)
            {
                return NotFound();
            }
            return Ok(mapper.Map<VisitaDTO>(visita));
        }

        // GET: api/Visitas/MostrarCompletas
        [HttpGet("MostrarCompletas")]
        public async Task<IActionResult> MostrarCompletas()
        {
            return Ok(await db.Visita
                .Include(x => x.IdlugarNavigation)
                .Select(x => new
                {
                    idVisita = x.Idvisita,
                    lugar = x.IdlugarNavigation!.Nombre,
                    fechaVisita = x.Fechavisita,
                    cantidadVisitantes = x.Cantidadvisitantes
                }
            ).ToListAsync());
        }

        // GET: api/Visitas/PorLugar/1
        [HttpGet("PorLugar/{idLugar:int}")]
        public async Task<IActionResult> GetPorLugar(int idLugar)
        {
            var visitas = await db.Visita
                .Where(x => x.Idlugar == idLugar)
                .OrderByDescending(x => x.Fechavisita)
                .Select(x => new
                {
                    idVisita = x.Idvisita,
                    fechaVisita = x.Fechavisita,
                    cantidadVisitantes = x.Cantidadvisitantes
                })
                .ToListAsync();

            return Ok(visitas);
        }

        // GET: api/Visitas/TotalVisitantes/1
        [HttpGet("TotalVisitantes/{idLugar:int}")]
        public async Task<IActionResult> GetTotalVisitantes(int idLugar)
        {
            var total = await db.Visita
                .Where(x => x.Idlugar == idLugar)
                .SumAsync(x => x.Cantidadvisitantes);

            return Ok(new { totalVisitantes = total });
        }

        // GET: api/Visitas/PorFecha?fechaInicio=2025-01-01&fechaFin=2025-12-31
        [HttpGet("PorFecha")]
        public async Task<IActionResult> GetPorFecha([FromQuery] DateOnly fechaInicio, [FromQuery] DateOnly fechaFin)
        {
            var visitas = await db.Visita
                .Include(x => x.IdlugarNavigation)
                .Where(x => x.Fechavisita >= fechaInicio && x.Fechavisita <= fechaFin)
                .Select(x => new
                {
                    idVisita = x.Idvisita,
                    lugar = x.IdlugarNavigation!.Nombre,
                    fechaVisita = x.Fechavisita,
                    cantidadVisitantes = x.Cantidadvisitantes
                })
                .ToListAsync();

            return Ok(visitas);
        }

        // POST: api/Visitas
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] VisitaDTOCrear visitaDTO)
        {
            var visita = mapper.Map<Visita>(visitaDTO);
            await db.Visita.AddAsync(visita);
            await db.SaveChangesAsync();
            return Ok();
        }

        // PUT: api/Visitas/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromBody] VisitaDTOCrear visitaDTO)
        {
            var existe = await db.Visita.AnyAsync(x => x.Idvisita == id);
            if (!existe)
            {
                return NotFound();
            }
            var visita = mapper.Map<Visita>(visitaDTO);
            visita.Idvisita = id;
            db.Update(visita);
            await db.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Visitas/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existe = await db.Visita.AnyAsync(x => x.Idvisita == id);
            if (!existe)
            {
                return NotFound();
            }
            db.Remove(new Visita { Idvisita = id });
            await db.SaveChangesAsync();
            return NoContent();
        }
    }
}