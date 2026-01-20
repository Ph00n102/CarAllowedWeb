using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;

namespace CarAllowedWeb.Dtos;

public class JobRequestCarUpdateDto
{
   [JsonPropertyName("Requester")]
    public string Requester { get; set; } = string.Empty;
    
    [JsonPropertyName("DepartmentId")]
    public string DepartmentId { get; set; } = string.Empty;
    
    [JsonPropertyName("Origin")]
    public string Origin { get; set; } = string.Empty;
    
    [JsonPropertyName("Destination")]
    public string Destination { get; set; } = string.Empty;
    
    [JsonPropertyName("Tel")]
    public string Tel { get; set; } = string.Empty;
    
    [JsonPropertyName("StartDate")]
    public string StartDate { get; set; } = string.Empty;
    
    [JsonPropertyName("StartTime")]
    public string StartTime { get; set; } = string.Empty;
    
    [JsonPropertyName("EndDate")]
    public string EndDate { get; set; } = string.Empty;
    
    [JsonPropertyName("EndTime")]
    public string EndTime { get; set; } = string.Empty;
    
    [JsonPropertyName("NumPer")]
    public int NumPer { get; set; }
    
    [JsonPropertyName("Note")]
    public string Note { get; set; } = string.Empty;
    
    [JsonIgnore]
    public List<IBrowserFile>? ImageFiles { get; set; }
}