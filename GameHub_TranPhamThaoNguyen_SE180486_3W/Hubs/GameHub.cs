using Microsoft.AspNetCore.SignalR;

namespace GameHub_TranPhamThaoNguyen_SE180486_3W.Hubs
{
    public class GameHub : Hub
    {
        public async Task SendGameUpdated(string message)
        {
            await Clients.All.SendAsync("ReceiveGameUpdated", message);
        }
        public async Task SendGameDeleted(string message)
        {
            await Clients.All.SendAsync("ReceiveGameDeleted", message);
        }
    }
}
