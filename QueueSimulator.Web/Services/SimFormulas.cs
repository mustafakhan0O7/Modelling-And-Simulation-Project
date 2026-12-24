using System.Globalization;
using QueueSimulator.Contracts;
using QueueSimulator.Core.Simulation;

namespace QueueSimulator.Web.Services;

/// <summary>The random-variate formula each simulated process uses, in symbols and with the entered numbers.</summary>
public static class SimFormulas
{
 public static string Symbolic(DistributionKind d)=>d switch
 {
  DistributionKind.Poisson=>"x where Lookup(x) ≤ R ≤ Cumulative(x)",
  DistributionKind.Uniform=>"X = a + (b − a) · R",
  DistributionKind.Normal=>"X = μ + σ · √(−2 ln R₁) · cos(2π R₂)",
  DistributionKind.Gamma=>"X = −θ · ln(R₁ · … · Rₖ)",
  _=>"X = −μ · ln(R)"
 };

 /// <summary>The formula with the entered values, e.g. "X = −μ · ln(R) = −7.45 · ln(R)".</summary>
 public static string WithNumbers(SimulationProcessDto p)=>p.Distribution switch
 {
  DistributionKind.Poisson=>$"{Symbolic(p.Distribution)} (Poisson table, λ = {N(p.Mean)})",
  DistributionKind.Uniform=>$"{Symbolic(p.Distribution)} = {N(p.Minimum)} + {N(p.Maximum-p.Minimum)} · R",
  DistributionKind.Normal=>$"{Symbolic(p.Distribution)} = {N(p.Mean)} + {N(p.StandardDeviation)} · √(−2 ln R₁) · cos(2π R₂)",
  DistributionKind.Gamma=>Gamma(p),
  _=>$"{Symbolic(p.Distribution)} = −{N(p.Mean)} · ln(R)"
 };

 private static string Gamma(SimulationProcessDto p)
 {
  if(p.Shape is not double k||p.Scale is not double theta||k<=0||theta<=0)return Symbolic(p.Distribution);
  var g=SimulationEngine.GammaForSimulation(k,theta);
  return $"{Symbolic(p.Distribution)} = −{N(g.Theta)} · ln(R₁ · … · R{Sub(g.K)})  (k = {g.K})";
 }

 /// <summary>How the number of customers was decided, as one sentence.</summary>
 public static string CustomerSentence(SimulationRequest q,int customers,int? tableRows,string unitPlural)=>q.CustomerMode switch
 {
  CustomerCountMode.PoissonTable=>$"Number of customers: no time limit, so one customer per row of the Poisson table ({tableRows??customers} customers).",
  CustomerCountMode.UntilTime=>$"Number of customers: arrivals continue until time {N(q.CloseTime)} {unitPlural}, which gave {customers} customers.",
  _=>$"Number of customers: fixed at {customers}."
 };

 private static string Sub(int k)=>string.Concat(k.ToString(CultureInfo.InvariantCulture).Select(c=>(char)('₀'+(c-'0'))));
 private static string N(double? v)=>v is double x?Math.Round(x,4).ToString("0.####",CultureInfo.InvariantCulture):"…";
}
