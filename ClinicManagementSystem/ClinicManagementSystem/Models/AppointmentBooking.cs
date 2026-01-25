using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagementSystem.Models
{
    public class AppointmentBooking
    {
        public int AppointmentId { get; set; }
        public string StatusMessage { get; set; }
        public string Token { get; set; }
        public DateTime AllocatedFrom {  get; set; }
        public DateTime AllocatedUpto { get; set; }
    }
}
