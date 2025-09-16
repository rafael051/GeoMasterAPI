using GeoMasterAPI.DTOs.Responses;
using Swashbuckle.AspNetCore.Filters;

namespace GeoMasterAPI.Examples;

/// <summary>
/// Exemplo de response para cálculo de área de um círculo.
/// </summary>
public class AreaCirculoResponseExample : IExamplesProvider<FormaResponseDTO>
{
    public FormaResponseDTO GetExamples()
    {
        return new FormaResponseDTO
        {
            TipoForma = "Círculo",
            Operacao = "Área",
            Resultado = 314.16, // π * r²
            Mensagem = "Área calculada para círculo de raio 10."
        };
    }
}
