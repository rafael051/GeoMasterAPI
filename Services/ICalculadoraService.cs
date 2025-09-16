using GeoMasterAPI.Domain.Interfaces;

namespace GeoMasterAPI.Services;

/// <summary>
/// Contrato para o serviço central de cálculos geométricos.
/// </summary>
/// <remarks>
/// Este serviço atua como um **orquestrador**: recebe instâncias de formas geométricas
/// (2D ou 3D) e delega os cálculos para os próprios objetos.
/// 
/// 🔑 Benefícios da arquitetura:
/// - <b>DIP (Dependency Inversion Principle)</b>: 
///   Controllers dependem da abstração (<see cref="ICalculadoraService"/>), e não da implementação concreta.
/// - <b>OCP (Open/Closed Principle)</b>: 
///   Novas formas geométricas podem ser adicionadas sem modificar o contrato.
/// - <b>SRP (Single Responsibility Principle)</b>: 
///   Cada forma é responsável por seus cálculos, enquanto o serviço apenas coordena.
/// </remarks>
public interface ICalculadoraService
{
    /// <summary>
    /// Executa o cálculo de área de uma forma 2D (ex.: círculo, retângulo).
    /// </summary>
    /// <param name="forma">Instância de uma forma que implementa <see cref="ICalculos2D"/>.</param>
    /// <returns>Valor numérico correspondente à área.</returns>
    double CalcularArea(ICalculos2D forma);

    /// <summary>
    /// Executa o cálculo de perímetro de uma forma 2D.
    /// </summary>
    /// <param name="forma">Instância de uma forma que implementa <see cref="ICalculos2D"/>.</param>
    /// <returns>Valor numérico correspondente ao perímetro.</returns>
    double CalcularPerimetro(ICalculos2D forma);

    /// <summary>
    /// Executa o cálculo de volume de uma forma 3D (ex.: esfera).
    /// </summary>
    /// <param name="forma">Instância de uma forma que implementa <see cref="ICalculos3D"/>.</param>
    /// <returns>Valor numérico correspondente ao volume.</returns>
    double CalcularVolume(ICalculos3D forma);

    /// <summary>
    /// Executa o cálculo de área superficial de uma forma 3D.
    /// </summary>
    /// <param name="forma">Instância de uma forma que implementa <see cref="ICalculos3D"/>.</param>
    /// <returns>Valor numérico correspondente à área superficial.</returns>
    double CalcularAreaSuperficial(ICalculos3D forma);
}
