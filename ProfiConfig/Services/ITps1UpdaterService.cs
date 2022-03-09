using System.Threading;
using System.Threading.Tasks;

namespace ProfiConfig.Services
{
    public interface ITps1UpdaterService
    {
        void ValidateFiles();
        Task WriteControlFileAsync(Tps1UpdaterService.LoadSelector selector, CancellationToken token);
    }
}