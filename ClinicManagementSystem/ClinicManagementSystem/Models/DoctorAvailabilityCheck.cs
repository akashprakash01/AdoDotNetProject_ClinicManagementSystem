using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagementSystem.Models
{
    public class DoctorAvailabilityCheck
    {
        public int TotalSlotsForDay { get; set; }
        public int BookedSlots { get; set; }
        public int RemainingSlots { get; set; }
        public string StatusMessage { get; set; }
    }

}
