using GeoMasterAPI.DTOs.Requests;
using Swashbuckle.AspNetCore.Filters;

namespace GeoMasterAPI.Examples;

/// <summary>
/// Exemplo de request para validar se uma forma está contida em outra.
/// </summary>
public class ValidacaoFormaContidaRequestExample : IExamplesProvider<FormaRequestDTO>
{
    public FormaRequestDTO GetExamples()
    {
        return new FormaRequestDTO
        {
            TipoForma = "validacao",
            Propriedades = new Dictionary<string, double>
            {
                { "tipoExterno", 1 }, // 1 = Retângulo
                { "tipoInterno", 2 }, // 2 = Círculo
                { "largura", 12 },
                { "altura", 12 },
                { "raio", 5 }
            }
        };
    }
}
