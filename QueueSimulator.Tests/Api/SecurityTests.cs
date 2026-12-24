using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;
namespace QueueSimulator.Tests;

public sealed class SecurityTests
{
 [Theory][InlineData("/")][InlineData("/health")][InlineData("/api/options")]
 public async Task EveryResponseCarriesTheSecurityHeaders(string path)
 {
  using var factory=new WebApplicationFactory<Program>();using var response=await factory.CreateClient().GetAsync(path);
  Assert.Equal("nosniff",response.Headers.GetValues("X-Content-Type-Options").Single());
  Assert.Equal("DENY",response.Headers.GetValues("X-Frame-Options").Single());
  Assert.Contains("frame-ancestors 'none'",response.Headers.GetValues("Content-Security-Policy").Single());
 }
 [Fact]public async Task ThePageOnlyAllowsItsOwnFiles()
 {
  using var factory=new WebApplicationFactory<Program>();var html=await factory.CreateClient().GetStringAsync("/");
  var policy=Regex.Match(html,"http-equiv=\"Content-Security-Policy\" content=\"([^\"]+)\"").Groups[1].Value;
  Assert.Contains("default-src 'none'",policy);Assert.Contains("script-src 'self' 'wasm-unsafe-eval'",policy);Assert.DoesNotContain("http",policy);
  Assert.DoesNotMatch("(src|href)=\"(https?:)?//",html);
 }
 [Fact]public async Task TooManyRequestsAreRefused()
 {
  using var factory=new WebApplicationFactory<Program>();var http=factory.CreateClient();
  for(var i=0;i<300;i++){using var ok=await http.GetAsync("/api/options");Assert.Equal(HttpStatusCode.OK,ok.StatusCode);}
  using var refused=await http.GetAsync("/api/options");Assert.Equal(HttpStatusCode.TooManyRequests,refused.StatusCode);
 }
 [Theory][InlineData("not json")][InlineData("{\"model\":\"<script>\"}")][InlineData("")]
 public async Task BadInputIsRefusedWithoutDetails(string body)
 {
  using var factory=new WebApplicationFactory<Program>().WithWebHostBuilder(b=>b.UseSetting("environment","Production"));
  using var response=await factory.CreateClient().PostAsync("/api/simulate",new StringContent(body,Encoding.UTF8,"application/json"));
  Assert.Equal(HttpStatusCode.BadRequest,response.StatusCode);
  var text=await response.Content.ReadAsStringAsync();Assert.DoesNotContain("   at ",text);Assert.DoesNotContain("<script>",text);
 }
}
