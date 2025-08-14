using System;
using System.ServiceModel;
using System.Threading.Tasks;

namespace SoapClientSample
{
    [ServiceContract]
    public interface ICalculator
    {
        [OperationContract]
        double Add(double a, double b);
    }

    public class Program
    {
        public static async Task Main(string[] args)
        {
            var binding = new BasicHttpBinding();
            var endpoint = new EndpointAddress("http://www.dneonline.com/calculator.asmx");
            var channelFactory = new ChannelFactory<ICalculator>(binding, endpoint);
            var client = channelFactory.CreateChannel();

            double result = client.Add(5, 10);
            Console.WriteLine($"SOAP Add Result: {result}");
        }
    }
}
