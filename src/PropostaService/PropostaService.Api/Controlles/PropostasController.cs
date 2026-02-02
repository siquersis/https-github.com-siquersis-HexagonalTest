using Microsoft.AspNetCore.Mvc;

using PropostaService.Application.Ports;
using PropostaService.Application.UseCases;
using PropostaService.Domain;

namespace PropostaService.Api.Controllers;

[ApiController]
[Route("api/propostas")]
public class PropostasController : ControllerBase
{
    private readonly CriarPropostaUseCase _criar;
    private readonly AlterarStatusUseCase _alterar;
    private readonly IPropostaRepository _repo;

    public PropostasController(
        CriarPropostaUseCase criar,
        AlterarStatusUseCase alterar,
        IPropostaRepository repo)
    {
        _criar = criar;
        _alterar = alterar;
        _repo = repo;
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarPropostaRequest req)
    {
        var id = await _criar.ExecuteAsync(req.Cliente);
        return Ok(new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        return Ok(await _repo.ListAsync());
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> AlterarStatus(Guid id, [FromBody] AlterarStatusRequest req)
    {
        await _alterar.ExecuteAsync(id, req.Status);
        return NoContent();
    }
}

public record CriarPropostaRequest(string Cliente);
public record AlterarStatusRequest(StatusProposta Status);
