using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace EthiopianHealthcare.Api.Hubs
{
    [Authorize]
    public class NotificationHub : Hub
    {
        // We don't need methods here; the server will push to the clients.
    }
}
