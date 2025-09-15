using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using ChatApp.Context;
using ChatApp.Model;

namespace ChatApp.Service;

public class SocketHandler
{
    private static readonly Dictionary<WebSocket, int> _clients = new();
    
    private readonly ChatContext _context;

    public SocketHandler(ChatContext context)
    {
        _context = context;
    }

    public async Task Handle(WebSocket socket, int roomId)
    {
        _clients[socket] = roomId;
        
        var history = _context.Messages
            .Where(m => m.ChatRoomId == roomId)
            .OrderBy(m => m.SentAt)
            .ToList();

        foreach (var msg in history)
        {
            var json = JsonSerializer.Serialize(msg);
            await socket.SendAsync(Encoding.UTF8.GetBytes(json), 
                WebSocketMessageType.Text, true, CancellationToken.None);
        }
        
        var buffer = new byte[1024 * 4];

        while (socket.State == WebSocketState.Open)
        {
            var result = await socket.ReceiveAsync(buffer, CancellationToken.None);

            if (result.MessageType == WebSocketMessageType.Close)
            {
                _clients.Remove(socket);
                await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None);
                
            }
            else
            {
                var json = Encoding.UTF8.GetString(buffer, 0, result.Count);
                var msg = JsonSerializer.Deserialize<Message>(json);

                if (msg != null)
                {
                    
                    msg.SentAt = DateTime.Now;
                    msg.ChatRoomId = roomId;
                    
                    _context.Messages.Add(msg);
                    await _context.SaveChangesAsync();
                    
                    var outJson = JsonSerializer.Serialize(msg);
                    var bytes = Encoding.UTF8.GetBytes(outJson);

                    foreach (var kv in _clients.Where(c => c.Value == roomId))
                    {
                        if (kv.Key.State == WebSocketState.Open)
                        {
                            await kv.Key.SendAsync(bytes, WebSocketMessageType.Text, true, CancellationToken.None);
                        }
                    }
                }
            }
        }
    }
}