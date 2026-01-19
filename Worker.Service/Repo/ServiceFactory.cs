
using Service.Repo;

namespace Service.Repo
{
    public class ServiceFactory
    {
        public static IWorkerSender GetService()
        {
            //condition wise return service
            return new Service.Repo.Mssql.WorkerService();
        }
    }
}
