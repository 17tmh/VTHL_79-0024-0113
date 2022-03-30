using System.Threading.Tasks;

namespace ProfiConfig.Services
{
    public interface INewModuleService
    {
        Task Run();
        Task<bool> TryCancelRun();
    }
}