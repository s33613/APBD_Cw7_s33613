namespace APBD_Cw7_s33613.DTOs;

public class ComponentsDTO
{
    public int ammount {get; set;}
    public string code {get; set;}
    public string name {get; set;}
    public string description {get; set;} 
    public ComponentManufacturersDTO manufacturer {get; set;}
    public ComponentTypesDTO type {get; set;} 
    
}