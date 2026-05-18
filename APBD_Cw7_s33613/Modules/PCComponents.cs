using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APBD_Cw7_s33613.Modules;
[Table("PCComponents"), PrimaryKey(nameof(PCId), nameof(ComponentCode))]
public class PCComponents
{
    public int PCId {get; set;}
    [Column(TypeName = "char(10)")]
    public string ComponentCode {get; set;}
    public int Ammount {get; set;}
    
    [ForeignKey(nameof(PCId))]
    public PCs PCs {get; set;}
    [ForeignKey(nameof(ComponentCode))]
    public Components Components {get; set;}
}