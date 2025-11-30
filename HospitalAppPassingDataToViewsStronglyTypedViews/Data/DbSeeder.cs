namespace HospitalAppPassingDataToViewsStronglyTypedViews.Data
{

   
    using HospitalAppPassingDataToViewsStronglyTypedViews.Models;
    using System.ComponentModel;

   
        public static class DbSeeder
        {
            public static void Seed(HospitalContext context)
            {
                if (!context.Doctors.Any())
                {
                    context.Doctors.AddRange(
                        new Doctor { Id = 1, Name = "Dr. Asha Rao", Specialization = "Cardiology" },
                        new Doctor { Id = 2, Name = "Dr. Ramesh Gupta", Specialization = "Orthopedics" },
                        new Doctor { Id = 3, Name = "Dr. Neha Sharma", Specialization = "Pediatrics" }
                    );
                    context.SaveChanges();
                }

                if (!context.Appointments.Any())
                {
                    context.Appointments.AddRange(
                        new Appointment { Id = 1, PatientName = "Suman", DoctorId = 1, Date = DateTime.Today.AddDays(-5) },         //Suman visited Dr. Asha 5 days ago

                                                                                                                                     //Ravi visited Dr.Ramesh 2 days ago
                        new Appointment { Id = 2, PatientName = "Ravi", DoctorId = 2, Date = DateTime.Today.AddDays(-2) }
                    );
                    context.SaveChanges();
                }
            }
        }
    }


