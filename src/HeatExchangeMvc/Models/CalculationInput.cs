using System.ComponentModel.DataAnnotations;
namespace HeatExchangeMvc.Models;
public class CalculationInput {
 [Range(0.1,100)] public double LayerHeight {get;set;}=3.0;
 [Range(-273.15,2000)] public double MaterialInletTemperature {get;set;}=20.0;
 [Range(-273.15,2000)] public double GasInletTemperature {get;set;}=650.0;
 [Range(0.001,100)] public double GasVelocity {get;set;}=0.73;
 [Range(0.001,100)] public double GasVolumetricHeatCapacity {get;set;}=1.08;
 [Range(0.001,10000)] public double MaterialMassFlow {get;set;}=1.66;
 [Range(0.001,100)] public double MaterialSpecificHeat {get;set;}=1.49;
 [Range(0.1,100000)] public double VolumetricHeatTransferCoefficient {get;set;}=2430.0;
 [Range(0.1,100)] public double ShaftDiameter {get;set;}=2.3;
 [Range(2,200)] public int NumberOfIntervals {get;set;}=6;
 [StringLength(100)] public string? Name {get;set;}="Вариант 13";
}
