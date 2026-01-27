using ClinicManagementSystem.Models;
using ClinicManagementSystem.Repositories;
using ClinicManagementSystem.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagementSystem.Services
{
    public class ReceptionistServices : IReceptionistServices
    {
        //Dependency: Repository for data access
        private readonly IReceptionistRepository _receptionistRepository;
        //Constructor with dependency injection

        public ReceptionistServices(IReceptionistRepository receptionistRepository)
        {
            _receptionistRepository = receptionistRepository;
            
        }

        public async Task<List<Patients>> SearchPatientsServiceAsync(string name, string contact)
        {
            // Business rule: at least one search criteria must be provided
            if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(contact))
            {
                return new List<Patients>();
            }

            return await _receptionistRepository.SearchPatientsAsync(name, contact);
        }

        public async Task<List<AvailableDoctorDto>> AvailableDoctorsServiceAsync(int dayOffset)
        {
            return await _receptionistRepository.AvailableDoctorsAsync(dayOffset);
        }

        public async Task<DoctorAvailabilityCheck> DoctorAvailabilityCheckServiceAsync(int doctorId)
        {
            return await _receptionistRepository.DoctorAvailabilityCheckAsync(doctorId);
        }

        public async Task<AppointmentBooking> AppointmentBookingServiceAsync(int patientId, int doctorId, DateTime startDate, DateTime endDate)
        {
            return await _receptionistRepository.AppointmentBookingAsync(patientId, doctorId, startDate, endDate);
        }

        public async Task<PatientBill> GeneratePatientBillServiceAsync(int appointmentId)
        {
            return await _receptionistRepository.GeneratePatientBillAsync(appointmentId);
        }

        public async Task<int> AddNewPatientServiceAsync(Patients patient)
        {
            // Example: receptionist employeeId from login context
            int receptionistEmployeeId = LoggedInContext.EmployeeId;

            return await _receptionistRepository.AddNewPatientAsync(patient, receptionistEmployeeId);
        }

        public async Task<int> UpdatePatientServiceAsync(Patients patient)
        {
            // Logged-in receptionist employeeId
            int receptionistEmployeeId = LoggedInContext.EmployeeId;

            return await _receptionistRepository.UpdatePatientAsync(patient, receptionistEmployeeId);
        }
        public async Task<List<(DateTime From, DateTime To)>>
  GetBookedSlotsAsync(int doctorId, DateTime date)
        {

            if (doctorId <= 0)
                throw new InvalidOperationException("Invalid DoctorId.");

            return await _receptionistRepository.GetBookedSlotsAsync(doctorId, date);
        }

    }
}
