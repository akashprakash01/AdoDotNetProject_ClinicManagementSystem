using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagementSystem.Models
{
    public class EmployeeProfile
    {
        public int EmployeeId {  get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string Dob { get; set; }
        public string PhoneNumber { get; set; }
        public string EmailId { get; set; }
        public string Experience { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public Role role { get; set; }

        


    }
}
