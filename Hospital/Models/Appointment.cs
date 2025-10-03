namespace Hospital.Models
{
    
        public class Appointment
        {
            public int Id { get; set; }
            public int DoctorId { get; set; }
            public Doctor Doctor { get; set; }

            public string PatientName { get; set; }
            public string Email { get; set; }
            public string PhoneNumber { get; set; }

            public DateTime AppointmentDate { get; set; }
            public string AppointmentTime { get; set; }
        }
    }

