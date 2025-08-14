
using System.Net.Http.Json;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer(); builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();
var app = builder.Build(); app.UseSwagger(); app.UseSwaggerUI();

app.MapGet("/api/aggregate", async (IHttpClientFactory f) =>
{
    var http = f.CreateClient();
    // REST sample
    var rest = await http.GetFromJsonAsync<object>("https://api.github.com/zen", new System.Text.Json.JsonSerializerOptions());
    // SOAP placeholder
    var soap = "SOAP call goes here (see Services/SoapClient.cs)";
    return new { rest, soap };
});
app.Run();
