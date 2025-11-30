namespace HospitalAppPassingDataToViewsStronglyTypedViews.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
        public class Appointment
        {
            public int Id { get; set; }

            [Required]
            public string? PatientName { get; set; }

            [Required]
            [DataType(DataType.Date)]
            public DateTime Date { get; set; }

            // FK
            [ForeignKey(nameof(Doctor))]
            public int DoctorId { get; set; }
            public Doctor? Doctor { get; set; }
        }
    }


