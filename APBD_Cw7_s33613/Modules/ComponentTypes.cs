using System.ComponentModel.DataAnnotations;

namespace APBD_Cw7_s33613.Modules;

public class ComponentTypes
{
    [Key]
    public int Id {get; set;}
    [MaxLength(30)]
    public string Abbreviation {get; set;} = string.Empty;
    [MaxLength(150)]
    public string Name {get; set;} = string.Empty;
    
    public IEnumerable<Components> Components {get; set;} = [];
}