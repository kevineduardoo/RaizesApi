using RaizesApi.Domain.Enums;

namespace RaizesApi.Domain.Entities;

public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public PerfilUsuario Perfil { get; set; } = PerfilUsuario.Cliente;

    // LGPD: registro do consentimento
    public bool ConsentimentoLgpd { get; set; }
    public DateTime? DataConsentimento { get; set; }

    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}