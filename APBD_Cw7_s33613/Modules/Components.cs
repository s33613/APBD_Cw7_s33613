using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APBD_Cw7_s33613.Modules;
[Table("Components")]
public class Components
{
    [Key, Column(TypeName = "char(10)")]
    public string Code {get; set;} = string.Empty;
    [MaxLength(300)]
    public string Name {get; set;} = string.Empty;
    public string Description {get; set;} = string.Empty;
    
    public int ComponentManufacturesId {get; set;}
    [ForeignKey("Id")]
    public int ComponentTypesId {get; set;}
    
    [ForeignKey("ComponentTypesId")]
    public ComponentTypes ComponentTypes {get; set;}
    [ForeignKey("ComponentManufacturesId")]
    public ComponentManufacturers ComponentManufacturers {get; set;}
}