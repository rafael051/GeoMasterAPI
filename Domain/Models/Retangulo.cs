using GeoMasterAPI.Domain.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace GeoMasterAPI.Domain.Models;

/// <summary>
/// Representa um retângulo no plano 2D.
/// </summary>
/// <remarks>
/// Responsabilidade única: encapsular as propriedades <see cref="Largura"/> e <see cref="Altura"/>,
/// além de fornecer os cálculos de área e perímetro.
/// 
/// Fórmulas utilizadas:
/// - Área = base * altura
/// - Perímetro = 2 * (base + altura)
/// </remarks>
public class Retangulo : ICalculos2D
{
    /// <summary>
    /// Largura (base) do retângulo.
    /// </summary>
    [Required, Range(0.01, double.MaxValue)]
    public double Largura { get; set; }

    /// <summary>
    /// Altura do retângulo.
    /// </summary>
    [Required, Range(0.01, double.MaxValue)]
    public double Altura { get; set; }

    /// <inheritdoc/>
    public double CalcularArea() => Largura * Altura;

    /// <inheritdoc/>
    public double CalcularPerimetro() => 2 * (Largura + Altura);
}
