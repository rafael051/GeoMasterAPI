using GeoMasterAPI.DTOs.Responses;
using Swashbuckle.AspNetCore.Filters;

namespace GeoMasterAPI.Examples;

/// <summary>
/// Exemplo de response para cálculo de perímetro de um retângulo.
/// </summary>
public class PerimetroRetanguloResponseExample : IExamplesProvider<FormaResponseDTO>
{
    public FormaResponseDTO GetExamples()
    {
        return new FormaResponseDTO
        {
            TipoForma = "Retângulo",
            Operacao = "Perímetro",
            Resultado = 26, // 2 * (5 + 8)
            Mensagem = "Perímetro calculado para retângulo 5x8."
        };
    }
}
