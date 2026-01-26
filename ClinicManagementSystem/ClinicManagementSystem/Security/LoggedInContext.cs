using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagementSystem.Security
{
    public static class LoggedInContext
    {
        public static int EmployeeId { get; private set; }
        public static int RoleId { get; private set; }
        public static int DoctorId { get; private set; }

        public static bool IsLoggedIn => EmployeeId > 0;

        public static void SetSession(int employeeId, int roleId, int doctorId = 0)
        {
            EmployeeId = employeeId;
            RoleId = roleId;
            DoctorId = doctorId;
        }

        public static void Clear()
        {
            EmployeeId = 0;
            RoleId = 0;
            DoctorId = 0;
        }
    }
}
