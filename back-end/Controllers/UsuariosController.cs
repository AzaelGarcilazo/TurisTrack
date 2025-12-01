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
    [Route("api/Usuarios")]
    public class UsuariosController : ControllerBase
    {
        private readonly TurismoDbContext db;
        private readonly IMapper mapper;

        public UsuariosController(TurismoDbContext db, IMapper mapper)
        {
            this.db = db;
            this.mapper = mapper;
        }

        // GET: api/Usuarios
        [HttpGet]
        public async Task<List<UsuarioDTO>> Get()
        {
            var usuarios = await db.Usuario.OrderBy(x => x.Idusuario).ToListAsync();
            return mapper.Map<List<UsuarioDTO>>(usuarios);
        }

        // GET: api/Usuarios/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetUsuario(int id)
        {
            var usuario = await db.Usuario.FirstOrDefaultAsync(x => x.Idusuario == id);
            if (usuario == null)
            {
                return NotFound();
            }
            return Ok(mapper.Map<UsuarioDTO>(usuario));
        }

        // GET: api/Usuarios/Buscar/email@example.com
        [HttpGet("Buscar/{email}")]
        public async Task<IActionResult> GetUsuarioPorEmail(string email)
        {
            var usuario = await db.Usuario.FirstOrDefaultAsync(x => x.Email == email);
            if (usuario == null)
            {
                return NotFound();
            }
            return Ok(mapper.Map<UsuarioDTO>(usuario));
        }

        // GET: api/Usuarios/MostrarConOpiniones
        [HttpGet("MostrarConOpiniones")]
        public async Task<IActionResult> MostrarConOpiniones()
        {
            return Ok(await db.Usuario.Include(x => x.Opiniones)
                .Select(x => new
                {
                    idUsuario = x.Idusuario,
                    nombre = x.Nombre,
                    email = x.Email,
                    cantidadOpiniones = x.Opiniones.Count
                }
            ).ToListAsync());
        }

        // POST: api/Usuarios
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] UsuarioDTOCrear usuarioDTO)
        {
            var usuario = mapper.Map<Usuario>(usuarioDTO);
            await db.Usuario.AddAsync(usuario);
            await db.SaveChangesAsync();
            return Ok();
        }

        // PUT: api/Usuarios/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromBody] UsuarioDTO usuarioDTO)
        {
            var existe = await db.Usuario.AnyAsync(x => x.Idusuario == id);
            if (!existe)
            {
                return NotFound();
            }
            var usuario = mapper.Map<Usuario>(usuarioDTO);
            usuario.Idusuario = id;
            db.Update(usuario);
            await db.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Usuarios/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existe = await db.Usuario.AnyAsync(x => x.Idusuario == id);
            if (!existe)
            {
                return NotFound();
            }
            db.Remove(new Usuario { Idusuario = id });
            await db.SaveChangesAsync();
            return NoContent();
        }
    }
}