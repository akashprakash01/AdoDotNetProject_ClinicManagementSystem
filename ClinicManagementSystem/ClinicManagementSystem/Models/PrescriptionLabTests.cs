using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagementSystem.Models
{
    public class PrescriptionLabTests
    {
        public int PrescriptionLabTestsId { get; set; }
        public Prescription prescription {  get; set; }
        public LabTests labTests { get; set; }
        public string Instructions { get; set; }
    }
}
