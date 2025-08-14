
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

public class SoapClient
{
    // Public test SOAP service: https://www.dneonline.com/calculator.asmx?WSDL
    private const string Endpoint = "https://www.dneonline.com/calculator.asmx";
    private readonly IHttpClientFactory _http;
    public SoapClient(IHttpClientFactory http) { _http = http; }

    public async Task<int> AddAsync(int a, int b)
    {
        var envelope = $@"<?xml version=""1.0"" encoding=""utf-8""?>
<soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance""
               xmlns:xsd=""http://www.w3.org/2001/XMLSchema""
               xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
  <soap:Body>
    <Add xmlns=""http://tempuri.org/"">
      <intA>{a}</intA>
      <intB>{b}</intB>
    </Add>
  </soap:Body>
</soap:Envelope>";
        var req = new HttpRequestMessage(HttpMethod.Post, Endpoint);
        req.Headers.Add("SOAPAction", "\"http://tempuri.org/Add\"");
        req.Content = new StringContent(envelope, Encoding.UTF8, "text/xml");
        var client = _http.CreateClient();
        var res = await client.SendAsync(req);
        res.EnsureSuccessStatusCode();
        var xml = await res.Content.ReadAsStringAsync();

        // naive parse for demo
        var start = xml.IndexOf("<AddResult>");
        var end = xml.IndexOf("</AddResult>");
        if (start >= 0 && end > start)
        {
            var val = xml.Substring(start + 11, end - (start + 11));
            if (int.TryParse(val, out var sum)) return sum;
        }
        throw new System.Exception("SOAP AddResult not found");
    }
}
