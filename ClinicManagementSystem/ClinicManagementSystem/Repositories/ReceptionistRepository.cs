using ClassLibraryDatabaseConnection;
using ClinicManagementSystem.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace ClinicManagementSystem.Repositories
{
    public class ReceptionistRepository : IReceptionistRepository
    {
        private readonly string _connectionString;

        public ReceptionistRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        #region adding patient method
        public async Task<int> AddNewPatientAsync(Patients patients, int employeeId)
        {
            if (patients == null)
                throw new ArgumentNullException(nameof(patients));

            using SqlConnection conn = ConnectionManager.OpenConnection(_connectionString);

            using SqlCommand cmd = new SqlCommand("sp_AddPatient", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@name", patients.Name);
            cmd.Parameters.AddWithValue("@dob", patients.Dob);
            cmd.Parameters.AddWithValue("@gender", patients.Gender);
            cmd.Parameters.AddWithValue("@contact", patients.Contact);
            cmd.Parameters.AddWithValue("@address", patients.Address);
            cmd.Parameters.AddWithValue("@employeeId", employeeId);

            SqlParameter outPatientId = new SqlParameter("@outPatientId", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(outPatientId);

            await cmd.ExecuteNonQueryAsync();

            return Convert.ToInt32(outPatientId.Value);
        }
        #endregion

        #region  AppointmentBooking method Implementation
        public async Task<AppointmentBooking> AppointmentBookingAsync(int patientId,int doctorId,DateTime startTime,DateTime endTime)
        {
            using SqlConnection conn = ConnectionManager.OpenConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_AddAppointment", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Clear(); 


            // INPUT parameters
            cmd.Parameters.AddWithValue("@doctorId", doctorId);
            cmd.Parameters.AddWithValue("@patientId", patientId);
            cmd.Parameters.AddWithValue("@allocatedTimeDate", startTime);
            cmd.Parameters.AddWithValue("@allocatedTimeUpTo", endTime);

            // OUTPUT parameters
            SqlParameter outToken = new SqlParameter("@outToken", SqlDbType.VarChar, 12)
            {
                Direction = ParameterDirection.Output
            };

            SqlParameter outFrom = new SqlParameter("@outAllocatedTimeDate", SqlDbType.DateTime2)
            {
                Direction = ParameterDirection.Output
            };

            SqlParameter outTo = new SqlParameter("@outAllocatedTimeUpTo", SqlDbType.DateTime2)
            {
                Direction = ParameterDirection.Output
            };

            SqlParameter outStatus = new SqlParameter("@outStatusMessage", SqlDbType.VarChar, 100)
            {
                Direction = ParameterDirection.Output
            };

            SqlParameter outAppointmentId = new SqlParameter("@appointmentId", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            cmd.Parameters.Add(outToken);
            cmd.Parameters.Add(outFrom);
            cmd.Parameters.Add(outTo);
            cmd.Parameters.Add(outStatus);
            cmd.Parameters.Add(outAppointmentId);

            // EXECUTE
            await cmd.ExecuteNonQueryAsync();

            // RETURN object
            return new AppointmentBooking
            {
                StatusMessage = outStatus.Value?.ToString(),
                Token = outToken.Value?.ToString(),
                AppointmentId = outAppointmentId.Value == DBNull.Value? 0: Convert.ToInt32(outAppointmentId.Value),
                AllocatedFrom = outFrom.Value == DBNull.Value? default: (DateTime)outFrom.Value,
                AllocatedUpto = outTo.Value == DBNull.Value? default: (DateTime)outTo.Value
            };
        }
        #endregion 

        #region UpdatePatient Method Implementation
        public async Task<int> UpdatePatientAsync(Patients patient, int employeeId)
        {
            if (patient == null)
                throw new ArgumentNullException(nameof(patient));

            using SqlConnection conn = ConnectionManager.OpenConnection(_connectionString);

            using SqlCommand cmd = new SqlCommand("sp_UpdatePatient", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            // INPUT parameters
            cmd.Parameters.AddWithValue("@patientId", patient.PatientId);
            cmd.Parameters.AddWithValue("@name", patient.Name);
            cmd.Parameters.AddWithValue("@dob", patient.Dob);
            cmd.Parameters.AddWithValue("@gender", patient.Gender);
            cmd.Parameters.AddWithValue("@contact", patient.Contact);
            cmd.Parameters.AddWithValue("@address", patient.Address);
            cmd.Parameters.AddWithValue("@employeeId", employeeId);

            // OUTPUT parameter
            SqlParameter rowsAffectedParam = new SqlParameter("@rowsAffected", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(rowsAffectedParam);

            await cmd.ExecuteNonQueryAsync();

            return rowsAffectedParam.Value == DBNull.Value
                ? 0
                : Convert.ToInt32(rowsAffectedParam.Value);
        }
        #endregion

        #region Get AvailableDoctors For the day Implementation
        public async Task<List<AvailableDoctorDto>> AvailableDoctorsAsync(int dayOffset)
        {
            //declaring list to store the details fetched from the database using AvailableDoctorDto class
            List<AvailableDoctorDto> doctors = new();

            using SqlConnection conn = ConnectionManager.OpenConnection(_connectionString);

            // Creating SqlCommand for stored procedure sp_AvailableDoctors
            using SqlCommand cmd = new SqlCommand("sp_AvailableDoctors", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            //passing variable to stored procedure as parameter
            cmd.Parameters.AddWithValue("@dayOffset",dayOffset);

            //execute procedure
            using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            //using reader to read the returned from the database
            while (reader.Read())
            {
                doctors.Add(new AvailableDoctorDto
                {
                    // storing each data from the database to the concurrent fields in AvailableDoctorDto class by converting it to c# datatypes
                    DoctorId = Convert.ToInt32(reader["doctorId"]),
                    DoctorName = reader["doctorName"].ToString(),
                    SpecializationName = reader["specializationName"].ToString(),
                    StartTime = (TimeSpan)reader["startTime"],
                    EndTime = (TimeSpan)reader["endTime"]
                });
            }
            //returning the patients list
            return doctors;
        }
        #endregion

        #region DoctorAvailabilityCheck method
        public async Task<DoctorAvailabilityCheck> DoctorAvailabilityCheckAsync(int doctorId)
        {
            using SqlConnection conn = ConnectionManager.OpenConnection(_connectionString);

            using SqlCommand cmd = new SqlCommand("sp_DoctorSlotStatusToday", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@doctorId", doctorId);

            using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            DoctorAvailabilityCheck result = null;

            // RESULT SET 1 (summary)
            if (await reader.ReadAsync())
            {
                result = new DoctorAvailabilityCheck
                {
                    TotalSlotsForDay = Convert.ToInt32(reader["totalSlotsPerDay"]),
                    BookedSlots = Convert.ToInt32(reader["bookedSlots"]),
                    RemainingSlots = Convert.ToInt32(reader["remainingSlots"]),
                    StatusMessage = reader["statusMessage"].ToString()
                };
            }
            return result;
        }
        #endregion

        #region GeneratePatientBill  method Implementation
        public async Task<PatientBill> GeneratePatientBillAsync(int appointmentId)
        {
            using SqlConnection conn = ConnectionManager.OpenConnection(_connectionString);

            using SqlCommand cmd = new SqlCommand("sp_GeneratePatientBill", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            // INPUT
            cmd.Parameters.AddWithValue("@appointmentId", appointmentId);

            // OUTPUT parameters
            SqlParameter outPatientBillId = new SqlParameter("@outPatientBillId", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            SqlParameter outBillAmount = new SqlParameter("@outBillAmount", SqlDbType.Decimal)
            {
                Precision = 8,
                Scale = 2,
                Direction = ParameterDirection.Output
            };

            SqlParameter outBillStatus = new SqlParameter("@outBillStatus", SqlDbType.VarChar, 10)
            {
                Direction = ParameterDirection.Output
            };
            SqlParameter outStatusMessage = new SqlParameter("@outStatusMessage", SqlDbType.VarChar, 10)
            {
                Direction = ParameterDirection.Output
            };




            cmd.Parameters.Add(outPatientBillId);
            cmd.Parameters.Add(outBillAmount);
            cmd.Parameters.Add(outBillStatus);
            cmd.Parameters.Add(outStatusMessage);

            // EXECUTE
            await cmd.ExecuteNonQueryAsync();

            return new PatientBill
            {
                PatientBillId =
                    outPatientBillId.Value == DBNull.Value
                        ? 0
                        : Convert.ToInt32(outPatientBillId.Value),

                BillAmount =
                    outBillAmount.Value == DBNull.Value
                        ? 0
                        : Convert.ToDecimal(outBillAmount.Value),

                CreatedAt = DateTime.Now,

                BillStatus = outBillStatus.Value?.ToString(),
                billstatusMessage = outStatusMessage.Value.ToString(),

                // IMPORTANT: Minimal Appointment object (Option 1)
                Appointment = new Appointment
                {
                    AppointmentId = appointmentId
                }
            };
        }
        #endregion

        #region SearchPatients Method Implementation
        public async Task<List<Patients>> SearchPatientsAsync(string name, string contact)
        {
            // Declaring a list to store fetched patient records
            List<Patients> patients = new List<Patients>();

            //connection string
            using SqlConnection conn = ConnectionManager.OpenConnection(_connectionString);

            // Creating SqlCommand for stored procedure sp_SearchPatient
            using SqlCommand cmd = new SqlCommand("sp_SearchPatient", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            //passing variable to stored procedure as parameter
            cmd.Parameters.AddWithValue("@name", string.IsNullOrWhiteSpace(name) ? DBNull.Value : name);

            cmd.Parameters.AddWithValue("@contact", string.IsNullOrWhiteSpace(contact) ? DBNull.Value : contact);


            // Executing the stored procedure
            using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            //using reader to read the returned from the database
            while (reader.Read())
            {
                Patients patient = new Patients
                {
                    // storing each data from the database to the concurrent fields in Patient class by converting it to c# datatypes
                    PatientId = Convert.ToInt32(reader["patientId"]),
                    Name = reader["name"].ToString(),
                    Contact = reader["contact"].ToString(),
                    Gender = reader["gender"].ToString(),
                    Address = reader["address"].ToString(),
                    Dob = Convert.ToDateTime(reader["dob"]),
                    CreatedAt = Convert.ToDateTime(reader["createdAt"]),
                    UpdatedAt = Convert.ToDateTime(reader["updatedAt"])
                };
                //adding the converted data to the patients list 
                patients.Add(patient);

            }
            //returning the patients list
            return patients;
        }
        #endregion

        public async Task<List<(DateTime From, DateTime To)>>GetBookedSlotsAsync(int doctorId, DateTime date)
        {
            List<(DateTime From, DateTime To)> slots = new();

            using SqlConnection conn = ConnectionManager.OpenConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(@"SELECT allocatedTimeDate, allocatedTimeUpTo
          FROM Appointment
          WHERE doctorId = @doctorId
            AND CAST(allocatedTimeDate AS DATE) = @date", conn);

            cmd.Parameters.AddWithValue("@doctorId", doctorId);
            cmd.Parameters.AddWithValue("@date", date.Date);

            using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                slots.Add((reader.GetDateTime(0),reader.GetDateTime(1)));
            }
            return slots;
        }
    }
}
