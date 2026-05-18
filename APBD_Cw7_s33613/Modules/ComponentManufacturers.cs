using System.ComponentModel.DataAnnotations;

namespace APBD_Cw7_s33613.Modules;

public class ComponentManufacturers
{
    [Key]
    public int Id {get; set;}
    [MaxLength(30)]
    public string Abbreviation {get; set;} = string.Empty;
    [MaxLength(300)]
    public string FullName {get; set;} = string.Empty;
    public DateTime FoundationDate {get; set;} = DateTime.Now;
    
    public IEnumerable<Components> Components {get; set;} = [];
}