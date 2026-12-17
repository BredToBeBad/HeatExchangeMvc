using HeatExchangeMvc.Models;
namespace HeatExchangeMvc.Services;
public class HeatExchangeCalculator {
 public CalculationResult Calculate(CalculationInput p) {
  if(p.LayerHeight<=0||p.ShaftDiameter<=0||p.GasVelocity<=0||p.GasVolumetricHeatCapacity<=0||p.MaterialMassFlow<=0||p.MaterialSpecificHeat<=0||p.VolumetricHeatTransferCoefficient<=0||p.NumberOfIntervals<2||p.NumberOfIntervals>200) throw new ArgumentException("Проверьте положительность параметров и число интервалов (2–200).");
  double s=Math.PI*p.ShaftDiameter*p.ShaftDiameter/4;
  double cg=p.GasVelocity*s*p.GasVolumetricHeatCapacity*1000;
  double cm=p.MaterialMassFlow*p.MaterialSpecificHeat*1000;
  double m=cm/cg, l=p.VolumetricHeatTransferCoefficient*s*p.LayerHeight/cg, k=1-1/m;
  double f=Math.Abs(k)<1e-10?l:(Math.Exp(k*l)-1)/k;
  double d0=-1/(f/m+Math.Exp(k*l));
  var r=new CalculationResult {CrossSectionArea=s,GasHeatCapacityRate=cg,MaterialHeatCapacityRate=cm,CapacityRatio=m,DimensionlessLayerHeight=l,K=k,InitialRelativeDifference=d0};
  for(int i=0;i<=p.NumberOfIntervals;i++) {
   double y=p.LayerHeight*i/p.NumberOfIntervals, x=p.VolumetricHeatTransferCoefficient*s*y/cg, e=Math.Exp(k*x);
   double tm=Math.Abs(k)<1e-10?1+d0*x/m:1+(d0/m)*(e-1)/k;
   double delta=d0*e, tg=tm+delta;
   double t=p.GasInletTemperature+(p.MaterialInletTemperature-p.GasInletTemperature)*tm;
   double T=p.GasInletTemperature+(p.MaterialInletTemperature-p.GasInletTemperature)*tg;
   r.Points.Add(new(Math.Round(y,6),Math.Round(x,6),Math.Round(t,3),Math.Round(T,3),Math.Round(Math.Abs(T-t),3)));
  }
  return r;
 }
}
