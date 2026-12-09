using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webapp.Models;
[ApiController, Route("api/[controller]")]
public class MatriculasController(MyDbContext db) : ControllerBase {
 public record Datos(int idAlumno,int idPeriodo,DateTime fecha);
 [HttpGet, HttpGet("buscar")] public async Task<IActionResult> Listar([FromQuery] MatriculaBusquedaParametros parametros) {
  var buscar=parametros.buscar;
  var q=db.Matriculas.Include(m=>m.alumno).Include(m=>m.periodo).AsQueryable();
  if(!string.IsNullOrWhiteSpace(buscar))q=q.Where(m=>m.alumno!.nombre.Contains(buscar)||m.alumno.codigo.Contains(buscar)||m.periodo!.periodo.Contains(buscar));
  return Ok(await q.OrderByDescending(m=>m.fecha).ToListAsync());
 }
 async Task<bool> Valido(Datos d,int id) => d.fecha!=default && await db.Alumnos.AnyAsync(a=>a.idAlumno==d.idAlumno) && await db.Periodos.AnyAsync(p=>p.idPeriodo==d.idPeriodo) && !await db.Matriculas.AnyAsync(m=>m.idMatricula!=id&&m.idAlumno==d.idAlumno&&m.idPeriodo==d.idPeriodo);
 [HttpPost] public async Task<IActionResult> Crear(Datos d) {
  if(!await Valido(d,0))return BadRequest("Datos inválidos o matrícula duplicada");var m=new Matricula{idAlumno=d.idAlumno,idPeriodo=d.idPeriodo,fecha=d.fecha};db.Matriculas.Add(m);await db.SaveChangesAsync();return Ok(m);
 }
 [HttpPut("{id:int}")] public async Task<IActionResult> Editar(int id,Datos d) {
  var m=await db.Matriculas.FindAsync(id);if(m==null)return NotFound();if(!await Valido(d,id))return BadRequest("Datos inválidos o matrícula duplicada");m.idAlumno=d.idAlumno;m.idPeriodo=d.idPeriodo;m.fecha=d.fecha;await db.SaveChangesAsync();return Ok(m);
 }
 [HttpDelete("{id:int}")] public async Task<IActionResult> Borrar(int id) {
  var m=await db.Matriculas.FindAsync(id);if(m==null)return NotFound();db.Matriculas.Remove(m);await db.SaveChangesAsync();return NoContent();
 }
}