using ClinicManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagementSystem.Repositories
{
    public interface IDoctorRepository
    {
        Task<List<Appointment>> GetTodayAppointmentsAsync(int doctorId);
        Task<int> AddPrescriptionAsync(Prescription prescription);
        public Task<List<Medicines>> GetMedicinesAsync(int prescriptionId);
        Task<List<LabTests>> GetLabTestsAsync(int prescriptionId);
        Task AddPrescriptionMedicineAsync(int prescriptionId, int medicineId,
                                          string dosage, string frequency, string duration);
        Task AddPrescriptionLabTestAsync(int prescriptionId, int labTestId);

    }
}
