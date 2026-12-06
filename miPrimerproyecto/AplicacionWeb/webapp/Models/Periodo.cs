using System.ComponentModel.DataAnnotations;
namespace webapp.Models {
 public class Periodo {
  [Key] public int idPeriodo { get; set; }
  public DateTime fecha { get; set; }
  [Required, StringLength(100)] public string periodo { get; set; } = "";
 }
}