using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APBD_Cw7_s33613.Modules;

public class PCs
{
    [Key]
    public int Id {get; set;}
    [MaxLength(50)]
    public string Name {get; set;} = string.Empty;
    [Column(TypeName = "float(5)")]
    public float Weight {get; set;}
    public int Warranty {get; set;}
    public DateTime CreatedAt {get; set;} = DateTime.Now;
    public int Stock {get; set;}
    
    public IEnumerable<PCComponents> Components {get; set;} = [];
}