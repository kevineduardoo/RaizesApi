namespace RaizesApi.Domain.Entities;

public class Estoque
{
    public int Id { get; set; }
    public int UnidadeId { get; set; }
    public int ProdutoId { get; set; }
    public int Quantidade { get; set; }

    public Unidade Unidade { get; set; } = null!;
    public Produto Produto { get; set; } = null!;

    public bool TemDisponivel(int quantidade) => Quantidade >= quantidade;

    public void Baixar(int quantidade)
    {
        if (!TemDisponivel(quantidade))
            throw new InvalidOperationException("Estoque insuficiente.");
        Quantidade -= quantidade;
    }
}