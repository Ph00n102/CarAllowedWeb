using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http;

namespace CarAllowedWeb.Dtos;

public class JobRequestCarDto
{
    public int Id { get; set; }
    public string? DateNow { get; set; }
    public string? TimeNow { get; set; }
    public string? EDateNow { get; set; }
    public string? ETimeNow { get; set; }

    [Required(ErrorMessage = "ผู้ขอใช้รถจำเป็นต้องกรอก")]
    public string? Requester { get; set; }

    [Required(ErrorMessage = "หน่วยงานจำเป็นต้องกรอก")]
    public string? DepartmentId { get; set; }
    [Required(ErrorMessage = "ตำแหน่งจำเป็นต้องกรอก")]
    public string? Position { get; set; }
    [Required(ErrorMessage = "อำเภอจำเป็นต้องกรอก")]
    public string? District { get; set; }
    [Required(ErrorMessage = "จังหวัดจำเป็นต้องกรอก")]
    public string? Province { get; set; }

    [Required(ErrorMessage = "พร้อมด้วยเป็นต้องกรอก")]
    public string? AlongWith { get; set; } //พร้อมด้วย
    [Required(ErrorMessage = "เพื่อเป็นต้องกรอก")]
    public string? For { get; set; } //เพื่อ
    [Required(ErrorMessage = "สถาที่รับเป็นต้องกรอก")]
    public string? Location { get; set; } //สถาที่รับ
    [Required(ErrorMessage = "เวลาไปรับเป็นต้องกรอก")]
    public string? LocationTime { get; set; }  //เวลาไปรับ

    [Required(ErrorMessage = "ต้นทางจำเป็นต้องกรอก")]
    public string? Origin { get; set; }

    [Required(ErrorMessage = "ปลายทางจำเป็นต้องกรอก")]
    public string? Destination { get; set; }

    [Required(ErrorMessage = "วันที่เริ่มงานจำเป็นต้องกรอก")]
    public string? StartDate { get; set; }

    [Required(ErrorMessage = "เวลาเริ่มงานจำเป็นต้องกรอก")]
    public string? StartTime { get; set; }

    [Required(ErrorMessage = "วันที่สิ้นสุดงานจำเป็นต้องกรอก")]
    public string? EndDate { get; set; }

    [Required(ErrorMessage = "เวลาสิ้นสุดงานจำเป็นต้องกรอก")]
    public string? EndTime { get; set; }

    public string? Tel { get; set; }
    public int? NumPer { get; set; }
    public string? Note { get; set; }
    public int? JobStatusId { get; set; }
    public int? GarageId { get; set; }
    public int? ImageEmpId { get; set; }
    public List<IFormFile>? ImageFiles { get; set; }
    // เพิ่ม properties ใหม่
    public ImageEmpDto? ImageEmp { get; set; }
    public GarageDto? Garage { get; set; }
    public string? PerApplicant { get; set; } //ผู้ขออนุญาต 
    public string? PerPosition { get; set; } //ตำแหน่งผู้ขอ

}