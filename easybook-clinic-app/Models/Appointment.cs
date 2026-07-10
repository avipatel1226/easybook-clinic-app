using System.ComponentModel.DataAnnotations;

namespace easybook_clinic_app.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }

        [Required]
        public string? PatientName { get; set; }

        [Required]
        public string? Email { get; set; }

        public DateTime Date { get; set; }

        public string? Time { get; set; }

        public int ServiceId { get; set; }

        public Service? Service { get; set; }
    }
}
