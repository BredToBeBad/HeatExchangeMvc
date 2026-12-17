namespace HeatExchangeMvc.Models;
public class CalculationResult {
 public double CrossSectionArea {get;set;}
 public double GasHeatCapacityRate {get;set;}
 public double MaterialHeatCapacityRate {get;set;}
 public double CapacityRatio {get;set;}
 public double DimensionlessLayerHeight {get;set;}
 public double K {get;set;}
 public double InitialRelativeDifference {get;set;}
 public List<TemperaturePoint> Points {get;set;}=[];
}
