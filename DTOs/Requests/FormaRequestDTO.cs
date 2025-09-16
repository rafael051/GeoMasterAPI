namespace GeoMasterAPI.DTOs.Requests;

/// <summary>
/// DTO genérico para representar qualquer forma geométrica enviada no request.
/// </summary>
/// <remarks>
/// O campo <see cref="TipoForma"/> identifica o tipo da forma (ex.: círculo, retângulo, esfera),
/// e o dicionário <see cref="Propriedades"/> contém os parâmetros necessários.
/// 
/// Exemplo:
/// {
///   "tipoForma": "circulo",
///   "propriedades": { "raio": 10 }
/// }
/// </remarks>
public class FormaRequestDTO
{
    /// <summary>
    /// Tipo da forma geométrica (ex.: "circulo", "retangulo", "esfera").
    /// </summary>
    public string TipoForma { get; set; } = string.Empty;

    /// <summary>
    /// Dicionário de propriedades dinâmicas (ex.: raio, largura, altura).
    /// </summary>
    public Dictionary<string, double> Propriedades { get; set; } = new();
}
