using GeoMasterAPI.Domain.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace GeoMasterAPI.Domain.Models;

/// <summary>
/// Representa um círculo no plano 2D.
/// </summary>
/// <remarks>
/// Responsabilidade única: encapsular a propriedade <see cref="Raio"/>
/// e os cálculos matemáticos de área e perímetro.
/// 
/// Fórmulas utilizadas:
/// - Área = π * r²
/// - Perímetro (circunferência) = 2 * π * r
/// 
/// Usa a classe <see cref="Math"/> para maior precisão.
/// </remarks>
public class Circulo : ICalculos2D
{
    /// <summary>
    /// Raio do círculo.
    /// </summary>
    [Required, Range(0.01, double.MaxValue, ErrorMessage = "O raio deve ser maior que zero.")]
    public double Raio { get; set; }

    /// <inheritdoc/>
    public double CalcularArea() => Math.PI * Math.Pow(Raio, 2);

    /// <inheritdoc/>
    public double CalcularPerimetro() => 2 * Math.PI * Raio;
}
