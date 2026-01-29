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
    public class DoctorServices : IDoctorServices
    {
        private readonly IDoctorRepository _doctorRepository;

        public DoctorServices(IDoctorRepository doctorRepository)
        {
            _doctorRepository = doctorRepository;
        }

        public async Task<List<Appointment>> GetTodayAppointmentsAsync()
        {
           

            return await _doctorRepository
                .GetTodayAppointmentsAsync(LoggedInContext.DoctorId);
        }
        public async Task<int> AddPrescriptionAsync(Prescription prescription)
        {
           

            prescription.DoctorId = LoggedInContext.DoctorId;

            return await _doctorRepository.AddPrescriptionAsync(prescription);
        }

        public async Task<List<Medicines>> GetMedicinesAsync(int prescriptionId)
        {
            return await _doctorRepository.GetMedicinesAsync(prescriptionId);
        }

        public async Task AddPrescriptionMedicineAsync(
            int prescriptionId,
            int medicineId,
            string dosage,
            string frequency,
            string duration)
        {
            await _doctorRepository.AddPrescriptionMedicineAsync(
                prescriptionId,
                medicineId,
                dosage,
                frequency,
                duration
            );
        }

        public async Task<List<LabTests>> GetLabTestsAsync(int prescriptionId)
        {
            return await _doctorRepository.GetLabTestsAsync(prescriptionId);
        }

        public async Task AddPrescriptionLabTestAsync(int prescriptionId, int labTestId)
        {
            await _doctorRepository.AddPrescriptionLabTestAsync(
                prescriptionId,
                labTestId
            );
        }
      

    }
}
