namespace RaizesApi.Domain.Enums;

public enum PerfilUsuario { Cliente = 1, Atendente = 2, Gerente = 3 }

public enum CanalPedido { APP, TOTEM, BALCAO, PICKUP, WEB }

public enum StatusPedido
{
    AguardandoPagamento = 1,
    Pago = 2,
    EmPreparo = 3,
    Pronto = 4,
    Entregue = 5,
    Cancelado = 6
}

public enum StatusPagamento { Pendente = 1, Aprovado = 2, Recusado = 3 }