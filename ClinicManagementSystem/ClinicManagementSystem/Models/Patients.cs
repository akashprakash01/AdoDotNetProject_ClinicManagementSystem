using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagementSystem.Models
{
    public class Patients
    {
        public int PatientId { get; set; }
        public string Name { get; set; }
        public DateTime Dob {  get; set; }
        public string Gender { get; set; }
        public string Contact { get; set; }
        public string Address {  get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public EmployeeProfile employeeProfile { get; set; }
     
    }
}
