
using Microsoft.EntityFrameworkCore;

using PropostaService.Domain;
namespace PropostaService.Infrastructure;

public class AppDbContext : DbContext
{
    public DbSet<Proposta> Propostas => Set<Proposta>();
    public AppDbContext(DbContextOptions<AppDbContext> opt) : base(opt) { }
}
