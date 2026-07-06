using Microsoft.AspNet.Identity;
using Microsoft.AspNet.SignalR;
using Microsoft.AspNet.SignalR.Hubs;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models;
using WebAPI.Signalr;

namespace WebAPI.SignalR
{
    [HubName("DMDGWebHub")]
    public class DMDGWebHub : Hub
    {
        private readonly static ConnectionMapping<string> _connections = new ConnectionMapping<string>();

        /// <summary>
        /// Push to a specific user
        /// </summary>
        /// <param name="who"></param>
        /// <param name="message"></param>
        public static void PushToUser(string who, ThongBaoViewModel message, DMDGWebHub hub)
        {
            IHubConnectionContext<dynamic> clients = GetClients(hub);
            foreach (var connectionId in _connections.GetConnections(who))
            {
                clients.Client(connectionId).addNotification(message);
            }
        }

        /// <summary>
        /// Push to list users
        /// </summary>
        /// <param name="who"></param>
        /// <param name="message"></param>
        public static void PushToUsers(string[] whos, ThongBaoViewModel message, DMDGWebHub hub)
        {
            IHubConnectionContext<dynamic> clients = GetClients(hub);
            for (int i = 0; i < whos.Length; i++)
            {
                var who = whos[i];
                foreach (var connectionId in _connections.GetConnections(who))
                {
                    clients.Client(connectionId).addNotification(message);
                }
            }

        }

        private static IHubConnectionContext<dynamic> GetClients(DMDGWebHub DMDGWebHub)
        {
            if (DMDGWebHub == null)
                return GlobalHost.ConnectionManager.GetHubContext<DMDGWebHub>().Clients;
            else
                return DMDGWebHub.Clients;
        }

        /// <summary>
        /// Connect user to hub
        /// </summary>
        /// <returns></returns>
        public override Task OnConnected()
        {
            _connections.Add(Context.User.Identity.GetUserId(), Context.ConnectionId);

            return base.OnConnected();
        }

        public override Task OnDisconnected(bool stopCalled)
        {
            _connections.Remove(Context.User.Identity.GetUserId(), Context.ConnectionId);

            return base.OnDisconnected(stopCalled);
        }

        public override Task OnReconnected()
        {
            if (!_connections.GetConnections(Context.User.Identity.GetUserId()).Contains(Context.ConnectionId))
            {
                _connections.Add(Context.User.Identity.GetUserId(), Context.ConnectionId);
            }

            return base.OnReconnected();
        }
    }
}