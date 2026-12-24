using QueueSimulator.Web.Services;
using QueueSimulator.Web.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace QueueSimulator.Tests.Components;

// The "How values were generated" card and the help line under each input.
public class GeneratedValuesTests
{
 [Fact]public void ClassMethodFormulasCarryTheEnteredNumbers()
 {
  Assert.Equal("x where Lookup(x) ≤ R ≤ Cumulative(x) (Poisson table, λ = 2.65)",SimFormulas.WithNumbers(new(){Distribution=DistributionKind.Poisson,Mean=2.65}));
  Assert.Equal("X = −μ · ln(R) = −7.45 · ln(R)",SimFormulas.WithNumbers(new(){Distribution=DistributionKind.Exponential,Mean=7.45}));
  Assert.Equal("X = a + (b − a) · R = 2 + 4 · R",SimFormulas.WithNumbers(new(){Distribution=DistributionKind.Uniform,Minimum=2,Maximum=6}));
  Assert.Equal("X = −θ · ln(R₁ · … · Rₖ) = −2 · ln(R₁ · … · R₃)  (k = 3)",SimFormulas.WithNumbers(new(){Distribution=DistributionKind.Gamma,Shape=3,Scale=2}));
 }
 [Fact]public void CustomerSentenceMatchesTheMode()
 {
  Assert.Equal("Number of customers: no time limit, so one customer per row of the Poisson table (12 customers).",SimFormulas.CustomerSentence(new(){CustomerMode=CustomerCountMode.PoissonTable},12,12,"minutes"));
  Assert.Equal("Number of customers: arrivals continue until time 60 minutes, which gave 21 customers.",SimFormulas.CustomerSentence(new(){CustomerMode=CustomerCountMode.UntilTime,CloseTime=60},21,null,"minutes"));
  Assert.Equal("Number of customers: fixed at 8.",SimFormulas.CustomerSentence(new(){CustomerMode=CustomerCountMode.Fixed},8,null,"minutes"));
 }
 [Theory][InlineData(true)][InlineData(false)]
 public async Task EveryProcessFormExplainsItsInputs(bool arrival)
 {
  using var services=new ServiceCollection().AddLogging().BuildServiceProvider();await using var renderer=new HtmlRenderer(services,services.GetRequiredService<ILoggerFactory>());
  var html=await renderer.Dispatcher.InvokeAsync(async ()=>(await renderer.RenderComponentAsync<SimProcessCard>(ParameterView.FromDictionary(new Dictionary<string,object?>{{nameof(SimProcessCard.Process),new SimulationProcessDto{Distribution=DistributionKind.Exponential,Mean=5}},{nameof(SimProcessCard.Arrival),arrival}}))).ToHtmlString());
  Assert.Contains("field-help",html);Assert.DoesNotContain("per minute",html);Assert.DoesNotContain("rate ",html);
  Assert.Contains(arrival?"Average time between two arrivals":"Average time one server spends",html);
 }
}
