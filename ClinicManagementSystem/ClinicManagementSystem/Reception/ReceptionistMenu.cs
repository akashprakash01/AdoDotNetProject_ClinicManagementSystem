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


        //Main menu for Receptionist
        public async Task ShowMenu()
        {
            Console.WriteLine("");
            Console.WriteLine(" Login successful. Welcome Receptionist!");
            Console.WriteLine("");

            //while loop for Receptionist Menu and CRUD Operations
            while (true)
            {
                Console.WriteLine("-------Receptionist  Menu --------");
                Console.WriteLine("1. Search Patient");
                Console.WriteLine("2. Logout");

                Console.Write("Enter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > 2)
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
                            Console.Write("Enter patient name (or press Enter to skip): ");
                            string name = Console.ReadLine();

                            Console.Write("Enter contact number (or press Enter to skip): ");
                            string contact = Console.ReadLine();

                            // through private _receptionistServices variable calling Search Patient Service
                            var patients = await _receptionistServices.SearchPatientsServiceAsync(name, contact);

                            // no patients found situation
                            if (patients.Count == 0)
                            {

                                Console.WriteLine("No patients found.");
                            }
                            else
                            {
                                //displaying patients details
                                Console.WriteLine("\n-------------------- Patient List --------------------");
                                Console.WriteLine("{0,-10} {1,-20} {2,-15} {3,-10}","ID", "Name", "Contact", "Gender");
                                Console.WriteLine(
                                    "{0,-10} {1,-20} {2,-15} {3,-10}","----------", "--------------------", "---------------", "----------");

                                foreach (var patient in patients)
                                {
                                    Console.WriteLine("{0,-10} {1,-20} {2,-15} {3,-10}",patient.PatientId,patient.Name,patient.Contact,patient.Gender);
                                }
                                Console.WriteLine("");

                                int selectedPatientId;
                                Patients selectedPatient = null;

                                while (true)
                                {
                                    Console.Write("Enter Patient ID to select: ");

                                    if (!int.TryParse(Console.ReadLine(), out selectedPatientId))
                                    {
                                        Console.WriteLine("Invalid input. Please enter a valid Patient ID.");
                                        continue;
                                    }

                                    selectedPatient = patients.FirstOrDefault(p => p.PatientId == selectedPatientId);

                                    if (selectedPatient == null)
                                    {
                                        Console.WriteLine("Patient ID not found. Please select from the list.");
                                        continue;
                                    }

                                    Console.WriteLine($"Selected Patient: {selectedPatient.Name})");
                                    break;
                                }


                                // initializing the day 
                                int selectedDay;

                                while (true)
                                {
                                    //booking selection according to user wish
                                    Console.WriteLine("\nSelect day for booking:");
                                    Console.WriteLine("1. Today");
                                    Console.WriteLine("2. Tomorrow");
                                    Console.Write("Enter your choice: ");

                                    if (!int.TryParse(Console.ReadLine(), out selectedDay) ||(selectedDay != 1 && selectedDay != 2))
                                    {
                                        Console.WriteLine("Invalid choice. Please select 1 or 2.");
                                        continue;
                                    }
                                    break;
                                }


                                int dayOffset = selectedDay == 1 ? 0 : 1;

                                //connecting to service layer AvailableDoctorsServiceAsync  method 
                                var availableDoctors =await _receptionistServices.AvailableDoctorsServiceAsync(dayOffset);

                                // no doctors for the day
                                if (availableDoctors.Count == 0)
                                {
                                    Console.WriteLine("No doctors available for the selected day.");
                                }
                                else
                                {
                                    //listing the number of doctors working for the day
                                    Console.WriteLine("\n---------------- Available Doctors ----------------");
                                    Console.WriteLine("{0,-10} {1,-25} {2,-20} {3,-12} {4,-12}", "DoctorId", "Doctor Name","SpecializationName", "Start Time", "End Time");
                                    Console.WriteLine("{0,-10} {1,-25} {2,-20} {3,-12} {4,-12}", "--------", "-------------------------", "----------", "----------","------");

                                    foreach (var doctor in availableDoctors)
                                    {
                                        Console.WriteLine("{0,-10} {1,-25} {2,-20} {3,-12} {4,-12}", doctor.DoctorId,doctor.DoctorName,doctor.SpecializationName,doctor.StartTime,doctor.EndTime);
                                    }
                                    Console.WriteLine("");
                                }

                                int selectedDoctorId;
                                AvailableDoctorDto selectedDoctor = null;

                                while (true)
                                {
                                    Console.Write("Enter Doctor ID to select: ");

                                    if (!int.TryParse(Console.ReadLine(), out selectedDoctorId))
                                    {
                                        Console.WriteLine("Invalid input. Please enter a valid Doctor ID.");
                                        continue;
                                    }

                                    // search from the displayed doctors list
                                    selectedDoctor = availableDoctors.FirstOrDefault(d => d.DoctorId == selectedDoctorId);

                                    if (selectedDoctor == null)
                                    {
                                        Console.WriteLine("Doctor ID not found. Please select from the list above.");
                                        continue;
                                    }
                                    //check if any slots are available for the doctor

                                    var doctorSlotCheck = await _receptionistServices.DoctorAvailabilityCheckServiceAsync(selectedDoctorId);

                                    if (doctorSlotCheck == null)
                                    {
                                        Console.WriteLine("Unable to fetch doctor availability.");
                                    }
                                    else if (doctorSlotCheck.RemainingSlots == 0)
                                    {
                                        Console.WriteLine("No slots remaining for the day.");
                                    }
                                    else
                                    {
                                        Console.WriteLine("\n--- Doctor Availability ---");
                                        Console.WriteLine($"Status          : {doctorSlotCheck.StatusMessage}");
                                        Console.WriteLine($"Total Slots     : {doctorSlotCheck.TotalSlotsForDay}");
                                        Console.WriteLine($"Booked Slots    : {doctorSlotCheck.BookedSlots}");
                                        Console.WriteLine($"Remaining Slots : {doctorSlotCheck.RemainingSlots}");
                                        Console.WriteLine();

                                        DateTime startTime;
                                        DateTime endTime;

                                        while (true)
                                        {
                                            Console.Write("Enter appointment start time (HH:mm): ");
                                            string startInput = Console.ReadLine();

                                            Console.Write("Enter appointment end time (HH:mm): ");
                                            string endInput = Console.ReadLine();

                                            // Parse times
                                            if (!TimeSpan.TryParse(startInput, out TimeSpan startSpan) ||
                                                !TimeSpan.TryParse(endInput, out TimeSpan endSpan))
                                            {
                                                Console.WriteLine("Invalid time format. Please use HH:mm (e.g., 10:00).");
                                                continue;
                                            }

                                            if (endSpan <= startSpan)
                                            {
                                                Console.WriteLine("End time must be greater than start time.");
                                                continue;
                                            }

                                            // Build full DateTime using selected day
                                            DateTime bookingDate = selectedDay == 1 ? DateTime.Today : DateTime.Today.AddDays(1);

                                            startTime = bookingDate.Add(startSpan);
                                            endTime = bookingDate.Add(endSpan);

                                            break;
                                        }
                                        var booking = await _receptionistServices.AppointmentBookingServiceAsync(selectedPatientId,selectedDoctorId,startTime,endTime);

                                        Console.WriteLine("\n--- Appointment Status ---");
                                        Console.WriteLine($"Status        : {booking.StatusMessage}");

                                        if (booking.AppointmentId > 0)
                                        {
                                            Console.WriteLine($"AppointmentId : {booking.AppointmentId}");
                                            Console.WriteLine($"Token         : {booking.Token}");
                                            Console.WriteLine($"From          : {booking.AllocatedFrom:HH:mm}");
                                            Console.WriteLine($"To            : {booking.AllocatedUpto:HH:mm}");

                                            var bill = await _receptionistServices.GeneratePatientBillServiceAsync(booking.AppointmentId);

                                            Console.WriteLine("\n--- Bill Generated ---");
                                            Console.WriteLine($"Bill ID       : {bill.PatientBillId}");
                                            Console.WriteLine($"Amount        : ₹{bill.BillAmount}");
                                            Console.WriteLine($"Status        : {bill.BillStatus}");
                                            Console.WriteLine($"AppointmentId : {bill.Appointment.AppointmentId}");

                                        }

                                        
                                        

                                    }
                                    break;    

                                }
                            }
                            break;

                        case 2:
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
    }

}
