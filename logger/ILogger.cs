using System.Threading.Tasks;

namespace ChatBox.Utils
{
    public interface ILogger
    {
        Task LogAsync(string message);
    }
}
