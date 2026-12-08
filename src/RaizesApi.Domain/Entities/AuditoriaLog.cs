namespace RaizesApi.Domain.Entities;

public class AuditoriaLog
{
    public int Id { get; set; }
    public int? UsuarioId { get; set; }
    public string Acao { get; set; } = string.Empty;
    public string Entidade { get; set; } = string.Empty;
    public string? EntidadeId { get; set; }
    public string? Detalhes { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}