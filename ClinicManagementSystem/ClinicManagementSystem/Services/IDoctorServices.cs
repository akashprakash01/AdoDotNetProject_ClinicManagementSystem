using ClinicManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagementSystem.Services
{
    public interface IDoctorServices
    {
        Task<List<Appointment>> GetTodayAppointmentsAsync();
        Task<int> AddPrescriptionAsync(Prescription prescription);
        Task<List<Medicines>> GetMedicinesAsync();
        Task AddPrescriptionMedicineAsync(
            int prescriptionId,
            int medicineId,
            string dosage,
            string frequency,
            string duration
        );

        // lab tests
        Task<List<LabTests>> GetLabTestsAsync();
        Task AddPrescriptionLabTestAsync(
            int prescriptionId,
            int labTestId
        );

    }
}
