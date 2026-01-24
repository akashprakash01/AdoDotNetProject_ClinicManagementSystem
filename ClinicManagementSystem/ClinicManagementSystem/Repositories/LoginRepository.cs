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
    public class LoginRepository : ILoginRepository
    {
        private readonly string _connectionString;

        public LoginRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        public async Task<(int returnValue, int employeeId, int docotId, int roleId)> LoginAsync(string username, string password)
        {
            using SqlConnection conn = ConnectionManager.OpenConnection(_connectionString);

            using SqlCommand cmd = new SqlCommand("sp_login", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue ("@password", password);

            SqlParameter outEmployeeId = new SqlParameter("@outEmployeeId", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            SqlParameter outDoctorId = new SqlParameter("@outDoctorId", System.Data.SqlDbType.Int)
            {
                Direction = System.Data.ParameterDirection.Output
            };

            SqlParameter outRoleId = new SqlParameter("@outRoleId", System.Data.SqlDbType.Int)
            {
                Direction = System.Data.ParameterDirection.Output
            };

            cmd.Parameters.Add(outEmployeeId);
            cmd.Parameters.Add(outDoctorId);
            cmd.Parameters.Add(outRoleId);

            SqlParameter retrunParam = new SqlParameter
            {
                Direction = ParameterDirection.ReturnValue
            };
            cmd.Parameters.Add(retrunParam);

            await cmd.ExecuteNonQueryAsync();

            return (
                Convert.ToInt32(retrunParam.Value),
                outEmployeeId.Value == DBNull.Value ? 0 : Convert.ToInt32(outEmployeeId.Value),
                outDoctorId.Value == DBNull.Value ? 0 : Convert.ToInt32(outDoctorId.Value),
                outRoleId.Value == DBNull.Value ? 0 : Convert.ToInt32(outRoleId.Value)
                );

        }
    }
}
