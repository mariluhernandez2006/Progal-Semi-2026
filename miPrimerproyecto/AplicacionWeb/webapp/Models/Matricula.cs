using System.ComponentModel.DataAnnotations;
namespace webapp.Models {
 public class Matricula {
  [Key] public int idMatricula { get; set; }
  public int idAlumno { get; set; }
  public int idPeriodo { get; set; }
  public DateTime fecha { get; set; }
  public Alumno? alumno { get; set; }
  public Periodo? periodo { get; set; }
 }
}