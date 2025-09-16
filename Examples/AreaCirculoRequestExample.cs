using GeoMasterAPI.DTOs.Requests;
using Swashbuckle.AspNetCore.Filters;

namespace GeoMasterAPI.Examples;

/// <summary>
/// Exemplo de request para cálculo de área de um círculo.
/// </summary>
public class AreaCirculoRequestExample : IExamplesProvider<FormaRequestDTO>
{
    public FormaRequestDTO GetExamples()
    {
        return new FormaRequestDTO
        {
            TipoForma = "circulo",
            Propriedades = new Dictionary<string, double>
            {
                { "raio", 10 }
            }
        };
    }
}
