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
    [Route("api/Opiniones")]
    public class OpinionesController : ControllerBase
    {
        private readonly TurismoDbContext db;
        private readonly IMapper mapper;

        public OpinionesController(TurismoDbContext db, IMapper mapper)
        {
            this.db = db;
            this.mapper = mapper;
        }

        // GET: api/Opiniones
        [HttpGet]
        public async Task<List<OpinionDTO>> Get()
        {
            var opiniones = await db.Opiniones.OrderByDescending(x => x.Fechaopinion).ToListAsync();
            return mapper.Map<List<OpinionDTO>>(opiniones);
        }

        // GET: api/Opiniones/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOpinion(int id)
        {
            var opinion = await db.Opiniones.FirstOrDefaultAsync(x => x.Idopinion == id);
            if (opinion == null)
            {
                return NotFound();
            }
            return Ok(mapper.Map<OpinionDTO>(opinion));
        }

        // GET: api/Opiniones/MostrarCompletas
        [HttpGet("MostrarCompletas")]
        public async Task<IActionResult> MostrarCompletas()
        {
            return Ok(await db.Opiniones
                .Include(x => x.IdlugarNavigation)
                .Include(x => x.IdusuarioNavigation)
                .Select(x => new
                {
                    idOpinion = x.Idopinion,
                    lugar = x.IdlugarNavigation!.Nombre,
                    usuario = x.IdusuarioNavigation!.Nombre,
                    comentario = x.Comentario,
                    valoracion = x.Valoracion,
                    fechaOpinion = x.Fechaopinion
                }
            ).ToListAsync());
        }

        // GET: api/Opiniones/PorLugar/1
        [HttpGet("PorLugar/{idLugar:int}")]
        public async Task<IActionResult> GetPorLugar(int idLugar)
        {
            var opiniones = await db.Opiniones
                .Include(x => x.IdusuarioNavigation)
                .Where(x => x.Idlugar == idLugar)
                .OrderByDescending(x => x.Fechaopinion)
                .Select(x => new
                {
                    idOpinion = x.Idopinion,
                    usuario = x.IdusuarioNavigation!.Nombre,
                    comentario = x.Comentario,
                    valoracion = x.Valoracion,
                    fechaOpinion = x.Fechaopinion
                })
                .ToListAsync();

            return Ok(opiniones);
        }

        // GET: api/Opiniones/PorUsuario/1
        [HttpGet("PorUsuario/{idUsuario:int}")]
        public async Task<IActionResult> GetPorUsuario(int idUsuario)
        {
            var opiniones = await db.Opiniones
                .Include(x => x.IdlugarNavigation)
                .Where(x => x.Idusuario == idUsuario)
                .OrderByDescending(x => x.Fechaopinion)
                .Select(x => new
                {
                    idOpinion = x.Idopinion,
                    lugar = x.IdlugarNavigation!.Nombre,
                    comentario = x.Comentario,
                    valoracion = x.Valoracion,
                    fechaOpinion = x.Fechaopinion
                })
                .ToListAsync();

            return Ok(opiniones);
        }

        // GET: api/Opiniones/PromedioValoracion/1
        [HttpGet("PromedioValoracion/{idLugar:int}")]
        public async Task<IActionResult> GetPromedioValoracion(int idLugar)
        {
            var opiniones = await db.Opiniones.Where(x => x.Idlugar == idLugar).ToListAsync();
            
            if (!opiniones.Any())
            {
                return Ok(new { promedio = 0, totalOpiniones = 0 });
            }

            var promedio = opiniones.Average(x => x.Valoracion);
            return Ok(new { promedio = Math.Round(promedio, 2), totalOpiniones = opiniones.Count });
        }

        // POST: api/Opiniones
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] OpinionDTOCrear opinionDTO)
        {
            var opinion = mapper.Map<Opinion>(opinionDTO);
            opinion.Fechaopinion = DateTime.Now;
            await db.Opiniones.AddAsync(opinion);
            await db.SaveChangesAsync();
            return Ok();
        }

        // PUT: api/Opiniones/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromBody] OpinionDTOCrear opinionDTO)
        {
            var existe = await db.Opiniones.AnyAsync(x => x.Idopinion == id);
            if (!existe)
            {
                return NotFound();
            }
            var opinion = mapper.Map<Opinion>(opinionDTO);
            opinion.Idopinion = id;
            opinion.Fechaopinion = DateTime.Now;
            db.Update(opinion);
            await db.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Opiniones/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existe = await db.Opiniones.AnyAsync(x => x.Idopinion == id);
            if (!existe)
            {
                return NotFound();
            }
            db.Remove(new Opinion { Idopinion = id });
            await db.SaveChangesAsync();
            return NoContent();
        }
    }
}