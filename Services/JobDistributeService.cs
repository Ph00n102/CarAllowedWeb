using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.JSInterop;
using CarAllowedWeb.Dtos;
using System.Text.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http.Connections; 
namespace CarAllowedWeb.Services
{
    public class JobDistributeService : BaseHubService, IAsyncDisposable
    {
        private readonly NavigationManager _navigationManager;
        private readonly IJSRuntime _jsRuntime;
        private HubConnection? _hubConnection;
        private bool _isDisposed = false;
        
        public List<JobRequestCarDto> JobRequests { get; private set; } = new();
        public event Action? OnJobRequestsUpdated;
        public event Action<string>? OnNotificationReceived;

        // แก้ไข constructor ให้รับ IJSRuntime
        public JobDistributeService(IJSRuntime jsRuntime, NavigationManager navigationManager)
            : base(jsRuntime)
        {
            _navigationManager = navigationManager;
        }

        public override async Task InitializeAsync()
        {
            try
            {
                // ถ้ายังไม่ถูก dispose ให้ dispose ก่อน
                if (_hubConnection != null)
                {
                    await DisposeAsync();
                }

                ConnectionStatus = "กำลังเชื่อมต่อ...";
                IsConnected = false;
                NotifyStateChanged();

                // ใช้ชื่อ Hub ที่ถูกต้อง: JobDistributeHub
                var baseUri = _navigationManager.BaseUri;
                var hubUrl = new Uri(baseUri).GetLeftPart(UriPartial.Authority);
                
                // แก้ไขเป็น jobDistributeHub ให้ตรงกับ Hub ใน API
                var fullHubUrl = $"http://localhost:5211/jobDistributeHub";
                
                Console.WriteLine($"Connecting to SignalR Hub at: {fullHubUrl}");

                // สร้าง Hub Connection
                _hubConnection = new HubConnectionBuilder()
                    .WithUrl(fullHubUrl, options =>
                    {
                        // ตั้งค่า options
                        options.SkipNegotiation = false;
                        // แก้ไข HttpTransportType -> HttpTransportType
                        options.Transports = HttpTransportType.WebSockets; // Transport -> Transports
                    })
                    .WithAutomaticReconnect(new[] {
                        TimeSpan.Zero,
                        TimeSpan.FromSeconds(2),
                        TimeSpan.FromSeconds(5),
                        TimeSpan.FromSeconds(10),
                        TimeSpan.FromSeconds(30)
                    })
                    .AddJsonProtocol(options =>
                    {
                        options.PayloadSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                    })
                    .Build();

                // ตั้งค่า Event Handlers - ปรับให้ตรงกับ Hub ของคุณ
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
                    await TestConnection($"Client connected at {DateTime.Now:HH:mm:ss}");
                    
                    // แสดง notification
                    OnNotificationReceived?.Invoke("เชื่อมต่อกับเซิร์ฟเวอร์เรียบร้อยแล้ว");
                }
                else
                {
                    ConnectionStatus = "เชื่อมต่อล้มเหลว";
                    IsConnected = false;
                    OnNotificationReceived?.Invoke("การเชื่อมต่อล้มเหลว");
                }
                
                NotifyStateChanged();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"JobDistributeHub connection error: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                
                IsConnected = false;
                ConnectionStatus = $"เชื่อมต่อล้มเหลว: {ex.Message}";
                
                // แสดง notification ผ่าน JS
                try
                {
                    await _jsRuntime.InvokeVoidAsync("console.error", $"SignalR Connection Error: {ex.Message}");
                }
                catch { }
                
                NotifyStateChanged();
            }
        }

        private void SetupHubEventHandlers()
        {
            if (_hubConnection == null) return;

            // ตั้งค่า Event Handlers ให้ตรงกับ Hub ของคุณ
            // Hub ของคุณมี 3 methods:
            // 1. SendJobRequestUpdate
            // 2. SendUpdatedJobRequest  
            // 3. SendDeletedJobRequest

            _hubConnection.On<string>("ReceiveJobRequestUpdate", 
                (message) =>
            {
                Console.WriteLine($"Received job request update: {message}");
                OnNotificationReceived?.Invoke(message);
                NotifyStateChanged();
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

            // Optional: เพิ่มสำหรับการแจ้งเตือนทั่วไป
            _hubConnection.On<string, string>("ReceiveNotification", 
                (user, message) =>
            {
                Console.WriteLine($"Notification from {user}: {message}");
                OnNotificationReceived?.Invoke($"{user}: {message}");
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
                OnNotificationReceived?.Invoke("เชื่อมต่อกับเซิร์ฟเวอร์ใหม่เรียบร้อยแล้ว");
                NotifyStateChanged();
                return Task.CompletedTask;
            };

            _hubConnection.Reconnecting += (exception) =>
            {
                Console.WriteLine($"SignalR Reconnecting: {exception?.Message}");
                ConnectionStatus = "กำลังเชื่อมต่อใหม่...";
                IsConnected = false;
                OnNotificationReceived?.Invoke("กำลังเชื่อมต่อกับเซิร์ฟเวอร์ใหม่...");
                NotifyStateChanged();
                return Task.CompletedTask;
            };

            _hubConnection.Closed += (exception) =>
            {
                Console.WriteLine($"SignalR Closed: {exception?.Message}");
                ConnectionStatus = "การเชื่อมต่อถูกปิด";
                IsConnected = false;
                OnNotificationReceived?.Invoke($"การเชื่อมต่อถูกปิด: {exception?.Message}");
                NotifyStateChanged();
                return Task.CompletedTask;
            };
        }

        private void HandleUpdatedJobRequest(JobRequestCarDto updatedJobRequest)
        {
            try
            {
                var existingIndex = JobRequests.FindIndex(x => x.Id == updatedJobRequest.Id);
                if (existingIndex >= 0)
                {
                    JobRequests[existingIndex] = updatedJobRequest;
                }
                else
                {
                    JobRequests.Add(updatedJobRequest);
                }
                
                OnJobRequestsUpdated?.Invoke();
                OnNotificationReceived?.Invoke($"อัพเดทงาน: #{updatedJobRequest.Id}");
                NotifyStateChanged();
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
                    OnNotificationReceived?.Invoke($"ลบงาน: #{id}");
                    NotifyStateChanged();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error handling deleted job request: {ex.Message}");
            }
        }

        // เมธอดสำหรับส่งข้อมูล - ปรับให้ตรงกับ Hub ของคุณ
        public async Task SendUpdatedJobRequest(JobRequestCarDto jobRequest)
        {
            try
            {
                if (_hubConnection?.State == HubConnectionState.Connected)
                {
                    // Hub ของคุณใช้ชื่อ method นี้
                    await _hubConnection.SendAsync("SendUpdatedJobRequest", jobRequest);
                    Console.WriteLine($"Sent updated job request: {jobRequest.Id}");
                }
                else
                {
                    Console.WriteLine("Cannot send: Hub not connected");
                    OnNotificationReceived?.Invoke("ไม่สามารถส่งข้อมูล: การเชื่อมต่อถูกตัด");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending updated job request: {ex.Message}");
                OnNotificationReceived?.Invoke($"ส่งข้อมูลล้มเหลว: {ex.Message}");
            }
        }

        public async Task SendDeletedJobRequest(int id)
        {
            try
            {
                if (_hubConnection?.State == HubConnectionState.Connected)
                {
                    // Hub ของคุณใช้ชื่อ method นี้
                    await _hubConnection.SendAsync("SendDeletedJobRequest", id);
                    Console.WriteLine($"Sent deleted job request: {id}");
                }
                else
                {
                    Console.WriteLine("Cannot send: Hub not connected");
                    OnNotificationReceived?.Invoke("ไม่สามารถส่งข้อมูล: การเชื่อมต่อถูกตัด");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending deleted job request: {ex.Message}");
                OnNotificationReceived?.Invoke($"ส่งข้อมูลล้มเหลว: {ex.Message}");
            }
        }

        public async Task SendJobRequestUpdate(string message)
        {
            try
            {
                if (_hubConnection?.State == HubConnectionState.Connected)
                {
                    // Hub ของคุณใช้ชื่อ method นี้
                    await _hubConnection.SendAsync("SendJobRequestUpdate", message);
                    Console.WriteLine($"Sent job request update: {message}");
                }
                else
                {
                    Console.WriteLine("Cannot send: Hub not connected");
                    OnNotificationReceived?.Invoke("ไม่สามารถส่งข้อมูล: การเชื่อมต่อถูกตัด");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending job request update: {ex.Message}");
                OnNotificationReceived?.Invoke($"ส่งข้อมูลล้มเหลว: {ex.Message}");
            }
        }

        public async Task TestConnection(string message)
        {
            try
            {
                if (_hubConnection?.State == HubConnectionState.Connected)
                {
                    // ส่งข้อความทดสอบ
                    await _hubConnection.SendAsync("SendJobRequestUpdate", $"Test: {message}");
                    Console.WriteLine($"Test connection: {message}");
                }
                else
                {
                    Console.WriteLine("Cannot test: Hub not connected");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error testing connection: {ex.Message}");
            }
        }

        // เมธอดสำหรับเช็คสถานะการเชื่อมต่อ
        public HubConnectionState? GetConnectionState()
        {
            return _hubConnection?.State;
        }

        public async Task ReconnectAsync()
        {
            try
            {
                if (_hubConnection != null)
                {
                    await _hubConnection.StopAsync();
                    await _hubConnection.StartAsync();
                    
                    if (_hubConnection.State == HubConnectionState.Connected)
                    {
                        ConnectionStatus = "เชื่อมต่อแล้ว";
                        IsConnected = true;
                        OnNotificationReceived?.Invoke("เชื่อมต่อใหม่สำเร็จ");
                    }
                }
                else
                {
                    await InitializeAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reconnecting: {ex.Message}");
                OnNotificationReceived?.Invoke($"เชื่อมต่อใหม่ล้มเหลว: {ex.Message}");
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (_isDisposed) return;
            
            _isDisposed = true;
            
            try
            {
                if (_hubConnection != null)
                {
                    // ตรวจสอบว่า Hub Connection ยังเปิดอยู่หรือไม่
                    if (_hubConnection.State != HubConnectionState.Disconnected)
                    {
                        await _hubConnection.StopAsync();
                    }
                    
                    await _hubConnection.DisposeAsync();
                    _hubConnection = null;
                }
                
                Console.WriteLine("JobDistributeService disposed");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error disposing hub connection: {ex.Message}");
            }
        }
    }
}