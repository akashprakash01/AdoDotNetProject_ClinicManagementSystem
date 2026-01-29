using ClassLibraryValidationHelper;
using ClinicManagementSystem.Helper;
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
                    ConsoleMessageHelper.WriteError("Invalid symptoms. Please avoid special characters at start/end.");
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
                    ConsoleMessageHelper.WriteError("Invalid diagnosis. Please avoid special characters at start/end.");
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
                    ConsoleMessageHelper.WriteError("Invalid advice. Please avoid special characters at start/end.");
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
                    ConsoleMessageHelper.WriteError("Invalid notes. Please avoid special characters at start/end.");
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
                    ConsoleMessageHelper.WriteError("Invalid date format. Use yyyy-mm-dd.");
                    continue;
                }

                if (parsedDate <= DateTime.Today)
                {
                    ConsoleMessageHelper.WriteError("Follow-up date must be a future date.");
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
                ConsoleMessageHelper.WriteSuccess($"Prescription added successfully.");
                return prescriptionId;
            }
            else
            {
                ConsoleMessageHelper.WriteWarning("Failed to add prescription.");
                return 0;
            }
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
            Console.Clear();

        }

        public enum MedicineFrequency
        {
            OnceDaily = 1,        // 1-0-0
            TwiceDaily,           // 1-0-1
            ThriceDaily,          // 1-1-1
            FourTimesDaily        // 1-1-1-1
        }

        private string GetFrequencyValue(MedicineFrequency frequency)
        {
            return frequency switch
            {
                MedicineFrequency.OnceDaily => "1-0-0",
                MedicineFrequency.TwiceDaily => "1-0-1",
                MedicineFrequency.ThriceDaily => "1-1-1",
                MedicineFrequency.FourTimesDaily => "1-1-1-1",
                _ => throw new ArgumentOutOfRangeException()
            };
        }


        private async Task AddMedicinesFlowAsync(int prescriptionId)
        {
            while (true)
            {
                var medicines = await _doctorServices.GetMedicinesAsync(prescriptionId);

                if (medicines.Count == 0)
                {
                    ConsoleMessageHelper.WriteWarning("\nNo more medicines available to add.");
                    return;
                }

                Console.WriteLine("\n--- Medicines List ---");
                ConsoleMessageHelper.WriteTableHeader(string.Format("{0,-5} {1,-25}", "No", "Medicine Name"));

                for (int i = 0; i < medicines.Count; i++)
                {
                    ConsoleMessageHelper.WriteTableRow(string.Format("{0,-5} {1,-25}", i + 1, medicines[i].MedicineName));
                }

                Console.Write("\nSelect Medicine No (0 to stop): ");
                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    ConsoleMessageHelper.WriteError("Invalid input. Enter a number.");
                    continue;
                }

                if (choice == 0)
                    break;

                if (choice < 1 || choice > medicines.Count)
                {
                    ConsoleMessageHelper.WriteError("Invalid selection.");
                    continue;
                }

                var selectedMedicine = medicines[choice - 1];

                // -------- VALIDATED INPUTS --------

                string dosage;
                while (true)
                {
                    Console.Write("Dosage: ");
                    dosage = Console.ReadLine();

                    if (!ValidationChecker.CommonValidator(dosage))
                    {
                        ConsoleMessageHelper.WriteError("Invalid dosage.");
                        continue;
                    }
                    break;
                }

                string frequency;

                while (true)
                {
                    Console.WriteLine("\nSelect Frequency:");
                    Console.WriteLine("1. 1-0-0");
                    Console.WriteLine("2. 1-0-1");
                    Console.WriteLine("3. 1-1-1");
                    Console.WriteLine("4. 1-1-1-1");

                    Console.Write("Enter frequencychoice (1–4): ");

                    if (!int.TryParse(Console.ReadLine(), out int frequencychoice) ||
                        !Enum.IsDefined(typeof(MedicineFrequency), frequencychoice))
                    {
                        ConsoleMessageHelper.WriteError("Invalid selection. Please choose a valid option.");
                        continue;
                    }

                    var selectedFrequency = (MedicineFrequency)choice;
                    frequency = GetFrequencyValue(selectedFrequency);
                    break;
                }


                string duration;
                while (true)
                {
                    Console.Write("Duration (e.g., 5 days): ");
                    duration = Console.ReadLine();

                    if (!ValidationChecker.CommonValidator(duration))
                    {
                        ConsoleMessageHelper.WriteError("Invalid duration.");
                        continue;
                    }
                    break;
                }

                await _doctorServices.AddPrescriptionMedicineAsync(
                    prescriptionId,
                    selectedMedicine.MedicineId,
                    dosage,
                    frequency,
                    duration
                );

                ConsoleMessageHelper.WriteWarning("Medicine added successfully.");
                Console.WriteLine("Press any key to continue");
                Console.ReadKey();
                Console.Clear();
            }
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
            Console.Clear();
        }

        private async Task AddLabTestsFlowAsync(int prescriptionId)
        {
            while (true)
            {
                var tests = await _doctorServices.GetLabTestsAsync(prescriptionId);

                if (tests.Count == 0)
                {
                    Console.WriteLine("\nNo more lab tests available to add.");
                    return;
                }

                Console.WriteLine("\n--- Available Lab Tests ---");
                for (int i = 0; i < tests.Count; i++)
                {
                    ConsoleMessageHelper.WriteTableRow(string.Format($"{i + 1}. {tests[i].LabTestName}"));
                }

                Console.Write("\nSelect Lab Test No (0 to stop): ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    ConsoleMessageHelper.WriteError("Invalid input. Enter a number.");
                    continue;
                }

                if (choice == 0)
                    break;

                if (choice < 1 || choice > tests.Count)
                {
                    ConsoleMessageHelper.WriteError("Invalid selection. Choose from the list.");
                    continue;
                }

                var selectedTest = tests[choice - 1];

                await _doctorServices.AddPrescriptionLabTestAsync(prescriptionId,selectedTest.LabTestId);

                ConsoleMessageHelper.WriteWarning($"Lab test '{selectedTest.LabTestName}' added successfully.");

                Console.WriteLine("Press any key to continue");
                Console.ReadKey();
                Console.Clear();
            }
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
            Console.Clear();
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
                    ConsoleMessageHelper.WriteWarning("Invalid choice...Please try again");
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
                                ConsoleMessageHelper.WriteWarning("No appointments for today.");
                                break;
                            }

                            Console.WriteLine("\n---- Today's Appointments ----");
                            ConsoleMessageHelper.WriteTableHeader(string.Format("{0,-8} {1,-20} {2,-12} {3,-12}",
                                "Token", "Patient", "From", "To"));

                            for (int i = 0; i < appointments.Count; i++)
                            {
                                var a = appointments[i];
                                ConsoleMessageHelper.WriteTableRow(string.Format("{0,-8} {1,-20} {2,-12} {3,-12}",
                                    a.Token,
                                    a.patients.Name,
                                    a.AllocatedTimeDate.ToString("HH:mm"),
                                    a.allocatedTimeUpTo.ToString("HH:mm")));
                            }

                            Appointment selectedAppointment = null;

                            while (true)
                            {
                                Console.Write("\nSelect appointment: ");

                                if (!int.TryParse(Console.ReadLine(), out int appointmentchoice))
                                {
                                    ConsoleMessageHelper.WriteWarning("Invalid input. Enter a number.");
                                    continue;
                                }

                                if (appointmentchoice < 1 || appointmentchoice > appointments.Count)
                                {
                                    ConsoleMessageHelper.WriteWarning("Invalid selection. Choose from the list.");
                                    continue;
                                }

                                selectedAppointment = appointments[appointmentchoice - 1];
                                break;
                            }

                            Console.WriteLine($"\nSelected Appointment:");
                            Console.WriteLine($"Patient : {selectedAppointment.patients.Name}");
                            //Console.WriteLine($"Contact : {selectedAppointment.patients.Contact}");
                            Console.WriteLine($"Time    : {selectedAppointment.AllocatedTimeDate:HH:mm} - {selectedAppointment.allocatedTimeUpTo:HH:mm}");
                            //Console.WriteLine($"PatientId : {selectedAppointment.patients.PatientId}");

                            int prescriptionId = await AddPrescriptionFlowAsync(selectedAppointment);

                            if (prescriptionId > 0)
                            {
                                await AddMedicinesFlowAsync(prescriptionId);
                                await AddLabTestsFlowAsync(prescriptionId);
                            }
                            else
                            {
                                ConsoleMessageHelper.WriteWarning("Prescription not created. Skipping medicines & lab tests.");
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
                    ConsoleMessageHelper.WriteError($"An error occurred: {ex.Message}");
                }
            }
        }
        #endregion
    }
}
