using ClinicManagementSystem.Repositories;
using static System.Net.Mime.MediaTypeNames;

namespace ClinicManagementSystem
{
    internal class ClinicManagement
    {
        static void Main(string[] args)
        {
            LoginProcess().GetAwaiter().GetResult();
            Console.WriteLine("Press any key to exit");
            Console.ReadKey();
        }
        //login process method
        public static async Task LoginProcess()
        {
            Console.WriteLine("Welcome to Clinic Management System-----");

            //while loop to stay in the menu if the user entered wrong input
            while (true)
            {
                Console.WriteLine("------Login Process------");
                Console.WriteLine("1. Login");
                Console.WriteLine("2. Exit");

                //get choice from the user
                Console.Write("Enter your choice");
                
                if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice >2 )
                    {
                    Console.WriteLine("Invalid choice...Please try again");
                    continue;
                }
                //logic for choice
                try
                {
                    switch (choice)
                    {
                        case 1:
                            Console.Write("Enter Username: ");
                            string username = Console.ReadLine();

                            Console.Write("Enter Password: ");
                            string password = Console.ReadLine();   

                            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["CsWin"].ConnectionString;

                            ILoginRepository loginRepo = new LoginRepository(connectionString);

                            var result = await loginRepo.LoginAsync(username, password);

                            if(result.returnValue == -1)
                            {
                                Console.WriteLine("Invalid Username and Password");
                                break;
                            }
                            else if (result.roleId == 1)
                            {
                                Console.WriteLine("Login successful. Welcome Receptionist!");
                                //ReceptionistMenu menu = ReceptionistMenu();
                            }
                            else if (result.roleId == 2) // Doctor
                            {
                                Console.WriteLine("Login successful. Welcome Doctor!");
                                // DoctorMenu later
                            }

                            break;
                        case 2:
                            //exit
                            Console.WriteLine("Exiting the application...");
                            Environment.Exit(0);
                            return;

                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurred: {ex.Message} ");
                }

            }
        }
    }
}
