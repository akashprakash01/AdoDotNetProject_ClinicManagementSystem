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

        public Task<int> AddNewPatientAsync(Patients patients)
        {
            throw new NotImplementedException();
        }

        public Task<int> AllotAppointmentAsync(Appointment appointment)
        {
            throw new NotImplementedException();
        }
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

        public Task<int> UpdatePatientAsync(Patients patients)
        {
            throw new NotImplementedException();
        }
    }
}
