using GeoMasterAPI.DTOs.Responses;
using Swashbuckle.AspNetCore.Filters;

namespace GeoMasterAPI.Examples;

/// <summary>
/// Exemplo de response para cálculo de volume de uma esfera.
/// </summary>
public class VolumeEsferaResponseExample : IExamplesProvider<FormaResponseDTO>
{
    public FormaResponseDTO GetExamples()
    {
        return new FormaResponseDTO
        {
            TipoForma = "Esfera",
            Operacao = "Volume",
            Resultado = 904.78, // (4/3) * π * r³
            Mensagem = "Volume calculado para esfera de raio 6."
        };
    }
}
