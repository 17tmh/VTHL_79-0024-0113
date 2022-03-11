using System.Threading;
using System.Threading.Tasks;

namespace ProfiConfig.Services
{
    public interface ITps1UpdaterService
    {
        void ConsumeSelectedDevice();
        void ValidateFiles();
        Task WriteControlFileAsync(Tps1UpdaterSelector selector, CancellationToken token);
        void DeleteControlFile();
    }
}