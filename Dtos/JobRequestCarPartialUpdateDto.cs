using System.ComponentModel.DataAnnotations;

namespace CarAllowedWeb.Dtos
{
    public class JobRequestCarPartialUpdateDto
    {
        public DateOnly? EDateNow { get; set; }
        public TimeOnly? ETimeNow { get; set; }
        public int? JobStatusId { get; set; }
    }
}