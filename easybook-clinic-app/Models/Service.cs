using System.ComponentModel.DataAnnotations;

namespace easybook_clinic_app.Models
{
    public class Service
    {
        public int ServiceId { get; set; }

        [Required]
        public string? Name { get; set; }

        public string? Description { get; set; }

        public int Duration { get; set; } // minutes

        public decimal Price { get; set; }

        public List<Appointment>? Appointments { get; set; }
    }
}
