
namespace PropostaService.Domain;

public class Proposta
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Cliente { get; set; } = "";
    public StatusProposta Status { get; set; } = StatusProposta.EmAnalise;
}
