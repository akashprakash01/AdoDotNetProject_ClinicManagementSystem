using ClinicManagementSystem.Models;
using ClinicManagementSystem.Repositories;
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

    }
}
