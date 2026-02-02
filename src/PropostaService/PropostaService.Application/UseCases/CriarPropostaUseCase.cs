using PropostaService.Application.Ports;
using PropostaService.Domain;
namespace PropostaService.Application.UseCases;

public class CriarPropostaUseCase
{
    private readonly IPropostaRepository _repo;

    public CriarPropostaUseCase(IPropostaRepository repo) { _repo = repo; }

    public async Task<Guid> ExecuteAsync(string cliente)
    {
        var p = new Proposta { Cliente = cliente };
        await _repo.AddAsync(p);
        await _repo.SaveChangesAsync();
        return p.Id;
    }
}
