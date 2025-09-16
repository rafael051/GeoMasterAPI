using GeoMasterAPI.Services;
using GeoMasterAPI.Domain.Models;
using GeoMasterAPI.DTOs.Requests;
using GeoMasterAPI.DTOs.Responses;
using Microsoft.AspNetCore.Mvc;

namespace GeoMasterAPI.Controllers;

/// <summary>
/// Controller responsável por expor os endpoints de cálculos geométricos 2D, 3D e validação de formas.
/// </summary>
/// <remarks>
/// Atua como a camada de interface da API RESTful, recebendo requisições HTTP,
/// validando os dados e delegando os cálculos ao serviço <see cref="ICalculadoraService"/>.
/// 
/// Endpoints disponíveis:
/// - POST /api/v1/calculos/area
/// - POST /api/v1/calculos/perimetro
/// - POST /api/v1/calculos/volume
/// - POST /api/v1/calculos/validacoes/forma-contida
/// 
/// Cada método retorna:
/// - 200 OK → cálculo realizado com sucesso
/// - 400 Bad Request → dados inválidos ou forma não suportada
/// </remarks>
[ApiController]
[Route("api/v1/[controller]")]
public class CalculosController : ControllerBase
{
    private readonly ICalculadoraService _service;

    public CalculosController(ICalculadoraService service)
    {
        _service = service;
    }

    // ------------------------------
    // Endpoints 2D
    // ------------------------------

    /// <summary>
    /// Calcula a área de uma forma 2D (círculo, retângulo).
    /// </summary>
    [HttpPost("area")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<FormaResponseDTO> CalcularArea([FromBody] FormaRequestDTO request)
    {
        switch (request.TipoForma.ToLower())
        {
            case "circulo":
                if (request.Propriedades.TryGetValue("raio", out double raioCirculo))
                {
                    var circulo = new Circulo { Raio = raioCirculo };
                    double resultado = _service.CalcularArea(circulo);
                    return Ok(new FormaResponseDTO
                    {
                        TipoForma = "Círculo",
                        Operacao = "Área",
                        Resultado = resultado,
                        Mensagem = $"Área calculada para círculo de raio {raioCirculo}."
                    });
                }
                break;

            case "retangulo":
                if (request.Propriedades.TryGetValue("largura", out double largura) &&
                    request.Propriedades.TryGetValue("altura", out double altura))
                {
                    var retangulo = new Retangulo { Largura = largura, Altura = altura };
                    double resultado = _service.CalcularArea(retangulo);
                    return Ok(new FormaResponseDTO
                    {
                        TipoForma = "Retângulo",
                        Operacao = "Área",
                        Resultado = resultado,
                        Mensagem = $"Área calculada para retângulo {largura}x{altura}."
                    });
                }
                break;
        }

        return BadRequest(new FormaResponseDTO
        {
            TipoForma = request.TipoForma,
            Operacao = "Área",
            Resultado = 0,
            Mensagem = "Tipo de forma não suportado ou propriedades inválidas."
        });
    }

    /// <summary>
    /// Calcula o perímetro de uma forma 2D (círculo, retângulo).
    /// </summary>
    [HttpPost("perimetro")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<FormaResponseDTO> CalcularPerimetro([FromBody] FormaRequestDTO request)
    {
        switch (request.TipoForma.ToLower())
        {
            case "circulo":
                if (request.Propriedades.TryGetValue("raio", out double raioCirculo))
                {
                    var circulo = new Circulo { Raio = raioCirculo };
                    double resultado = _service.CalcularPerimetro(circulo);
                    return Ok(new FormaResponseDTO
                    {
                        TipoForma = "Círculo",
                        Operacao = "Perímetro",
                        Resultado = resultado,
                        Mensagem = $"Perímetro calculado para círculo de raio {raioCirculo}."
                    });
                }
                break;

            case "retangulo":
                if (request.Propriedades.TryGetValue("largura", out double largura) &&
                    request.Propriedades.TryGetValue("altura", out double altura))
                {
                    var retangulo = new Retangulo { Largura = largura, Altura = altura };
                    double resultado = _service.CalcularPerimetro(retangulo);
                    return Ok(new FormaResponseDTO
                    {
                        TipoForma = "Retângulo",
                        Operacao = "Perímetro",
                        Resultado = resultado,
                        Mensagem = $"Perímetro calculado para retângulo {largura}x{altura}."
                    });
                }
                break;
        }

        return BadRequest(new FormaResponseDTO
        {
            TipoForma = request.TipoForma,
            Operacao = "Perímetro",
            Resultado = 0,
            Mensagem = "Tipo de forma não suportado ou propriedades inválidas."
        });
    }

    // ------------------------------
    // Endpoints 3D
    // ------------------------------

    /// <summary>
    /// Calcula o volume de uma forma 3D (esfera).
    /// </summary>
    [HttpPost("volume")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<FormaResponseDTO> CalcularVolume([FromBody] FormaRequestDTO request)
    {
        switch (request.TipoForma.ToLower())
        {
            case "esfera":
                if (request.Propriedades.TryGetValue("raio", out double raioEsfera))
                {
                    var esfera = new Esfera { Raio = raioEsfera };
                    double resultado = _service.CalcularVolume(esfera);
                    return Ok(new FormaResponseDTO
                    {
                        TipoForma = "Esfera",
                        Operacao = "Volume",
                        Resultado = resultado,
                        Mensagem = $"Volume calculado para esfera de raio {raioEsfera}."
                    });
                }
                break;
        }

        return BadRequest(new FormaResponseDTO
        {
            TipoForma = request.TipoForma,
            Operacao = "Volume",
            Resultado = 0,
            Mensagem = "Tipo de forma não suportado ou propriedades inválidas."
        });
    }

    // ------------------------------
    // Desafio Final
    // ------------------------------

    /// <summary>
    /// Verifica se uma forma pode ser contida dentro de outra.
    /// </summary>
    /// <remarks>
    /// Exemplo de request:
    /// {
    ///   "tipoForma": "validacao",
    ///   "propriedades": {
    ///     "tipoExterno": "retangulo",
    ///     "tipoInterno": "circulo",
    ///     "largura": 10,
    ///     "altura": 10,
    ///     "raio": 5
    ///   }
    /// }
    /// </remarks>
    [HttpPost("validacoes/forma-contida")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<FormaResponseDTO> ValidarFormaContida([FromBody] FormaRequestDTO request)
    {
        if (!request.TipoForma.Equals("validacao", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new FormaResponseDTO
            {
                TipoForma = request.TipoForma,
                Operacao = "Validação",
                Resultado = 0,
                Mensagem = "Tipo de operação inválido. Use 'validacao'."
            });
        }

        // Extrai os parâmetros
        string tipoExterno = request.Propriedades.ContainsKey("tipoExternoStr") ? "retangulo" : "circulo";
        string tipoInterno = request.Propriedades.ContainsKey("tipoInternoStr") ? "circulo" : "retangulo";
        request.Propriedades.TryGetValue("largura", out double largura);
        request.Propriedades.TryGetValue("altura", out double altura);
        request.Propriedades.TryGetValue("raio", out double raio);

        // Círculo dentro de retângulo
        if (tipoInterno == "circulo" && tipoExterno == "retangulo")
        {
            bool pode = raio * 2 <= largura && raio * 2 <= altura;
            return Ok(new FormaResponseDTO
            {
                TipoForma = "Validação",
                Operacao = "Forma Contida",
                Resultado = pode ? 1 : 0,
                Mensagem = pode
                    ? "O círculo cabe dentro do retângulo."
                    : "O círculo é grande demais para caber no retângulo."
            });
        }

        // Retângulo dentro de círculo
        if (tipoInterno == "retangulo" && tipoExterno == "circulo")
        {
            double diagonal = Math.Sqrt(Math.Pow(largura, 2) + Math.Pow(altura, 2));
            bool pode = diagonal <= 2 * raio;
            return Ok(new FormaResponseDTO
            {
                TipoForma = "Validação",
                Operacao = "Forma Contida",
                Resultado = pode ? 1 : 0,
                Mensagem = pode
                    ? "O retângulo cabe dentro do círculo."
                    : "O retângulo não cabe dentro do círculo."
            });
        }

        return BadRequest(new FormaResponseDTO
        {
            TipoForma = "Validação",
            Operacao = "Forma Contida",
            Resultado = 0,
            Mensagem = "Combinação de formas não suportada."
        });
    }
}
