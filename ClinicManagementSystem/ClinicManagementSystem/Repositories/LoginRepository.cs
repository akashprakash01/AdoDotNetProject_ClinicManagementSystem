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

        public async Task<(int returnValue, int employeeId, int doctorId, int roleId)>LoginAsync(string username, string password)
        {
            using SqlConnection conn = ConnectionManager.OpenConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_login", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@password", password);

            SqlParameter outEmployeeId = new SqlParameter("@outEmployeeId", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            SqlParameter outDoctorId = new SqlParameter("@outDoctorId", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            SqlParameter outRoleId = new SqlParameter("@outRoleId", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            cmd.Parameters.Add(outEmployeeId);
            cmd.Parameters.Add(outDoctorId);
            cmd.Parameters.Add(outRoleId);

            SqlParameter returnParam = new SqlParameter
            {
                Direction = ParameterDirection.ReturnValue
            };
            cmd.Parameters.Add(returnParam);

            await cmd.ExecuteNonQueryAsync();

            return (
                returnValue: Convert.ToInt32(returnParam.Value),
                employeeId: outEmployeeId.Value == DBNull.Value ? 0 : Convert.ToInt32(outEmployeeId.Value),
                doctorId: outDoctorId.Value == DBNull.Value ? 0 : Convert.ToInt32(outDoctorId.Value),
                roleId: outRoleId.Value == DBNull.Value ? 0 : Convert.ToInt32(outRoleId.Value)
            );
        }

    }
}
