namespace GeoMasterAPI.Domain.Interfaces;

/// <summary>
/// Interface que define os cálculos básicos para formas geométricas tridimensionais (3D).
/// </summary>
/// <remarks>
/// Responsabilidade: garantir que qualquer forma 3D (ex.: esfera, cubo, cilindro)
/// implemente métodos para cálculo de volume e área superficial.
/// 
/// Mantém a arquitetura aberta à extensão (OCP), permitindo adicionar novas formas
/// sem alterar o contrato existente.
/// </remarks>
public interface ICalculos3D
{
    /// <summary>
    /// Calcula o volume da forma 3D.
    /// </summary>
    /// <returns>Volume da forma em unidades cúbicas.</returns>
    double CalcularVolume();

    /// <summary>
    /// Calcula a área superficial da forma 3D.
    /// </summary>
    /// <returns>Área superficial da forma em unidades quadradas.</returns>
    double CalcularAreaSuperficial();
}
