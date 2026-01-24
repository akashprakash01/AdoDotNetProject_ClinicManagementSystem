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
                Console.WriteLine("-------Receptionist  Menu--------");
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
                        //case 1 Searching Patient detils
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
                                Console.WriteLine("------------------------------------------------------");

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
