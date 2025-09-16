using GeoMasterAPI.DTOs.Requests;
using Swashbuckle.AspNetCore.Filters;

namespace GeoMasterAPI.Examples;

/// <summary>
/// Exemplo de request para cálculo de volume de uma esfera.
/// </summary>
public class VolumeEsferaRequestExample : IExamplesProvider<FormaRequestDTO>
{
    public FormaRequestDTO GetExamples()
    {
        return new FormaRequestDTO
        {
            TipoForma = "esfera",
            Propriedades = new Dictionary<string, double>
            {
                { "raio", 6 }
            }
        };
    }
}
