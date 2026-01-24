using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagementSystem.Repositories
{
    public interface ILoginRepository
    {
        //this method returns empid,doctorid and roleid
        Task<(int returnValue, int employeeId, int doctortId, int roleId)>
            LoginAsync(string username, string password);
    }
}
