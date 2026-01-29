using ClassLibraryDatabaseConnection;
using ClinicManagementSystem.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagementSystem.Repositories
{
    public class DoctorRepository : IDoctorRepository
    {
        //private read only variable for connection
        private readonly string _connectionString;

        public DoctorRepository(string connectionString)
        {
            //assigning connection data to private variable
            _connectionString = connectionString;
        }

        public async Task<List<Appointment>> GetTodayAppointmentsAsync(int doctorId)
        {
            List<Appointment> appointments = new List<Appointment>();

            using SqlConnection conn = ConnectionManager.OpenConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_GetDoctorAppointmentsToday", conn);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@doctorId", doctorId);

            using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                appointments.Add(new Appointment
                {
                    AppointmentId = reader.GetInt32(reader.GetOrdinal("appointmentId")),
                    AllocatedAt = reader.GetDateTime(reader.GetOrdinal("allocated_at")),
                    Token = reader.GetString(reader.GetOrdinal("token")),
                    AllocatedTimeDate = reader.GetDateTime(reader.GetOrdinal("allocatedTimeDate")),
                    allocatedTimeUpTo = reader.GetDateTime(reader.GetOrdinal("allocatedTimeUpTo")),

                    patients = new Patients
                    {
                        PatientId = reader.GetInt32(reader.GetOrdinal("patientId")),
                        Name = reader.GetString(reader.GetOrdinal("patientName")),
                        Contact = reader.GetString(reader.GetOrdinal("contact"))
                    }
                });
            }

            return appointments;
        }
        public async Task<int> AddPrescriptionAsync(Prescription prescription)
        {
            using SqlConnection conn = ConnectionManager.OpenConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_AddPrescription", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@appointmentId", prescription.AppointmentId);
            cmd.Parameters.AddWithValue("@doctorId", prescription.DoctorId);
            cmd.Parameters.AddWithValue("@symptoms", prescription.Symptoms);
            cmd.Parameters.AddWithValue("@diagnosis", prescription.Diagnosis);
            cmd.Parameters.AddWithValue("@advice", prescription.Advice);
            cmd.Parameters.AddWithValue("@patientNotes", prescription.PatientNotes);
            cmd.Parameters.AddWithValue("@followUpDate",
                prescription.FollowUpDate ?? (object)DBNull.Value);

            SqlParameter outId = new SqlParameter("@outPrescriptionId", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(outId);

            await cmd.ExecuteNonQueryAsync();

            return outId.Value == DBNull.Value ? 0 : Convert.ToInt32(outId.Value);
        }

        public async Task<List<Medicines>> GetMedicinesAsync(int prescriptionId)
        {
            var list = new List<Medicines>();

            using SqlConnection conn = ConnectionManager.OpenConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_Medicines", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@prescriptionId", prescriptionId);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new Medicines
                {
                    MedicineId = reader.GetInt32(reader.GetOrdinal("medicineId")),
                    MedicineName = reader.GetString(reader.GetOrdinal("medicineName")),
                    Description = reader.IsDBNull(reader.GetOrdinal("description"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("description"))
                });
            }

            return list;
        }


        public async Task<List<LabTests>> GetLabTestsAsync(int prescriptionId)
        {
            var list = new List<LabTests>();

            using SqlConnection conn = ConnectionManager.OpenConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_LabTests", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@prescriptionId", prescriptionId);

            using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new LabTests
                {
                    LabTestId = reader.GetInt32(reader.GetOrdinal("labTestId")),
                    LabTestName = reader.GetString(reader.GetOrdinal("labTestName")),
                    Description = reader.IsDBNull(reader.GetOrdinal("description"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("description"))
                });
            }

            return list;
        }


        public async Task AddPrescriptionMedicineAsync(
            int prescriptionId, int medicineId, string dosage, string frequency, string duration)
        {
            using SqlConnection conn = ConnectionManager.OpenConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_AddPrescriptionMedicine", conn)
            { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@prescriptionId", prescriptionId);
            cmd.Parameters.AddWithValue("@medicineId", medicineId);
            cmd.Parameters.AddWithValue("@dosage", dosage);
            cmd.Parameters.AddWithValue("@frequency", frequency);
            cmd.Parameters.AddWithValue("@duration", duration);

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task AddPrescriptionLabTestAsync(int prescriptionId, int labTestId)
        {
            using SqlConnection conn = ConnectionManager.OpenConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_AddPrescriptionLabTest", conn)
            { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@prescriptionId", prescriptionId);
            cmd.Parameters.AddWithValue("@labTestId", labTestId);

            await cmd.ExecuteNonQueryAsync();
        }
    }
}
