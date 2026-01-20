using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.JSInterop;

namespace CarAllowedWeb.Services
{
    public abstract class BaseHubService
    {
        protected HubConnection? _hubConnection;
        protected readonly IJSRuntime _jsRuntime;
        
        public bool IsConnected { get; protected set; }
        public string ConnectionStatus { get; protected set; } = "ยังไม่ได้เชื่อมต่อ";
        
        // Event สำหรับการแจ้งเตือนเมื่อสถานะเปลี่ยน
        public event Action? OnChange;
        
        protected void NotifyStateChanged() => OnChange?.Invoke();

        protected BaseHubService(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public abstract Task InitializeAsync();

        public async Task DisposeAsync()
        {
            if (_hubConnection != null)
            {
                await _hubConnection.DisposeAsync();
                IsConnected = false;
                ConnectionStatus = "เชื่อมต่อถูกปิด";
                NotifyStateChanged();
            }
        }

        public async Task SendAsync(string methodName, params object[] args)
        {
            if (_hubConnection != null && IsConnected)
            {
                try
                {
                    await _hubConnection.SendAsync(methodName, args);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error sending message: {ex.Message}");
                }
            }
        }

        public async Task InvokeAsync(string methodName, params object[] args)
        {
            if (_hubConnection != null && IsConnected)
            {
                try
                {
                    await _hubConnection.InvokeAsync(methodName, args);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error invoking method: {ex.Message}");
                }
            }
        }
    }
}