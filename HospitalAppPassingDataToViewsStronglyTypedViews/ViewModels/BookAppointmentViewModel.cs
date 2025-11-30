namespace HospitalAppPassingDataToViewsStronglyTypedViews.ViewModels
{

    using Microsoft.AspNetCore.Mvc.Rendering;
    using System.ComponentModel.DataAnnotations;

    
        public class BookAppointmentViewModel
        {
            [Required]
            public string PatientName { get; set; }

            [Required]
            [DataType(DataType.Date)]
            public DateTime Date { get; set; }

            [Required]
            public int DoctorId { get; set; }

            // Dropdown items
            public List<SelectListItem> Doctors { get; set; } = new();
        }
    }

