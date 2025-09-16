using GeoMasterAPI.DTOs.Responses;
using Swashbuckle.AspNetCore.Filters;

namespace GeoMasterAPI.Examples;

/// <summary>
/// Exemplo de response para validação de forma contida.
/// </summary>
public class ValidacaoFormaContidaResponseExample : IExamplesProvider<FormaResponseDTO>
{
    public FormaResponseDTO GetExamples()
    {
        return new FormaResponseDTO
        {
            TipoForma = "Validação",
            Operacao = "Forma Contida",
            Resultado = 1, // true
            Mensagem = "O círculo cabe dentro do retângulo."
        };
    }
}
