using ClinicManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagementSystem.Repositories
{
    public interface IReceptionistRepository
    {


        Task<List<Patients>> SearchPatientsAsync(string name,string contact);
        Task<List<(DateTime From, DateTime To)>> GetBookedSlotsAsync(int doctorId, DateTime date);

        Task<int> AddNewPatientAsync(Patients patients, int employeeId);
        Task<List<AvailableDoctorDto>> AvailableDoctorsAsync(int dayOffset);
        Task<DoctorAvailabilityCheck> DoctorAvailabilityCheckAsync(int doctorId);
        Task<AppointmentBooking> AppointmentBookingAsync(int patientId, int doctorId, DateTime startDate, DateTime endDate);
        Task<PatientBill> GeneratePatientBillAsync(int appointmentId);
        Task<int> UpdatePatientAsync(Patients patients,int employeeId);
    }
}
