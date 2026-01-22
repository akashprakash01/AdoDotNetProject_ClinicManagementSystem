using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagementSystem.Models
{
    public class Doctors
    {
        public int DoctorsId { get; set; }
        public decimal fees {  get; set; }
        public EmployeeProfile employeeProfile { get; set; }
        public Specialization specialization { get; set; }
    }
}
