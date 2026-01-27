using ClinicManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagementSystem.Services
{
    public interface IReceptionistServices
    {
        Task<List<Patients>> SearchPatientsServiceAsync(string name, string contact);
        Task<List<AvailableDoctorDto>> AvailableDoctorsServiceAsync(int dayOffset);
        Task<List<(DateTime From, DateTime To)>> GetBookedSlotsAsync(int doctorId, DateTime date);

        Task<DoctorAvailabilityCheck> DoctorAvailabilityCheckServiceAsync(int doctorId);
        Task<PatientBill> GeneratePatientBillServiceAsync(int appointmentId);
        Task<AppointmentBooking> AppointmentBookingServiceAsync(int patientId,int doctorId, DateTime startDate, DateTime endDate);
        Task<int> AddNewPatientServiceAsync(Patients patient);
        Task<int> UpdatePatientServiceAsync(Patients patient);
    }
}
