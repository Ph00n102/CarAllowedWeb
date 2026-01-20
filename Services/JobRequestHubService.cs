using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.JSInterop;
using CarAllowedWeb.Dtos;
using System.Text.Json;
using Microsoft.AspNetCore.Components;

namespace CarAllowedWeb.Services
{
    public class JobRequestHubService : BaseHubService
    {
        private readonly NavigationManager _navigationManager;
        
        public List<JobRequestCarDto> JobRequests { get; private set; } = new();
        public event Action? OnJobRequestsUpdated;

        public JobRequestHubService(IJSRuntime jsRuntime, NavigationManager navigationManager) 
            : base(jsRuntime)
        {
            _navigationManager = navigationManager;
        }

        public override async Task InitializeAsync()
        {
            try
            {
                ConnectionStatus = "กำลังเชื่อมต่อ...";
                IsConnected = false;
                NotifyStateChanged();

                // สร้าง Hub URL ที่ถูกต้อง
                var baseUri = _navigationManager.BaseUri;
                var hubUrl = $"http://localhost:5211/jobRequestHub";
                
                Console.WriteLine($"Connecting to SignalR Hub at: {hubUrl}");

                // สร้าง Hub Connection
                _hubConnection = new HubConnectionBuilder()
                    .WithUrl(hubUrl)
                    .WithAutomaticReconnect(new[] {
                        TimeSpan.Zero,
                        TimeSpan.FromSeconds(2),
                        TimeSpan.FromSeconds(5),
                        TimeSpan.FromSeconds(10),
                        TimeSpan.FromSeconds(30)
                    })
                    .Build();

                // ตั้งค่า Event Handlers
                SetupHubEventHandlers();

                // ตั้งค่า Connection Event Handlers
                SetupConnectionEventHandlers();

                // เริ่มการเชื่อมต่อ
                await _hubConnection.StartAsync();
                
                if (_hubConnection.State == HubConnectionState.Connected)
                {
                    ConnectionStatus = "เชื่อมต่อแล้ว";
                    IsConnected = true;
                    Console.WriteLine("SignalR Hub Connected Successfully");
                    
                    // ทดสอบการเชื่อมต่อ
                    await TestConnection("Client connected");
                }
                else
                {
                    ConnectionStatus = "เชื่อมต่อล้มเหลว";
                    IsConnected = false;
                }
                
                NotifyStateChanged();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"JobRequestHub connection error: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                
                IsConnected = false;
                ConnectionStatus = "เชื่อมต่อล้มเหลว";
                
                NotifyStateChanged();
            }
        }

        private void SetupHubEventHandlers()
        {
            if (_hubConnection == null) return;

            _hubConnection.On<JobRequestCarDto>("ReceiveNewJobRequest", 
                (newJobRequest) =>
            {
                Console.WriteLine($"Received new job request: {newJobRequest.Id}");
                HandleNewJobRequest(newJobRequest);
                return Task.CompletedTask;
            });

            _hubConnection.On<JobRequestCarDto>("ReceiveUpdatedJobRequest", 
                (updatedJobRequest) =>
            {
                Console.WriteLine($"Received updated job request: {updatedJobRequest.Id}");
                HandleUpdatedJobRequest(updatedJobRequest);
                return Task.CompletedTask;
            });

            _hubConnection.On<int>("ReceiveDeletedJobRequest", 
                (id) =>
            {
                Console.WriteLine($"Received deleted job request ID: {id}");
                HandleDeletedJobRequest(id);
                return Task.CompletedTask;
            });

            _hubConnection.On<string>("ReceiveJobRequestUpdate", 
                (message) =>
            {
                Console.WriteLine($"Received update message: {message}");
                NotifyStateChanged();
                return Task.CompletedTask;
            });

            _hubConnection.On<string>("ReceiveTestMessage", 
                (message) =>
            {
                Console.WriteLine($"Test message received: {message}");
                return Task.CompletedTask;
            });
        }

        private void SetupConnectionEventHandlers()
        {
            if (_hubConnection == null) return;

            _hubConnection.Reconnected += (connectionId) =>
            {
                Console.WriteLine($"SignalR Reconnected: {connectionId}");
                ConnectionStatus = "เชื่อมต่อแล้ว";
                IsConnected = true;
                NotifyStateChanged();
                return Task.CompletedTask;
            };

            _hubConnection.Reconnecting += (exception) =>
            {
                Console.WriteLine($"SignalR Reconnecting: {exception?.Message}");
                ConnectionStatus = "กำลังเชื่อมต่อใหม่...";
                IsConnected = false;
                NotifyStateChanged();
                return Task.CompletedTask;
            };

            _hubConnection.Closed += (exception) =>
            {
                Console.WriteLine($"SignalR Closed: {exception?.Message}");
                ConnectionStatus = "การเชื่อมต่อถูกปิด";
                IsConnected = false;
                NotifyStateChanged();
                return Task.CompletedTask;
            };
        }

        private void HandleNewJobRequest(JobRequestCarDto newJobRequest)
        {
            try
            {
                JobRequests.Insert(0, newJobRequest);
                OnJobRequestsUpdated?.Invoke();
                NotifyStateChanged();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error handling new job request: {ex.Message}");
            }
        }

        private void HandleUpdatedJobRequest(JobRequestCarDto updatedJobRequest)
        {
            try
            {
                var existingIndex = JobRequests.FindIndex(x => x.Id == updatedJobRequest.Id);
                if (existingIndex >= 0)
                {
                    JobRequests[existingIndex] = updatedJobRequest;
                    OnJobRequestsUpdated?.Invoke();
                    NotifyStateChanged();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error handling updated job request: {ex.Message}");
            }
        }

        private void HandleDeletedJobRequest(int id)
        {
            try
            {
                var removedCount = JobRequests.RemoveAll(x => x.Id == id);
                if (removedCount > 0)
                {
                    OnJobRequestsUpdated?.Invoke();
                    NotifyStateChanged();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error handling deleted job request: {ex.Message}");
            }
        }

        // เมธอดสำหรับส่งข้อมูล
        public async Task SendNewJobRequest(JobRequestCarDto jobRequest)
        {
            try
            {
                if (_hubConnection?.State == HubConnectionState.Connected)
                {
                    await _hubConnection.SendAsync("SendNewJobRequest", jobRequest);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending new job request: {ex.Message}");
            }
        }

        public async Task SendUpdatedJobRequest(JobRequestCarDto jobRequest)
        {
            try
            {
                if (_hubConnection?.State == HubConnectionState.Connected)
                {
                    await _hubConnection.SendAsync("SendUpdatedJobRequest", jobRequest);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending updated job request: {ex.Message}");
            }
        }

        public async Task SendDeletedJobRequest(int id)
        {
            try
            {
                if (_hubConnection?.State == HubConnectionState.Connected)
                {
                    await _hubConnection.SendAsync("SendDeletedJobRequest", id);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending deleted job request: {ex.Message}");
            }
        }

        public async Task SendJobRequestUpdate(string message)
        {
            try
            {
                if (_hubConnection?.State == HubConnectionState.Connected)
                {
                    await _hubConnection.SendAsync("SendJobRequestUpdate", message);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending job request update: {ex.Message}");
            }
        }

        public async Task TestConnection(string message)
        {
            try
            {
                if (_hubConnection?.State == HubConnectionState.Connected)
                {
                    await _hubConnection.InvokeAsync("TestConnection", message);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error testing connection: {ex.Message}");
            }
        }
    }
}