using GeoMasterAPI.Domain.Interfaces;

namespace GeoMasterAPI.Services;

/// <summary>
/// Serviço central responsável por orquestrar os cálculos geométricos.
/// </summary>
/// <remarks>
/// Este serviço segue rigorosamente os princípios do SOLID:
/// - <b>SRP (Single Responsibility Principle)</b>: 
///   Focado apenas em delegar cálculos às formas correspondentes.
/// - <b>DIP (Dependency Inversion Principle)</b>: 
///   Depende de interfaces (<see cref="ICalculos2D"/> e <see cref="ICalculos3D"/>) e não de implementações concretas.
/// - <b>OCP (Open/Closed Principle)</b>: 
///   Novas formas podem ser adicionadas sem alterar este serviço, já que basta implementar as interfaces.
/// 
/// Observação:
/// O serviço não contém lógica matemática própria — ele apenas direciona a chamada 
/// para o objeto correto (Círculo, Retângulo, Esfera, etc.).
/// </remarks>
public class CalculadoraService : ICalculadoraService
{
    /// <summary>
    /// Calcula a área de uma forma 2D (ex.: círculo, retângulo).
    /// </summary>
    /// <param name="forma">Instância de uma forma que implementa <see cref="ICalculos2D"/>.</param>
    /// <returns>Área da forma.</returns>
    public double CalcularArea(ICalculos2D forma) => forma.CalcularArea();

    /// <summary>
    /// Calcula o perímetro de uma forma 2D.
    /// </summary>
    /// <param name="forma">Instância de uma forma que implementa <see cref="ICalculos2D"/>.</param>
    /// <returns>Perímetro da forma.</returns>
    public double CalcularPerimetro(ICalculos2D forma) => forma.CalcularPerimetro();

    /// <summary>
    /// Calcula o volume de uma forma 3D (ex.: esfera).
    /// </summary>
    /// <param name="forma">Instância de uma forma que implementa <see cref="ICalculos3D"/>.</param>
    /// <returns>Volume da forma.</returns>
    public double CalcularVolume(ICalculos3D forma) => forma.CalcularVolume();

    /// <summary>
    /// Calcula a área superficial de uma forma 3D.
    /// </summary>
    /// <param name="forma">Instância de uma forma que implementa <see cref="ICalculos3D"/>.</param>
    /// <returns>Área superficial da forma.</returns>
    public double CalcularAreaSuperficial(ICalculos3D forma) => forma.CalcularAreaSuperficial();
}
