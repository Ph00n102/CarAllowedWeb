using System;

namespace CarAllowedWeb.Dtos;

public class JobStatusDto
{
    public int Id { get; set; } // หรืออาจเป็น int
    public string Status { get; set; }
    public string? Description { get; set; }
    
}
