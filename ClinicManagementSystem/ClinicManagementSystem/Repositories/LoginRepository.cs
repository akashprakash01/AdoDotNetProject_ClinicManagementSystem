using ClassLibraryDatabaseConnection;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagementSystem.Repositories
{
    //implementing interface in this class
    public class LoginRepository : ILoginRepository
    {
        //keeping the connectionstring variable as readonly 
        private readonly string _connectionString;

        //parameterized constructor
        public LoginRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        // interface async method implementation with 4 return  values and 2 input parameters
        public async Task<(int returnValue, int employeeId, int doctortId, int roleId)> LoginAsync(string username, string password)
        {
            //using sqlconnection opening connection
            using SqlConnection conn = ConnectionManager.OpenConnection(_connectionString);

            //using the predefined Procedure for Login (sp_login) with connection sting
            using SqlCommand cmd = new SqlCommand("sp_login", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            //Adding username and password as the parameters to the procedure
            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue ("@password", password);

            // after successful login returning the outEmployeeId from sqlserver to c#
            SqlParameter outEmployeeId = new SqlParameter("@outEmployeeId", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            // after successful login returning the outDoctorId from sqlserver to c#
            SqlParameter outDoctorId = new SqlParameter("@outDoctorId", System.Data.SqlDbType.Int)
            {
                Direction = System.Data.ParameterDirection.Output
            };

            // after successful login returning the outRoleId from sqlserver to c#
            SqlParameter outRoleId = new SqlParameter("@outRoleId", System.Data.SqlDbType.Int)
            {
                Direction = System.Data.ParameterDirection.Output
            };

            // Add output parameters to capture values returned from the stored procedure
            cmd.Parameters.Add(outEmployeeId);
            cmd.Parameters.Add(outDoctorId);
            cmd.Parameters.Add(outRoleId);

            //setting sqlparam for returning the value
            SqlParameter retrunParam = new SqlParameter
            {
                Direction = ParameterDirection.ReturnValue
            };

            // Add return parameter to capture the procedure execution status
            cmd.Parameters.Add(retrunParam);

            // Execute the stored procedure asynchronously
            await cmd.ExecuteNonQueryAsync();

            //converting the sqlint to c# int32 and returning the result
            return (
                Convert.ToInt32(retrunParam.Value),
                outEmployeeId.Value == DBNull.Value ? 0 : Convert.ToInt32(outEmployeeId.Value),
                outDoctorId.Value == DBNull.Value ? 0 : Convert.ToInt32(outDoctorId.Value),
                outRoleId.Value == DBNull.Value ? 0 : Convert.ToInt32(outRoleId.Value)
                );

        }
    }
}
