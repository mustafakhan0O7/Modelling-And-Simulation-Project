using QueueSimulator.Web.Services;
using QueueSimulator.Web.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
namespace QueueSimulator.Tests;
public class InputChoiceTests
{
 // Inputs are mean times only: each form shows one mean field and no rate toggle.
 [Theory][InlineData(true,"Mean inter-arrival time")][InlineData(false,"Mean service time")]
 public async Task FormRendersOnlyTheMeanTimeField(bool arrival,string expected)
 {
  using var services=new ServiceCollection().AddLogging().BuildServiceProvider();await using var renderer=new HtmlRenderer(services,services.GetRequiredService<ILoggerFactory>());
  var html=await renderer.Dispatcher.InvokeAsync(async ()=>{var output=await renderer.RenderComponentAsync<ProcessInputForm>(ParameterView.FromDictionary(new Dictionary<string,object?>{{nameof(ProcessInputForm.Input),new ProcessInputDto()},{nameof(ProcessInputForm.Arrival),arrival}}));return output.ToHtmlString();});
  Assert.Contains(expected,html);Assert.DoesNotContain("Arrival rate",html);Assert.DoesNotContain("Service rate",html);Assert.DoesNotContain(">Rate ",html);Assert.DoesNotContain("per minute",html);Assert.DoesNotContain("Mean duration",html);
 }
 [Fact]public async Task MissingErrorRendersNoErrorPanel()
 {
  using var services=new ServiceCollection().AddLogging().BuildServiceProvider();await using var renderer=new HtmlRenderer(services,services.GetRequiredService<ILoggerFactory>());
  var html=await renderer.Dispatcher.InvokeAsync(async ()=>{var output=await renderer.RenderComponentAsync<ValidationSummary>();return output.ToHtmlString();});Assert.DoesNotContain("role=\"alert\"",html);Assert.DoesNotContain("State.Error",html);
 }
 private sealed class ResolveHandler : HttpMessageHandler
 {
  protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage message,CancellationToken ct)
  {
   var body=await message.Content!.ReadAsStringAsync(ct);var request=System.Text.Json.JsonSerializer.Deserialize<CalculateRequest>(body,QueueApiClient.Json)!;
   var result=new ConfigurationValidator().Resolve(request);
   return new(System.Net.HttpStatusCode.OK){Content=new StringContent(System.Text.Json.JsonSerializer.Serialize(result,QueueApiClient.Json),System.Text.Encoding.UTF8,"application/json")};
  }
 }
 private static QueueState NewState()=>new(new QueueApiClient(new HttpClient(new ResolveHandler()){BaseAddress=new Uri("http://localhost/")}));
 // The page never keeps a rate as an input: a stray rate is dropped and the mean is what counts.
 [Fact]public async Task StateKeepsMeanTimesOnly()
 {
  using var state=NewState();
  state.Draft.Arrival.Rate=new(6,TimeUnit.Hour);state.Draft.Service.Rate=new(10,TimeUnit.Hour);
  await state.InputsChanged();
  Assert.Null(state.Draft.Arrival.Rate);Assert.Null(state.Draft.Service.Rate);
  Assert.Equal(10,state.Draft.Arrival.Mean!.Value,12);Assert.Equal(6,state.Draft.Service.Mean!.Value,12);
  Assert.True(state.Resolution!.CalculationReady);
 }
 // Switching to Uniform and back keeps the same mean time.
 [Fact]public void DistributionRoundTripKeepsTheMean()
 {
  using var state=NewState();
  state.SetDistribution(false,DistributionKind.Uniform);
  Assert.Equal(3,state.Draft.Service.Minimum!.Value,12);Assert.Equal(9,state.Draft.Service.Maximum!.Value,12);Assert.Null(state.Draft.Service.Mean);
  state.SetDistribution(false,DistributionKind.Exponential);
  Assert.Equal(6,state.Draft.Service.Mean!.Value,12);Assert.Null(state.Draft.Service.Rate);
 }
 [Fact]public void MixedEntryGivesSameTheoryAsBothMeans()
 {
  var calc=new QueueCalculator();var v=new ConfigurationValidator();
  var means=calc.Calculate(v.Resolve(new(){Arrival=new(){Mean=new(10)},Service=new(){Mean=new(6)}}));
  var mixed=calc.Calculate(v.Resolve(new(){Arrival=new(){Rate=new(6,TimeUnit.Hour)},Service=new(){Mean=new(360,TimeUnit.Second)}}));
  var reverse=calc.Calculate(v.Resolve(new(){Arrival=new(){Mean=new(1.0/6,TimeUnit.Hour)},Service=new(){Rate=new(10,TimeUnit.Hour)}}));
  foreach(var c in new[]{mixed,reverse}){Assert.Equal(means.Metrics.Rho!.Value,c.Metrics.Rho!.Value,10);Assert.Equal(means.Metrics.Wq!.Value,c.Metrics.Wq!.Value,6);Assert.Equal(means.Metrics.W!.Value,c.Metrics.W!.Value,6);}
 }
}
