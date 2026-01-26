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
        Task<List<Medicines>> GetMedicinesAsync();
        Task<List<LabTests>> GetLabTestsAsync();
        Task AddPrescriptionMedicineAsync(int prescriptionId, int medicineId,
                                          string dosage, string frequency, string duration);
        Task AddPrescriptionLabTestAsync(int prescriptionId, int labTestId);

    }
}
