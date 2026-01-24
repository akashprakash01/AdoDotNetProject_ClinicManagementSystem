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
        Task <int> AddNewPatientAsync(Patients patients);
        Task<List<AvailableDoctorDto>> AvailableDoctorsAsync(int dayOffset);
        Task<DoctorAvailabilityCheck> DoctorAvailabilityCheckAsync(int doctorId);
        Task<int> UpdatePatientAsync(Patients patients);
        Task<int> AllotAppointmentAsync(Appointment appointment);
    }
}
