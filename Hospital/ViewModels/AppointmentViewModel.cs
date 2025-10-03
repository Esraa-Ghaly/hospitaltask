namespace Hospital.ViewModels
{
    public class AppointmentViewModel
    {
        public int DoctorId { get; set; }
        public string DoctorName { get; set; }
        public List<DateTime> AvailableDates { get; set; }
        public List<string> AvailableTimes { get; set; }
    }
}
