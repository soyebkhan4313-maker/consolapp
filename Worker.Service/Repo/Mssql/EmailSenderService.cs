

namespace Service.Repo.Mssql
{
    public class WorkerService : IWorkerSender
    {

        public WorkerService()
        {

        }

        public string SendWorker()
        {
            return "Mssql Worker Service Called";
        }

    }
}
