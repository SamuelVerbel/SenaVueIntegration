using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SenaVueIntegration.Data;
using SenaVueIntegration.Models;

namespace SenaVueIntegration.Controllers
{
    public class TareasController : Controller
    {
        private readonly SenaVueIntegrationContext _context;

        public TareasController(SenaVueIntegrationContext context)
        {
            _context = context;
        }

        // -----------------------------------------------------------------
        // VISTAS RAZOR (Ya no se usan para el CRUD, pero se mantienen como Index)
        // -----------------------------------------------------------------

        public IActionResult Index()
        {
            // Solo devuelve la vista Razor que contiene la app Vue.js
            return View();
        }

        // -----------------------------------------------------------------
        // ENDPOINTS DE LA API (CRUD - Usados por Vue.js)
        // -----------------------------------------------------------------

        // GET: api/tareas (READ ALL)
        [HttpGet("api/tareas")]
        public async Task<IActionResult> GetTareasApi()
        {
            var tareas = await _context.Tarea.ToListAsync();
            return Json(tareas);
        }

        // POST: api/tareas (CREATE)
        [HttpPost("api/tareas")]
        public async Task<IActionResult> PostTarea([FromBody] Tarea tarea)
        {
            // *** CORRECCIÓN CLAVE: Establecemos la fecha de registro en el servidor
            // Esto es necesario porque Vue no envía este campo, y el modelo lo requiere.
            tarea.FechaRegistro = DateTime.Now;

            // Verificamos que el objeto sea válido con la fecha ya establecida
            if (!ModelState.IsValid)
            {
                // Si la validación sigue fallando (ej: Título vacío), devolvemos el error 400.
                return BadRequest(ModelState);
            }

            _context.Tarea.Add(tarea);
            await _context.SaveChangesAsync();

            // Devolvemos el objeto creado con código 201 Created
            return CreatedAtAction(nameof(GetTareasApi), new { id = tarea.Id }, tarea);
        }

        // PUT: api/tareas/{id} (UPDATE)
        // Se usa para actualizar la tarea, incluyendo el estado de "EstaCompletada"
        [HttpPut("api/tareas/{id}")]
        public async Task<IActionResult> PutTarea(int id, [FromBody] Tarea tarea)
        {
            if (id != tarea.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Entry(tarea).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Tarea.Any(e => e.Id == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent(); // 204 No Content
        }


        // DELETE: api/tareas/5 (DELETE)
        [HttpDelete("api/tareas/{id}")]
        public async Task<IActionResult> DeleteTarea(int id)
        {
            var tarea = await _context.Tarea.FindAsync(id);
            if (tarea == null)
            {
                return NotFound();
            }

            _context.Tarea.Remove(tarea);
            await _context.SaveChangesAsync();

            return NoContent();
        }


        // -----------------------------------------------------------------
        // VISTAS RAZOR ANTIGUAS (Se pueden ignorar o eliminar si ya no se usan)
        // -----------------------------------------------------------------

        private bool TareaExists(int id)
        {
            return _context.Tarea.Any(e => e.Id == id);
        }

        // ... (Puedes dejar o eliminar los métodos Details, Create (GET/POST), Edit (GET/POST), Delete (GET/POST) originales) ...
    }
}