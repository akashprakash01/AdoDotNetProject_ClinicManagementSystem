using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagementSystem.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }
        public DateTime AllocatedAt { get; set; }
        public Doctors doctors { get; set; }
        public Patients patients { get; set; }
        public bool PatientsCheckUp { get; set; }
        public string Token { get; set; }
        public DateTime AllocatedTimeDate { get; set; }
        public DateTime allocatedTimeUpTo { get; set; }
    }
}
