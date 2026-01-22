using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagementSystem.Models
{
    public class PrescriptionMedicines
    {
        public int PrescriptionMedicineId { get; set; }
        public Prescription prescription { get; set; }
        public Medicines medicines { get; set; }
        public string Dosage {  get; set; }
        public string Frequency { get; set; }
        public string Duration { get; set; }
        public string Instructions { get; set; }

    }
}
