using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagementSystem.Models
{
    public class Prescription
    {
        public int PrescriptionId { get; set; }
        public string symptoms { get; set; }
        public string Diagnosis { get; set; }
        public string Advice { get; set; }
        public string PatientNotes { get; set; }
        public DateTime FollowUpDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public Appointment appointment { get; set; }
        public Doctors doctors { get; set; }

    }
}
