

namespace Service.Repo.PgSql
{
    public class WorkerService : IWorkerSender
    {

        public WorkerService()
        {

        }

        public string SendWorker()
        {
            return "PgSql Worker Service Called";
        }

    }
}
