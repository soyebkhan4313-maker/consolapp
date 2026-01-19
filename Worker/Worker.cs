using Microsoft.Extensions.Hosting;
using Service.Repo;

namespace ConsoleApp1
{
    public class Worker : IHostedService
    {
        private readonly IWorkerSender _WorkerService;
        public Worker(IWorkerSender service)
        {
            _WorkerService = service;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            Console.WriteLine(_WorkerService.SendWorker());

        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}