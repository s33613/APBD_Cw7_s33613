using APBD_Cw7_s33613.DTOs;
using APBD_Cw7_s33613.Modules;

namespace APBD_Cw7_s33613.Service;

public interface IPCService
{
    public Task<IEnumerable<PCsDTO>> GetAllAsync(CancellationToken cancellationToken);
    public Task<PCsByIdDTO> GetByIdAsync(int id, CancellationToken cancellationToken);
    public Task<PCsDTO> CreateAsync(CreatePcDTO pc, CancellationToken cancellationToken);
    public Task UpdateAsync(int id, UpdatePcDto pc, CancellationToken cancellationToken);
    public Task DeleteAsync(int id, CancellationToken cancellationToken);
}