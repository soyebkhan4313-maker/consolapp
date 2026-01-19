using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Service.Repo;
using Worker.Service.Repo;

namespace ConsoleApp1
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                //Log.Information("Application starting up");
                CreateHostBuilder(args).Build().Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public static IHostBuilder CreateHostBuilder(string[] args) =>
           Host.CreateDefaultBuilder(args)
               .ConfigureServices((context, services) =>
               {
                   // Depenedency inject why use ? register all component of fast report file
                   // Summary:
                   //     Contains all registered report items such as objects, export filters, wizards.
                   //
                   // Remarks:
                   //     Use this class to register own components, wizards, export filters or another
                   //     items that need to be serialized to/from a report file.
                   services.AddHostedService<Worker>();
                   services.AddScoped<IWorkerSender>(x => { return ServiceFactory.GetService(); });
               });
    }
}