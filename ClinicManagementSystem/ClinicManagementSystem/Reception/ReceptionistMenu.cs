using ClassLibraryValidationHelper;
using ClinicManagementSystem.Models;
using ClinicManagementSystem.Repositories;
using ClinicManagementSystem.Services;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using ClassLibraryValidationHelper;

namespace ClinicManagementSystem.ReceptionistMenu
{
    //ReceptionistDashboard  
    public class ReceptionistDashboard
    {
        //private _receptionistServices variable for IReceptionistServices
        private readonly IReceptionistServices _receptionistServices;


        // Constructor injection (calling the IReceptionistServices Interface inside ReceptionistDashboard constructor)
        public ReceptionistDashboard(IReceptionistServices receptionistServices)
        {

            _receptionistServices = receptionistServices;
        }

        #region Reusable method for SearchAndSelectPatient
        private async Task<Patients> SearchAndSelectPatientAsync()
        {
            Console.Write("Enter patient name (or press Enter to skip): ");
            string name = Console.ReadLine();

            Console.Write("Enter contact number (or press Enter to skip): ");
            string contact = Console.ReadLine();

            var patients = await _receptionistServices.SearchPatientsServiceAsync(name, contact);

            Patients selectedPatient = null;

            if (patients.Count > 0)
            {
                Console.WriteLine("\nPatients found:");
                Console.WriteLine("{0,-10} {1,-20} {2,-15} {3,-10}",
                    "ID", "Name", "Contact", "Gender");

                foreach (var p in patients)
                {
                    Console.WriteLine("{0,-10} {1,-20} {2,-15} {3,-10}",
                        p.PatientId, p.Name, p.Contact, p.Gender);
                }

                while (true)
                {
                    Console.WriteLine("\nChoose an option:");
                    Console.WriteLine("1. Select patient from list");
                    Console.WriteLine("2. Add new patient");
                    Console.Write("Enter choice: ");

                    if (!int.TryParse(Console.ReadLine(), out int choice) ||
                        (choice != 1 && choice != 2))
                    {
                        Console.WriteLine("Invalid choice.");
                        continue;
                    }

                    if (choice == 1)
                    {
                        selectedPatient = SelectPatientFromList(patients);
                    }
                    else
                    {
                        selectedPatient = await AddNewPatientFlowAsync();
                    }

                    break;
                }
            }
            else
            {
                Console.WriteLine("No patients found. Adding new patient...");
                selectedPatient = await AddNewPatientFlowAsync();
            }

            return selectedPatient;
        }
        #endregion

        #region update patient method
        private async Task UpdatePatientFlowAsync(Patients patient)
        {
            Console.WriteLine("\n--- Update Patient Details ---");
            Console.WriteLine($"Updating patient: {patient.Name} (ID: {patient.PatientId})");

            Console.Write($"Name ({patient.Name}): ");
            string name = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(name) && ValidationChecker.IsValidName(name))
                patient.Name = name;

            Console.Write($"Gender ({patient.Gender}): ");
            string gender = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(gender))
                patient.Gender = gender;

            Console.Write($"Contact ({patient.Contact}): ");
            string contact = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(contact) &&
                ValidationChecker.IsValidPhoneNumber(contact))
                patient.Contact = contact;

            Console.Write($"Address ({patient.Address}): ");
            string address = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(address) &&
                ValidationChecker.CommonValidator(address))
                patient.Address = address;

            int result = await _receptionistServices.UpdatePatientServiceAsync(patient);

            if (result > 0)
                Console.WriteLine("Patient details updated successfully.");
            else
                Console.WriteLine("Failed to update patient details.");
        }
        #endregion

        #region reusable method for adding patient
        private async Task<Patients> AddNewPatientFlowAsync()
            {
                Console.WriteLine("\n--- Add New Patient ---");

                string name;
                while (true)
                {
                    Console.Write("Name: ");name = Console.ReadLine();

                    if (!ValidationChecker.IsValidName(name))
                    {
                        Console.WriteLine("Invalid name. Use alphabets only (no leading/trailing spaces).");
                        continue;
                    }
                    break;
                }

                string gender;
                while (true)
                {
                    Console.Write("Gender (Male/Female/Other): ");
                    gender = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(gender))
                    {
                        Console.WriteLine("Gender cannot be empty.");
                        continue;
                    }

                    gender = gender.Trim();

                    if (gender.Equals("Male", StringComparison.OrdinalIgnoreCase) ||
                        gender.Equals("Female", StringComparison.OrdinalIgnoreCase) ||
                        gender.Equals("Other", StringComparison.OrdinalIgnoreCase))
                    {
                        break;
                    }

                    Console.WriteLine("Invalid gender. Please enter Male, Female, or Other.");
                }

                string contact;
                while (true)
                {
                    Console.Write("Contact: ");
                    contact = Console.ReadLine();

                    if (!ValidationChecker.IsValidPhoneNumber(contact))
                    {
                        Console.WriteLine("Invalid phone number. Example: +919876543210");
                        continue;
                    }
                    break;
                }

                DateTime dob;
                while (true)
                {
                    Console.Write("DOB (yyyy-mm-dd): ");
                    string dobInput = Console.ReadLine();

                    if (!ValidationChecker.IsValidDate(dobInput) ||
                        !DateTime.TryParse(dobInput, out dob))
                    {
                        Console.WriteLine("Invalid date format. Use yyyy-mm-dd.");
                        continue;
                    }

                    if (dob >= DateTime.Today)
                    {
                        Console.WriteLine("DOB must be a past date.");
                        continue;
                    }

                    break;
                }

                string address;
                while (true)
                {
                    Console.Write("Address: ");
                    address = Console.ReadLine();

                    if (!ValidationChecker.CommonValidator(address))
                    {
                        Console.WriteLine("Invalid address. Avoid special characters at start/end.");
                        continue;
                    }
                    break;
                }

                Patients patient = new Patients
                {
                    Name = name,
                    Gender = gender,
                    Contact = contact,
                    Dob = dob,
                    Address = address
                };

                int newPatientId =
                    await _receptionistServices.AddNewPatientServiceAsync(patient);

                if (newPatientId <= 0)
                {
                    Console.WriteLine("Failed to add patient. Please try again.");
                    return null;
                }

                patient.PatientId = newPatientId;

                Console.WriteLine($"Patient added successfully. ID: {newPatientId}");

                return patient;
            }
        #endregion

        #region reusable method for selecting booking day
        private int SelectBookingDay()
        {
            while (true)
            {
                Console.WriteLine("\nSelect day for booking:");
                Console.WriteLine("1. Today");
                Console.WriteLine("2. Tomorrow");
                Console.Write("Enter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out int selectedDay) ||
                    (selectedDay != 1 && selectedDay != 2))
                {
                    Console.WriteLine("Invalid choice. Please select 1 or 2.");
                    continue;
                }

                return selectedDay;
            }
        }
        #endregion

        #region reusable method for booking
        private async Task BookAppointmentAsync(Patients selectedPatient,int selectedDay)
        {
            int dayOffset = selectedDay == 1 ? 0 : 1;

            var availableDoctors =
                await _receptionistServices.AvailableDoctorsServiceAsync(dayOffset);

            if (availableDoctors.Count == 0)
            {
                Console.WriteLine("No doctors available for the selected day.");
                return;
            }

            // Display doctors
            Console.WriteLine("\n---------------- Available Doctors ----------------");
            Console.WriteLine("{0,-10} {1,-25} {2,-20} {3,-12} {4,-12}",
                "DoctorId", "Doctor Name", "Specialization", "Start", "End");

            foreach (var d in availableDoctors)
            {
                Console.WriteLine("{0,-10} {1,-25} {2,-20} {3,-12} {4,-12}",
                    d.DoctorId, d.DoctorName, d.SpecializationName, d.StartTime, d.EndTime);
            }

            // Select doctor
            AvailableDoctorDto selectedDoctor;
            while (true)
            {
                Console.Write("Enter Doctor ID to select: ");
                if (!int.TryParse(Console.ReadLine(), out int doctorId))
                {
                    Console.WriteLine("Invalid Doctor ID.");
                    continue;
                }

                selectedDoctor = availableDoctors.FirstOrDefault(d => d.DoctorId == doctorId);
                if (selectedDoctor == null)
                {
                    Console.WriteLine("Doctor not found.");
                    continue;
                }
                break;
            }

            // Slot availability
            var slotStatus =
                await _receptionistServices.DoctorAvailabilityCheckServiceAsync(selectedDoctor.DoctorId);

            if (slotStatus.RemainingSlots == 0)
            {
                Console.WriteLine("No slots remaining for the doctor.");
                return;
            }

            Console.WriteLine("\n--- Doctor Availability ---");
            Console.WriteLine($"Remaining Slots : {slotStatus.RemainingSlots}");

            // Time input
            while (true)
            {
                // Time input
                DateTime startTime, endTime;

                Console.Write("Enter start time (HH:mm): ");
                string startInput = Console.ReadLine();

                Console.Write("Enter end time (HH:mm): ");
                string endInput = Console.ReadLine();

                if (!TimeSpan.TryParse(startInput, out TimeSpan startSpan) ||
                    !TimeSpan.TryParse(endInput, out TimeSpan endSpan))
                {
                    Console.WriteLine("Invalid time format. Please use HH:mm.");
                    continue;
                }

                if (endSpan <= startSpan)
                {
                    Console.WriteLine("End time must be after start time.");
                    continue;
                }

                DateTime bookingDate =
                    selectedDay == 1 ? DateTime.Today : DateTime.Today.AddDays(1);

                startTime = bookingDate.Add(startSpan);
                endTime = bookingDate.Add(endSpan);

                // Attempt booking
                var booking =
                    await _receptionistServices.AppointmentBookingServiceAsync(
                        selectedPatient.PatientId,
                        selectedDoctor.DoctorId,
                        startTime,
                        endTime);

                Console.WriteLine("\n--- Appointment Status ---");
                Console.WriteLine($"Status : {booking.StatusMessage}");

                // ❌ Booking failed → retry time input
                if (booking.AppointmentId <= 0)
                {
                    Console.WriteLine("Please try another time slot.\n");
                    continue;
                }

                Console.WriteLine($"AppointmentId : {booking.AppointmentId}");
                Console.WriteLine($"Token         : {booking.Token}");
                Console.WriteLine($"From          : {booking.AllocatedFrom:HH:mm}");
                Console.WriteLine($"To            : {booking.AllocatedUpto:HH:mm}");

                // Generate bill
                var bill =
                    await _receptionistServices.GeneratePatientBillServiceAsync(booking.AppointmentId);

                Console.WriteLine("\n--- Bill Generated ---");
                Console.WriteLine($"Bill ID : {bill.PatientBillId}");
                Console.WriteLine($"Amount  : ₹{bill.BillAmount}");
                Console.WriteLine($"Status  : {bill.BillStatus}");

                break; // exit booking loop ONLY after success
            }

        }
        #endregion

        #region resuable tethod for selecting patients from list
        private Patients SelectPatientFromList(List<Patients> patients)
        {
            Console.WriteLine("\n-------------------- Patient List --------------------");
            Console.WriteLine("{0,-10} {1,-20} {2,-15} {3,-10}",
                "ID", "Name", "Contact", "Gender");

            foreach (var p in patients)
            {
                Console.WriteLine("{0,-10} {1,-20} {2,-15} {3,-10}",
                    p.PatientId, p.Name, p.Contact, p.Gender);
            }

            while (true)
            {
                Console.Write("\nEnter Patient ID to select: ");

                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("Invalid input.");
                    continue;
                }

                var patient = patients.FirstOrDefault(p => p.PatientId == id);
                if (patient == null)
                {
                    Console.WriteLine("Patient not found.");
                    continue;
                }

                return patient;
            }
        }
        #endregion

        #region Main menu for Receptionist
        public async Task ShowMenu()
        {
            Console.WriteLine("");
            Console.WriteLine(" Login successful. Welcome Receptionist!");
            Console.WriteLine("");

            //while loop for Receptionist Menu and CRUD Operations
            while (true)
            {
                Console.WriteLine("-------Receptionist  Menu --------");
                Console.WriteLine("1. Book Appointment");
                Console.WriteLine("2. Update Patient Details");
                Console.WriteLine("3. Logout");


                Console.Write("Enter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > 3)
                {
                    Console.WriteLine("Invalid choice...Please try again");
                    continue;
                }

                try
                {
                    switch (choice)
                    {
                        //case 1 Searching Patient details
                        case 1:
                            {
                                var selectedPatient = await SearchAndSelectPatientAsync();

                                if (selectedPatient == null)
                                {
                                    Console.WriteLine("Patient selection failed.");
                                    break;
                                }

                                int selectedDay = SelectBookingDay();
                                await BookAppointmentAsync(selectedPatient, selectedDay);
                                break;
                            }

                        case 2:
                            {
                                var selectedPatient = await SearchAndSelectPatientAsync();

                                if (selectedPatient == null)
                                {
                                    Console.WriteLine("Patient selection failed.");
                                    break;
                                }

                                await UpdatePatientFlowAsync(selectedPatient);
                                break;
                            }


                        case 3:
                            Console.WriteLine("Logging out");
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
