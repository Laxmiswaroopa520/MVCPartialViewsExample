namespace HospitalAppPassingDataToViewsStronglyTypedViews.Data
{
    using HospitalAppPassingDataToViewsStronglyTypedViews.Models;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;

        public class HospitalContext : DbContext
        {
            public HospitalContext(DbContextOptions<HospitalContext> options)
                : base(options) { }

            public DbSet<Doctor> Doctors { get; set; }
            public DbSet<Appointment> Appointments { get; set; }
        }
 }

