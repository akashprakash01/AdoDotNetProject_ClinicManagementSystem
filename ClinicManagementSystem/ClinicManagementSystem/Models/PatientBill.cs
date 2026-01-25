using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagementSystem.Models
{
    public class PatientBill
    {
        public int PatientBillId { get; set; }
        public decimal BillAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        public Appointment Appointment { get; set; }
        public string BillStatus { get; set; }

        public string billstatusMessage { get; set; }

    }
}
