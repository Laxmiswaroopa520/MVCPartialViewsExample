namespace HospitalAppPassingDataToViewsStronglyTypedViews.ViewModels
{
    
    using HospitalAppPassingDataToViewsStronglyTypedViews.Models;

        public class AppointmentListViewModel
        {
            public IEnumerable<Appointment> Appointments { get; set; }
            public string PageTitle { get; set; }
        }
    }


