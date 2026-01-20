using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.Text.Json;

namespace CarAllowedWeb.Services
{
    public class SignalRService : IAsyncDisposable
    {
        private readonly IJSRuntime _jsRuntime;
        private DotNetObjectReference<SignalRService>? _dotNetRef;
        private bool _isInitialized = false;

        public event Action<object>? OnNewJobRequest;
        public event Action<object>? OnJobRequestUpdated;
        public event Action<int>? OnJobRequestCancelled;

        public SignalRService(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public async Task InitializeAsync()
        {
            if (_isInitialized) return;

            try
            {
                Console.WriteLine("Initializing SignalR service...");
                
                // สร้าง reference ไปยัง .NET instance
                _dotNetRef = DotNetObjectReference.Create(this);
                
                // เรียกใช้ JavaScript เพื่อเริ่มการเชื่อมต่อ
                var result = await _jsRuntime.InvokeAsync<bool>(
                    "initializeSignalR", 
                    _dotNetRef
                );
                
                if (result)
                {
                    _isInitialized = true;
                    Console.WriteLine("SignalR service initialized successfully");
                }
                else
                {
                    Console.WriteLine("SignalR service initialization failed");
                    // ลองอีกครั้งหลังจาก 5 วินาที
                    await Task.Delay(5000);
                    await InitializeAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SignalR initialization error: {ex.Message}");
                // ลองอีกครั้งหลังจาก 5 วินาที
                await Task.Delay(5000);
                await InitializeAsync();
            }
        }

        // Methods ที่จะถูกเรียกจาก JavaScript
        [JSInvokable]
        public async Task HandleNewJobRequest(object jobRequest)
        {
            try
            {
                Console.WriteLine("SignalRService: Handling new job request");
                OnNewJobRequest?.Invoke(jobRequest);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in HandleNewJobRequest: {ex.Message}");
            }
        }

        [JSInvokable]
        public async Task HandleJobRequestUpdated(object jobRequest)
        {
            try
            {
                Console.WriteLine("SignalRService: Handling job request update");
                OnJobRequestUpdated?.Invoke(jobRequest);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in HandleJobRequestUpdated: {ex.Message}");
            }
        }

        [JSInvokable]
        public async Task HandleJobRequestCancelled(int id)
        {
            try
            {
                Console.WriteLine($"SignalRService: Handling job request cancellation for ID: {id}");
                OnJobRequestCancelled?.Invoke(id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in HandleJobRequestCancelled: {ex.Message}");
            }
        }

        public async Task SendNewJobRequestAsync(object jobRequest)
        {
            try
            {
                Console.WriteLine($"SignalRService: Sending new job request");
                await _jsRuntime.InvokeVoidAsync("sendNewJobRequest", jobRequest);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending via SignalR: {ex.Message}");
            }
        }

        public async Task SendJobRequestUpdatedAsync(object jobRequest)
        {
            try
            {
                await _jsRuntime.InvokeVoidAsync("sendJobRequestUpdated", jobRequest);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending update via SignalR: {ex.Message}");
            }
        }

        public async Task SendJobRequestCancelledAsync(int id)
        {
            try
            {
                await _jsRuntime.InvokeVoidAsync("sendJobRequestCancelled", id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending cancellation via SignalR: {ex.Message}");
            }
        }

        public async Task TestConnectionAsync()
        {
            try
            {
                Console.WriteLine("SignalRService: Testing connection...");
                var result = await _jsRuntime.InvokeAsync<bool>("testSignalRConnection");
                Console.WriteLine($"Test result: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Test connection error: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> IsConnectedAsync()
        {
            try
            {
                var state = await _jsRuntime.InvokeAsync<string>("getSignalRConnectionState");
                return state == "Connected";
            }
            catch
            {
                return false;
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (_dotNetRef != null)
            {
                _dotNetRef.Dispose();
            }
        }
    }
}