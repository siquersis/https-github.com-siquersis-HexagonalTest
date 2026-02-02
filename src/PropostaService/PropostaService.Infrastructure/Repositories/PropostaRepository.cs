
using Microsoft.EntityFrameworkCore;

using PropostaService.Application.Ports;
using PropostaService.Domain;
namespace PropostaService.Infrastructure.Repositories;

public class PropostaRepository : IPropostaRepository
{
    private readonly AppDbContext _ctx;
    public PropostaRepository(AppDbContext ctx) { _ctx = ctx; }
    public Task AddAsync(Proposta p) => _ctx.Propostas.AddAsync(p).AsTask();
    public Task<Proposta?> GetAsync(Guid id) => _ctx.Propostas.FirstOrDefaultAsync(x => x.Id == id);
    public Task<List<Proposta>> ListAsync() => _ctx.Propostas.ToListAsync();
    public Task SaveChangesAsync() => _ctx.SaveChangesAsync();
}
