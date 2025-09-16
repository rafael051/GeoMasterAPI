namespace GeoMasterAPI.Domain.Interfaces;

/// <summary>
/// Interface que define os cálculos básicos para formas geométricas bidimensionais (2D).
/// </summary>
/// <remarks>
/// Responsabilidade: garantir que qualquer forma 2D (ex.: círculo, retângulo, triângulo)
/// implemente métodos para cálculo de área e perímetro.
/// 
/// Este contrato respeita o princípio da segregação de interfaces (ISP),
/// evitando que uma forma 2D seja obrigada a implementar métodos de formas 3D.
/// </remarks>
public interface ICalculos2D
{
    /// <summary>
    /// Calcula a área da forma 2D.
    /// </summary>
    /// <returns>Área da forma em unidades quadradas.</returns>
    double CalcularArea();

    /// <summary>
    /// Calcula o perímetro da forma 2D.
    /// </summary>
    /// <returns>Perímetro da forma em unidades lineares.</returns>
    double CalcularPerimetro();
}
