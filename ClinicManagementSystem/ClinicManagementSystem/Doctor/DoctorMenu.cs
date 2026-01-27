using ClassLibraryValidationHelper;
using ClinicManagementSystem.Models;
using ClinicManagementSystem.Security;
using ClinicManagementSystem.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagementSystem.DoctorMenu
{
    public class DoctorDashboard
{
    private readonly IDoctorServices _doctorServices;
    private readonly string _doctorName;

    public DoctorDashboard(IDoctorServices doctorServices)
    {
        _doctorServices = doctorServices;
    }

        private async Task<int> AddPrescriptionFlowAsync(Appointment selectedAppointment)
        {
            Console.WriteLine("\n--- Add Prescription ---");

            string symptoms;
            while (true)
            {
                Console.Write("Symptoms: ");
                symptoms = Console.ReadLine();

                if (!ValidationChecker.CommonValidator(symptoms))
                {
                    Console.WriteLine("Invalid symptoms. Please avoid special characters at start/end.");
                    continue;
                }
                break;
            }

            string diagnosis;
            while (true)
            {
                Console.Write("Diagnosis: ");
                diagnosis = Console.ReadLine();

                if (!ValidationChecker.CommonValidator(diagnosis))
                {
                    Console.WriteLine("Invalid diagnosis. Please avoid special characters at start/end.");
                    continue;
                }
                break;
            }

            string advice;
            while (true)
            {
                Console.Write("Advice: ");
                advice = Console.ReadLine();

                if (!ValidationChecker.CommonValidator(advice))
                {
                    Console.WriteLine("Invalid advice. Please avoid special characters at start/end.");
                    continue;
                }
                break;
            }

            string notes;
            while (true)
            {
                Console.Write("Patient Notes: ");
                notes = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(notes) &&
                    !ValidationChecker.CommonValidator(notes))
                {
                    Console.WriteLine("Invalid notes. Please avoid special characters at start/end.");
                    continue;
                }
                break;
            }

            DateTime? followUpDate = null;
            while (true)
            {
                Console.Write("Follow-up date (yyyy-mm-dd) or press Enter to skip: ");
                string followUpInput = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(followUpInput))
                    break;

                if (!ValidationChecker.IsValidDate(followUpInput) ||
                    !DateTime.TryParse(followUpInput, out DateTime parsedDate))
                {
                    Console.WriteLine("Invalid date format. Use yyyy-mm-dd.");
                    continue;
                }

                if (parsedDate <= DateTime.Today)
                {
                    Console.WriteLine("Follow-up date must be a future date.");
                    continue;
                }

                followUpDate = parsedDate;
                break;
            }

            Prescription prescription = new Prescription
            {
                AppointmentId = selectedAppointment.AppointmentId,
                DoctorId = LoggedInContext.DoctorId,
                Symptoms = symptoms,
                Diagnosis = diagnosis,
                Advice = advice,
                PatientNotes = notes,
                FollowUpDate = followUpDate
            };

            int prescriptionId = await _doctorServices.AddPrescriptionAsync(prescription);

            if (prescriptionId > 0)
            {
                Console.WriteLine($"Prescription added successfully. ID: {prescriptionId}");
                return prescriptionId;
            }
            else
            {
                Console.WriteLine("Failed to add prescription.");
                return 0;
            }

        }

        private async Task AddMedicinesFlowAsync(int prescriptionId)
        {
            var medicines = await _doctorServices.GetMedicinesAsync();

            Console.WriteLine("\n--- Medicines List ---");
            foreach (var m in medicines)
                Console.WriteLine($"{m.MedicineId}. {m.MedicineName}");

            while (true)
            {
                Console.Write("\nEnter Medicine No or 0 to stop: ");
                if (!int.TryParse(Console.ReadLine(), out int medId) || medId < 0)
                {
                    Console.WriteLine("Invalid input.");
                    continue;
                }
                if (medId == 0) break;

                Console.Write("Dosage: ");
                string dosage = Console.ReadLine();

                Console.Write("Frequency: ");
                string frequency = Console.ReadLine();

                Console.Write("Duration: ");
                string duration = Console.ReadLine();

                if (!ValidationChecker.CommonValidator(dosage) ||
                    !ValidationChecker.IsValidFrequency(frequency) ||
                    !ValidationChecker.CommonValidator(duration))
                {
                    Console.WriteLine("Invalid medicine details.");
                    continue;
                }

                await _doctorServices.AddPrescriptionMedicineAsync(
                    prescriptionId, medId, dosage, frequency, duration);

                Console.WriteLine("Medicine added.");
                Console.Clear();
            }
        }

        private async Task AddLabTestsFlowAsync(int prescriptionId)
        {
            var tests = await _doctorServices.GetLabTestsAsync();

            Console.WriteLine("\n--- Lab Tests List ---");
            foreach (var t in tests)
                Console.WriteLine($"{t.LabTestId}. {t.LabTestName}");

            while (true)
            {
                Console.Write("\nEnter Lab Test No or 0 to stop): ");
                if (!int.TryParse(Console.ReadLine(), out int testId) || testId < 0)
                {
                    Console.WriteLine("Invalid input.");
                    continue;
                }
                if (testId == 0) break;

                await _doctorServices.AddPrescriptionLabTestAsync(prescriptionId, testId);
                Console.WriteLine("Lab test added.");
                Console.Clear();
            }
        }

        #region Main menu for Doctor
        public async Task ShowMenu()
        {
            //Console.WriteLine("");
            //Console.WriteLine(" Login successful....");
            Console.WriteLine("");

            //while loop for Doctor Menu and CRUD Operations
            while (true)
            {
                Console.WriteLine("------- Doctor Menu --------");
                Console.WriteLine("1. Appointment List");
                Console.WriteLine("2. Logout");


                Console.Write("Enter your choice: ");
                if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > 2)
                {
                    Console.WriteLine("Invalid choice...Please try again");
                    continue;
                }
                Console.Clear();

                try
                {
                    switch (choice)
                    {
                        case 1:
                            var appointments = await _doctorServices.GetTodayAppointmentsAsync();

                            if (appointments.Count == 0)
                            {
                                Console.WriteLine("No appointments for today.");
                                break;
                            }

                            Console.WriteLine("\n---- Today's Appointments ----");
                            Console.WriteLine("{0,-8} {1,-20} {2,-12} {3,-12}",
                                "Token", "Patient", "From", "To");

                            for (int i = 0; i < appointments.Count; i++)
                            {
                                var a = appointments[i];
                                Console.WriteLine("{0,-8} {1,-20} {2,-12} {3,-12}",
                                    a.Token,
                                    a.patients.Name,
                                    a.AllocatedTimeDate.ToString("HH:mm"),
                                    a.allocatedTimeUpTo.ToString("HH:mm"));
                            }

                            Appointment selectedAppointment = null;

                            while (true)
                            {
                                Console.Write("\nSelect appointment number: ");

                                if (!int.TryParse(Console.ReadLine(), out int appointmentchoice))
                                {
                                    Console.WriteLine("Invalid input. Enter a number.");
                                    continue;
                                }

                                if (appointmentchoice < 1 || appointmentchoice > appointments.Count)
                                {
                                    Console.WriteLine("Invalid selection. Choose from the list.");
                                    continue;
                                }

                                selectedAppointment = appointments[appointmentchoice - 1];
                                break;
                            }

                            Console.WriteLine($"\nSelected Appointment:");
                            Console.WriteLine($"Patient : {selectedAppointment.patients.Name}");
                            Console.WriteLine($"Contact : {selectedAppointment.patients.Contact}");
                            Console.WriteLine($"Time    : {selectedAppointment.AllocatedTimeDate:HH:mm} - {selectedAppointment.allocatedTimeUpTo:HH:mm}");
                            Console.WriteLine($"PatientId : {selectedAppointment.patients.PatientId}");

                            int prescriptionId = await AddPrescriptionFlowAsync(selectedAppointment);

                            if (prescriptionId > 0)
                            {
                                await AddMedicinesFlowAsync(prescriptionId);
                                await AddLabTestsFlowAsync(prescriptionId);
                            }
                            else
                            {
                                Console.WriteLine("Prescription not created. Skipping medicines & lab tests.");
                            }
                            break;
                        case 2:
                            Console.WriteLine("Logging out..");
                            Thread.Sleep(1000);
                            Console.Clear();
                            return;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurred: {ex.Message}");
                }
            }
        }
        #endregion
    }
}
