using GeoMasterAPI.DTOs.Requests;
using Swashbuckle.AspNetCore.Filters;

namespace GeoMasterAPI.Examples;

/// <summary>
/// Exemplo de request para cálculo de perímetro de um retângulo.
/// </summary>
public class PerimetroRetanguloRequestExample : IExamplesProvider<FormaRequestDTO>
{
    public FormaRequestDTO GetExamples()
    {
        return new FormaRequestDTO
        {
            TipoForma = "retangulo",
            Propriedades = new Dictionary<string, double>
            {
                { "largura", 5 },
                { "altura", 8 }
            }
        };
    }
}
