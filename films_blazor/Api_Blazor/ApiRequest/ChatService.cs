using Api_Blazor.ApiRequest.Model;
using Microsoft.AspNetCore.SignalR.Client;
using System.Text.Json;

namespace Api_Blazor.ApiRequest;

public class ChatService : IAsyncDisposable
{
    private readonly ApiSettings _apiSettings;
    private HubConnection? _hubConnection;
    public HubConnection? Hub => _hubConnection; 
    public List<ChatMessage> ChatMessages { get; set; } = new();
    public event Action? OnMessageReceived;

    public ChatService(ApiSettings apiSettings)
    {
        _apiSettings = apiSettings;
    }

    public async Task Connect(int? filmId, int? currentUserId, int? recipientId)
    {
        ChatMessages.Clear();
        if (_hubConnection != null)
        {
            await _hubConnection.StopAsync();
            await _hubConnection.DisposeAsync();
        }
        
        _hubConnection = new HubConnectionBuilder()
            .WithUrl(_apiSettings.ChatHubUrl)
            .WithAutomaticReconnect()
            .Build();
        _hubConnection.On<ChatMessage>("ReceiveMessage", (message) =>
        {
            if (message != null && !ChatMessages.Any(m => m.id_Message == message.id_Message))
            {
                ChatMessages.Add(message);
                OnMessageReceived?.Invoke();
            }
        });
        
        _hubConnection.On<int>("MessageDeleted", (messageId) =>
        {
            ChatMessages.RemoveAll(m => m.id_Message == messageId);
            OnMessageReceived?.Invoke();
        });
        
        _hubConnection.On<int, string?, string?>("MessageUpdated", (messageId, newContent, newImageUrl) =>
        {
            var msg = ChatMessages.FirstOrDefault(m => m.id_Message == messageId);
            if (msg != null)
            {
                msg.Content = newContent; 
                msg.ImageUrl = newImageUrl; 
                OnMessageReceived?.Invoke();
            }
        });



        try
        {
            await _hubConnection.StartAsync();
            if (filmId.HasValue)
                await _hubConnection.InvokeAsync("JoinFilmGroup", filmId.Value);
            else if (recipientId.HasValue && currentUserId.HasValue)
                await _hubConnection.InvokeAsync("JoinPrivateGroup", currentUserId.Value, recipientId.Value);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[SignalR] ОШИБКА ПОДКЛЮЧЕНИЯ: {ex.Message}");
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_hubConnection != null)
        {
            await _hubConnection.StopAsync();
            await _hubConnection.DisposeAsync();
            _hubConnection = null;
        }
    }
}
