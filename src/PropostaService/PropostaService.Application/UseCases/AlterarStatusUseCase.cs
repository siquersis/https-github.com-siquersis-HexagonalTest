using PropostaService.Application.Ports;
using PropostaService.Domain;

namespace PropostaService.Application.UseCases;

public class AlterarStatusUseCase
{
    private readonly IPropostaRepository _repository;

    public AlterarStatusUseCase(IPropostaRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(Guid propostaId, StatusProposta novoStatus)
    {
        var proposta = await _repository.GetAsync(propostaId);

        if (proposta is null)
            throw new InvalidOperationException("Proposta não encontrada.");

        proposta.Status = novoStatus;
        await _repository.SaveChangesAsync();
    }
}
