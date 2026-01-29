using ClassLibraryValidationHelper;
using ClinicManagementSystem.Helper;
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
            //search by name
            Console.Write("Enter patient name to search (or press Enter to skip): ");
            string name = Console.ReadLine();

            //search by contact number
            Console.Write("Enter contact number to search (or press Enter to skip): ");
            string contact = Console.ReadLine();

            Console.Clear();

            //passing the name and contact to service layer  
            var patients = await _receptionistServices.SearchPatientsServiceAsync(name, contact);

            
            Patients selectedPatient = null;

            // If matching patients are found
            if (patients.Count > 0)
            {
                ConsoleMessageHelper.WriteSuccess("\nPatients found:");
                ConsoleMessageHelper.WriteTableHeader(string.Format("{0,-10} {1,-20} {2,-15} {3,-10}","MMRID", "Name", "Contact", "Gender"));

                // Displaying each patient with details
                foreach (var p in patients)
                {
                    ConsoleMessageHelper.WriteTableRow(string.Format("{0,-10} {1,-20} {2,-15} {3,-10}",p.PatientId, p.Name, p.Contact, p.Gender));
                }

                //loop to select the option 
                while (true)
                {
                    Console.WriteLine("\nChoose an option:");
                    Console.WriteLine("1. Select patient from list");
                    Console.WriteLine("2. Add new patient");
                    Console.Write("Enter choice: ");

                    //choice can only be 1 or 2 
                    if (!int.TryParse(Console.ReadLine(), out int choice) ||(choice != 1 && choice != 2))
                    {
                        ConsoleMessageHelper.WriteWarning("Invalid choice.");
                        continue;
                    }

                    Console.Clear();

                    //when choice is 1 
                    if (choice == 1)
                    {
                        //passing the selected patient to another method for further processing
                        selectedPatient = SelectPatientFromList(patients);
                    }
                    else
                    {
                        //calling another method for creating a new patient
                        selectedPatient = await AddNewPatientFlowAsync();
                    }

                    break;
                }
            }
            else
            {

                ConsoleMessageHelper.WriteWarning("No patients found. Adding new patient...");

                //calling another method for creating a new patient
                selectedPatient = await AddNewPatientFlowAsync();
            }
            // Returning the selected patient
            return selectedPatient;
        }
        #endregion

        #region update patient method
        private async Task UpdatePatientFlowAsync(Patients patient)
        {
            Console.WriteLine("\n--- Update Patient Details ---");
            Console.WriteLine($"Updating patient: {patient.Name}");

            // ---------- NAME ----------
            while (true)
            {
                Console.Write($"Name ({patient.Name}): ");
                string nameInput = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(nameInput))
                    break; // keep existing

                if (ValidationChecker.IsValidName(nameInput))
                {
                    patient.Name = nameInput.Trim();
                    break;
                }
                else
                {
                    ConsoleMessageHelper.WriteWarning("Invalid name. Only alphabets and single spaces allowed.");
                }
            }

            while (true)
            {
                Console.Write($"Gender ({patient.Gender}) [M/F/O]: ");
                string genderInput = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(genderInput))
                    break;

                genderInput = genderInput.Trim();

                if (genderInput.Equals("M", StringComparison.OrdinalIgnoreCase) ||
                    genderInput.Equals("F", StringComparison.OrdinalIgnoreCase) ||
                    genderInput.Equals("O", StringComparison.OrdinalIgnoreCase))
                {
                    patient.Gender = char.ToUpper(genderInput[0]) + genderInput.Substring(1).ToLower();
                    break;
                }
                else
                {
                    ConsoleMessageHelper.WriteWarning("Invalid gender. Enter M, F, or O.");
                }
            }

            while (true)
            {
                Console.Write($"Contact ({patient.Contact}): ");
                string contactInput = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(contactInput))
                    break;

                if (ValidationChecker.IsValidPhoneNumber(contactInput))
                {
                    patient.Contact = contactInput.Trim();
                    break;
                }
                else
                {
                    ConsoleMessageHelper.WriteWarning("Invalid contact number. Format: +<countrycode><number>");
                }
            }

            while (true)
            {
                Console.Write($"Address ({patient.Address}): ");
                string addressInput = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(addressInput))
                    break;

                if (ValidationChecker.CommonValidator(addressInput))
                {
                    patient.Address = addressInput.Trim();
                    break;
                }
                else
                {
                    ConsoleMessageHelper.WriteWarning("Invalid address format. Please avoid special character misuse.");
                }
            }

            int result = await _receptionistServices.UpdatePatientServiceAsync(patient);

            if (result > 0)
                ConsoleMessageHelper.WriteSuccess("Patient details updated successfully.");
            else
                ConsoleMessageHelper.WriteWarning("Failed to update patient details.");

            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
            Console.Clear();
        }
        #endregion


        #region reusable method for adding patient
        private async Task<Patients> AddNewPatientFlowAsync()
            {
                Console.WriteLine("\n--- Add New Patient ---");

                string name;
                while (true)
                {
                    Console.Write("Name: ");
                    name = Console.ReadLine();

                    if (!ValidationChecker.IsValidName(name))
                    {
                        ConsoleMessageHelper.WriteWarning("Invalid name. Use alphabets only (no leading/trailing spaces).");
                        continue;
                    }
                    break;
                }

                string gender;
                while (true)
                {
                    Console.Write("Gender (M/F/O): ");
                    gender = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(gender))
                    {
                        ConsoleMessageHelper.WriteWarning("Gender cannot be empty.");
                        continue;
                    }

                    gender = gender.Trim();

                    if (gender.Equals("M", StringComparison.OrdinalIgnoreCase) ||
                        gender.Equals("F", StringComparison.OrdinalIgnoreCase) ||
                        gender.Equals("O", StringComparison.OrdinalIgnoreCase))
                    {
                        break;
                    }

                    ConsoleMessageHelper.WriteWarning("Invalid gender. Please enter M, F, or O.");
                }

                string contact;
                while (true)
                {
                    Console.Write("Contact: ");
                    contact = Console.ReadLine()?.Trim();

                    if (!ValidationChecker.IsValidPhoneNumber(contact))
                    {
                        ConsoleMessageHelper.WriteWarning("Invalid phone number. Example: +919876543210");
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
                        ConsoleMessageHelper.WriteWarning("Invalid date format. Use yyyy-mm-dd.");
                        continue;
                    }

                    if (dob >= DateTime.Today)
                    {
                        ConsoleMessageHelper.WriteWarning("DOB must be a past date.");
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
                        ConsoleMessageHelper.WriteWarning("Invalid address. Avoid special characters at start/end.");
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

                int newPatientId = await _receptionistServices.AddNewPatientServiceAsync(patient);

                if (newPatientId <= 0)
                {
                    ConsoleMessageHelper.WriteWarning("Failed to add patient. Please try again.");
                    return null;
                }

                patient.PatientId = newPatientId;

                ConsoleMessageHelper.WriteSuccess($"Patient added successfully. MMRID: {newPatientId}");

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
                    ConsoleMessageHelper.WriteWarning("Invalid choice. Please select 1 or 2.");
                    continue;
                }
                Console.Clear();
                return selectedDay;
            }
        }
        #endregion

        private List<(DateTime From, DateTime To)> GenerateTimeSlots(DateTime day,TimeSpan workStart,TimeSpan workEnd,List<(DateTime From, DateTime To)> bookedSlots)
        {
            List<(DateTime From, DateTime To)> slots = new();

            DateTime slotStart = day.Date.Add(workStart);
            DateTime slotEndLimit = day.Date.Add(workEnd);

            const int SLOT_DURATION_MINUTES = 20;
            const int MAX_SLOTS_PER_DAY = 30;

            while (slotStart.AddMinutes(SLOT_DURATION_MINUTES) <= slotEndLimit
                   && slots.Count < MAX_SLOTS_PER_DAY)
            {
                DateTime slotEnd = slotStart.AddMinutes(SLOT_DURATION_MINUTES);

                if (day.Date == DateTime.Today && slotStart <= DateTime.Now)
                {
                    slotStart = slotEnd;
                    continue;
                }

                bool overlaps = bookedSlots.Any(b =>
                    slotStart < b.To && slotEnd > b.From);

                if (!overlaps)
                {
                    slots.Add((slotStart, slotEnd));
                }

                slotStart = slotEnd;
            }

            return slots;
        }



        #region reusable method for booking
        private async Task BookAppointmentAsync(Patients selectedPatient, int selectedDay)
        {
            int dayOffset = selectedDay == 1 ? 0 : 1;

            var availableDoctors =
                await _receptionistServices.AvailableDoctorsServiceAsync(dayOffset);

            if (availableDoctors.Count == 0)
            {
                ConsoleMessageHelper.WriteWarning("No doctors available for the selected day.");
                return;
            }

            // Display doctors
            Console.WriteLine("\n---------------- Available Doctors ----------------");
            ConsoleMessageHelper.WriteTableHeader(string.Format("{0,-10} {1,-25} {2,-20} {3,-12} {4,-12}",
                "DoctorCode", "Doctor Name", "Specialization", "Start", "End"));

            for (int i = 0; i < availableDoctors.Count; i++)
            {
                var d = availableDoctors[i];
                ConsoleMessageHelper.WriteTableRow(string.Format("{0,-10} {1,-25} {2,-20} {3,-12} {4,-12}",
                    $"DR{i + 1}",
                    d.DoctorName,
                    d.SpecializationName,
                    d.StartTime,
                    d.EndTime));
            }

            // Select doctor
            AvailableDoctorDto selectedDoctor;

            while (true)
            {
                Console.Write($"\nSelect Doctor (1 - {availableDoctors.Count}): ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    ConsoleMessageHelper.WriteWarning("Invalid input. Enter a number.");
                    continue;
                }

                if (choice < 1 || choice > availableDoctors.Count)
                {
                    ConsoleMessageHelper.WriteWarning("Invalid selection. Please choose a valid doctor number.");
                    continue;
                }

                selectedDoctor = availableDoctors[choice - 1];
                break;
            }

            // Determine booking date
            DateTime bookingDate =
                selectedDay == 1 ? DateTime.Today : DateTime.Today.AddDays(1);

            // Fetch booked slots for that doctor & date
            var bookedSlots =
                await _receptionistServices.GetBookedSlotsAsync(
                    selectedDoctor.DoctorId,
                    bookingDate);

            // Generate available slots (20 mins)
            var availableSlots = GenerateTimeSlots(
                bookingDate,
                selectedDoctor.StartTime,
                selectedDoctor.EndTime,
                bookedSlots);

            if (availableSlots.Count == 0)
            {
                ConsoleMessageHelper.WriteWarning("No available time slots for the selected day.");
                return;
            }

            // Display slots
            Console.WriteLine("\n--- Available Time Slots ---");
            for (int i = 0; i < availableSlots.Count; i++)
            {
                Console.WriteLine(
                    $"{i + 1}. {availableSlots[i].From:HH:mm} - {availableSlots[i].To:HH:mm}");
            }

            // Select slot
            (DateTime From, DateTime To) selectedSlot;

            while (true)
            {
                Console.Write($"\nSelect Slot (1 - {availableSlots.Count}): ");

                if (!int.TryParse(Console.ReadLine(), out int slotChoice))
                {
                    ConsoleMessageHelper.WriteWarning("Invalid input.");
                    continue;
                }

                if (slotChoice < 1 || slotChoice > availableSlots.Count)
                {
                    ConsoleMessageHelper.WriteWarning("Invalid slot number.");
                    continue;
                }

                var slot = availableSlots[slotChoice - 1];
                selectedSlot = (slot.From, slot.To);
                break;
            }

            // Attempt booking
            var booking =
                await _receptionistServices.AppointmentBookingServiceAsync(
                    selectedPatient.PatientId,
                    selectedDoctor.DoctorId,
                    selectedSlot.From,
                    selectedSlot.To);

            Console.WriteLine("\n--- Appointment Status ---");
            Console.WriteLine($"Status : {booking.StatusMessage}");

            if (booking.AppointmentId <= 0)
            {
                ConsoleMessageHelper.WriteWarning("Booking failed.");
                return;
            }

            //Console.WriteLine($"AppointmentId : {booking.AppointmentId}");
            Console.WriteLine($"Token         : {booking.Token}");
            Console.WriteLine($"From          : {booking.AllocatedFrom:HH:mm}");
            Console.WriteLine($"To            : {booking.AllocatedUpto:HH:mm}");

            // Generate bill
            var bill = await _receptionistServices.GeneratePatientBillServiceAsync(booking.AppointmentId);

            Console.WriteLine("\n--- Bill Generated ---");
            //Console.WriteLine($"Bill ID : {bill.PatientBillId}");
            Console.WriteLine($"Amount  : {bill.BillAmount}");
            Console.WriteLine($"Status  : {bill.BillStatus}");

            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
            Console.Clear();
        }

        private async Task<Patients> SearchAndSelectPatientForUpdateAsync()
        {
            Console.Write("Enter patient name to search (or press Enter to skip): ");
            string name = Console.ReadLine();

            Console.Write("Enter contact number to search (or press Enter to skip): ");
            string contact = Console.ReadLine();

            Console.Clear();

            var patients = await _receptionistServices.SearchPatientsServiceAsync(name, contact);

            if (patients.Count == 0)
            {
                ConsoleMessageHelper.WriteWarning("No patients found.");
                return null;
            }

            //Console.WriteLine("\nPatients found:");
            //Console.WriteLine("{0,-10} {1,-20} {2,-15} {3,-10}",
            //    "MMRID", "Name", "Contact", "Gender");

            //foreach (var p in patients)
            //{
            //    Console.WriteLine("{0,-10} {1,-20} {2,-15} {3,-10}",
            //        p.PatientId, p.Name, p.Contact, p.Gender);
            //}

            // ONLY selection, no add
            return SelectPatientFromList(patients);
        }


        #endregion

        #region resuable tethod for selecting patients from list
        private Patients SelectPatientFromList(List<Patients> patients)
        {
            Console.WriteLine("\n-------------------- Patient List --------------------");
            ConsoleMessageHelper.WriteTableHeader(string.Format("{0,-10} {1,-20} {2,-15} {3,-10}", "MMRID", "Name", "Contact", "Gender"));


            foreach (var p in patients)
            {
                ConsoleMessageHelper.WriteTableRow(string.Format("{0,-10} {1,-20} {2,-15} {3,-10}", p.PatientId, p.Name, p.Contact, p.Gender));

            }

            while (true)
            {
                Console.Write("\nEnter Patient MMRID to select: ");

                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    ConsoleMessageHelper.WriteWarning("Invalid input.");
                    continue;
                }

                var patient = patients.FirstOrDefault(p => p.PatientId == id);
                if (patient == null)
                {
                    ConsoleMessageHelper.WriteWarning("Patient not found.");
                    continue;
                }

                return patient;
            }
        }
        #endregion

        #region Main menu for Receptionist
        public async Task ShowMenu()
        {
            //Console.WriteLine("");
            //Console.WriteLine(" Login successful. Welcome Receptionist!");
            Console.WriteLine("");

            //while loop for Receptionist Menu and CRUD Operations
            while (true)
            {
                Console.WriteLine("-------Receptionist  Menu --------");
                Console.WriteLine("1. Register Appointment");
                Console.WriteLine("2. Book Appointment");
                Console.WriteLine("3. Update Patient Details");
                Console.WriteLine("4. Logout");


                Console.Write("Enter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > 4)
                {
                    ConsoleMessageHelper.WriteWarning("Invalid choice...Please try again");
                    continue;
                }

                try
                {
                    switch (choice)
                    {
                        case 1:
                            await AddNewPatientFlowAsync();   
                            break;
                        case 2:
                            {
                                var selectedPatient = await SearchAndSelectPatientAsync();

                                if (selectedPatient == null)
                                {
                                    ConsoleMessageHelper.WriteWarning("Patient selection failed.");
                                    break;
                                }

                                int selectedDay = SelectBookingDay();
                                await BookAppointmentAsync(selectedPatient, selectedDay);
                                break;
                            }

                        case 3:
                            {
                                var selectedPatient = await SearchAndSelectPatientForUpdateAsync();

                                if (selectedPatient == null)
                                {
                                    ConsoleMessageHelper.WriteWarning("Patient selection failed.");
                                    break;
                                }

                                await UpdatePatientFlowAsync(selectedPatient);
                                break;
                            }


                        case 4:
                            Console.WriteLine("Logging out....");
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
