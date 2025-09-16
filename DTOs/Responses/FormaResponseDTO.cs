namespace GeoMasterAPI.DTOs.Responses;

/// <summary>
/// DTO de resposta para cálculos de formas.
/// </summary>
public class FormaResponseDTO
{
    /// <summary>
    /// Tipo da forma processada (ex.: círculo, retângulo, esfera).
    /// </summary>
    public string TipoForma { get; set; } = string.Empty;

    /// <summary>
    /// Operação realizada (ex.: "área", "perímetro", "volume").
    /// </summary>
    public string Operacao { get; set; } = string.Empty;

    /// <summary>
    /// Resultado numérico do cálculo.
    /// </summary>
    public double Resultado { get; set; }

    /// <summary>
    /// Mensagem explicativa para o cliente.
    /// </summary>
    public string Mensagem { get; set; } = string.Empty;
}
