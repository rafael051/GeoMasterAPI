using GeoMasterAPI.Domain.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace GeoMasterAPI.Domain.Models;

/// <summary>
/// Representa uma esfera no espaço 3D.
/// </summary>
/// <remarks>
/// Responsabilidade única: encapsular a propriedade <see cref="Raio"/>
/// e implementar os cálculos de área superficial e volume.
/// 
/// Fórmulas utilizadas:
/// - Volume = (4/3) * π * r³
/// - Área superficial = 4 * π * r²
/// </remarks>
public class Esfera : ICalculos3D
{
    /// <summary>
    /// Raio da esfera.
    /// </summary>
    [Required, Range(0.01, double.MaxValue)]
    public double Raio { get; set; }

    /// <inheritdoc/>
    public double CalcularVolume() => (4.0 / 3.0) * Math.PI * Math.Pow(Raio, 3);

    /// <inheritdoc/>
    public double CalcularAreaSuperficial() => 4 * Math.PI * Math.Pow(Raio, 2);
}
