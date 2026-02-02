
using PropostaService.Domain;
namespace PropostaService.Application.Ports;

public interface IPropostaRepository
{
    Task AddAsync(Proposta p);
    Task<Proposta?> GetAsync(Guid id);
    Task<List<Proposta>> ListAsync();
    Task SaveChangesAsync();
}
