using APBD_Cw7_s33613.DTOs;
using APBD_Cw7_s33613.Exceptions;
using APBD_Cw7_s33613.Infrastructure;
using APBD_Cw7_s33613.Modules;
using Microsoft.EntityFrameworkCore;

namespace APBD_Cw7_s33613.Service;

public class PCService(DatabaseContext ctx) : IPCService
{
    public async Task<IEnumerable<PCsDTO>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await ctx.PCs.Select(Pc => new PCsDTO()
        {
            Id = Pc.Id,
            Name = Pc.Name,
            Weight = Pc.Weight,
            Warranty = Pc.Warranty,
            CreatedAt = Pc.CreatedAt,
            Stock = Pc.Stock,
        }).ToListAsync(cancellationToken)
            ?? throw new NotFoundException($"No PCs found");
    }

    public async Task<PCsByIdDTO> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await ctx.PCs.Where(p=>p.Id == id).
            Select(Pcs => new PCsByIdDTO()
        {
            Id = Pcs.Id,
            Name = Pcs.Name,
            Weight = Pcs.Weight,
            Warranty = Pcs.Warranty,
            CreatedAt = Pcs.CreatedAt,
            Stock = Pcs.Stock,
            components = Pcs.Components.Select(c => new ComponentsDTO()
            {
                ammount =  c.Ammount,
                code = c.Components.Code,
                name = c.Components.Name,
                description = c.Components.Description,
                manufacturer = new ComponentManufacturersDTO(){
                    id = c.Components.ComponentManufacturers.Id,
                    abbreviation = c.Components.ComponentManufacturers.Abbreviation,
                    fullName = c.Components.ComponentManufacturers.FullName,
                    foundationDate = c.Components.ComponentManufacturers.FoundationDate,
                },
                type = new ComponentTypesDTO()
                {
                    id = c.Components.ComponentTypes.Id,
                    abbreviation = c.Components.ComponentTypes.Abbreviation,
                    name = c.Components.ComponentTypes.Name,
                },
            })
            

        }).FirstOrDefaultAsync(cancellationToken) ?? throw new NotFoundException($"No PC with ID {id} found");
    }

    public async Task<PCsDTO> CreateAsync(CreatePcDTO pc, CancellationToken cancellationToken)
    {
        var Pc = new PCs()
        {
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
        ctx.Add(Pc);
        await ctx.SaveChangesAsync(cancellationToken);
        return new PCsDTO(){Id = Pc.Id,Name = Pc.Name,Weight = Pc.Weight,Warranty = Pc.Warranty, CreatedAt = Pc.CreatedAt,Stock = Pc.Stock};
        
    }

    public async Task UpdateAsync(int id, UpdatePcDto uPc, CancellationToken cancellationToken)
    {
        var Pc = await ctx.PCs.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if(Pc == null) 
        {
            throw new NotFoundException($"No PC with ID {id} found");
        }
        Pc.Name = uPc.Name;
        Pc.Weight = uPc.Weight;
        Pc.Warranty = uPc.Warranty;
        Pc.CreatedAt = uPc.CreatedAt;
        await ctx.SaveChangesAsync(cancellationToken);
        
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        int affectedRows = await ctx.PCs.Where(p => p.Id == id).ExecuteDeleteAsync(cancellationToken);
        if (affectedRows == 0)
        {
            throw new NotFoundException($"No PC with ID {id} found");
        }
    }
}