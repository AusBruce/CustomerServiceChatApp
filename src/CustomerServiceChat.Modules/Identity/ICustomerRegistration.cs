using System.Threading;
using System.Threading.Tasks;

namespace CustomerServiceChat.Modules.Identity;

// Callers cannot select a role or learn whether a customer was inserted.
public interface ICustomerRegistration
{
    Task RegisterAsync(string first, string last, string email, string password, CancellationToken cancellation);
}
