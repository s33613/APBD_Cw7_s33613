namespace APBD_Cw7_s33613.DTOs;

public class PCsDTO
{
    public int Id {get; set;}
    public string Name {get; set;} = string.Empty;
    public float Weight {get; set;}
    public int Warranty {get; set;}
    public DateTime CreatedAt {get; set;} = DateTime.Now;
    public int Stock {get; set;}
}