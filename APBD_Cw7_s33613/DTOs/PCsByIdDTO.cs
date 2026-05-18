
using APBD_Cw7_s33613.DTOs;

namespace APBD_Cw7_s33613.Modules; 
public class PCsByIdDTO
{
    public int Id {get; set;}
    public string Name {get; set;} = string.Empty;
    public float Weight {get; set;}
    public int Warranty {get; set;}
    public DateTime CreatedAt {get; set;} = DateTime.Now;
    public int Stock {get; set;}
    public IEnumerable<ComponentsDTO> components {get; set;}
}