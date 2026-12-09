using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webapp.Models;
[ApiController, Route("api/[controller]")]
public class PeriodosController(MyDbContext db) : ControllerBase {
 [HttpGet, HttpGet("buscar")] public async Task<IActionResult> Listar([FromQuery] PeriodoBusquedaParametro parametros) {
  var buscar=parametros.buscar;
  return Ok(await db.Periodos.Where(p=>string.IsNullOrEmpty(buscar)||p.periodo.Contains(buscar)).OrderBy(p=>p.fecha).ToListAsync());
 }
 [HttpPost] public async Task<IActionResult> Crear(Periodo p) {
  if(string.IsNullOrWhiteSpace(p.periodo)||p.fecha==default) return BadRequest("Complete los datos");
  var nuevo=new Periodo{periodo=p.periodo.Trim(),fecha=p.fecha};db.Periodos.Add(nuevo);await db.SaveChangesAsync();return Ok(nuevo);
 }
 [HttpPut("{id:int}")] public async Task<IActionResult> Editar(int id,Periodo p) {
  var actual=await db.Periodos.FindAsync(id);if(actual==null)return NotFound();if(string.IsNullOrWhiteSpace(p.periodo)||p.fecha==default)return BadRequest("Complete los datos");
  actual.periodo=p.periodo.Trim();actual.fecha=p.fecha;await db.SaveChangesAsync();return Ok(actual);
 }
 [HttpDelete("{id:int}")] public async Task<IActionResult> Borrar(int id) {
  var p=await db.Periodos.FindAsync(id);if(p==null)return NotFound();if(await db.Matriculas.AnyAsync(m=>m.idPeriodo==id))return Conflict("El período tiene matrículas");db.Periodos.Remove(p);await db.SaveChangesAsync();return NoContent();
 }
}