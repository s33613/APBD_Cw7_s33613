using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APBD_Cw7_s33613.Modules;
[Table("Components")]
public class ComponentsDTO
{
    public string Code {get; set;} = string.Empty;
    public string Name {get; set;} = string.Empty;
    public string Description {get; set;} = string.Empty;
    public int ComponentManufacturesId {get; set;}
    public int ComponentTypesId {get; set;}
}