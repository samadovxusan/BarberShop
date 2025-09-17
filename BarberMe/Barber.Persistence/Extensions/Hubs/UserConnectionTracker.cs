namespace Barber.Persistence.Extensions.Hubs;

public class UserConnectionTracker
{
    private static readonly Dictionary<Guid, List<string>> _connections = new();

    public static void UserConnected(Guid userId, string connectionId)
    {
        lock (_connections)
        {
            if (!_connections.ContainsKey(userId))
                _connections[userId] = new List<string>();

            _connections[userId].Add(connectionId);
        }
    }

    public static void UserDisconnected(Guid userId, string connectionId)
    {
        lock (_connections)
        {
            if (_connections.ContainsKey(userId))
            {
                _connections[userId].Remove(connectionId);

                if (_connections[userId].Count == 0)
                    _connections.Remove(userId);
            }
        }
    }

    public static bool IsUserOnline(Guid userId)
    {
        lock (_connections)
        {
            return _connections.ContainsKey(userId);
        }
    }

    public static IReadOnlyCollection<Guid> GetOnlineUsers()
    {
        lock (_connections)
        {
            return _connections.Keys.ToList();
        }
    }
}