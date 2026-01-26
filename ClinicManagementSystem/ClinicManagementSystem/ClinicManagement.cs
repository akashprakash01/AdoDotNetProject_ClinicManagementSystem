using ClinicManagementSystem.DoctorMenu;
using ClinicManagementSystem.ReceptionistMenu;
using ClinicManagementSystem.Repositories;
using ClinicManagementSystem.Security;
using ClinicManagementSystem.Services;
using static System.Net.Mime.MediaTypeNames;

namespace ClinicManagementSystem
{

    internal class ClinicManagement
    {
        #region Main method
        static void Main(string[] args)
        {
            LoginProcess().GetAwaiter().GetResult();
            Console.WriteLine("Press any key to exit");
            Console.ReadKey();
        }
        #endregion 
        #region login process method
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
                Console.Write("Enter your choice: ");
                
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
                            //getting  username and password from the user
                            Console.Write("Enter Username: ");
                            string username = Console.ReadLine();

                            Console.Write("Enter Password: ");
                            string password = Console.ReadLine();   

                            //establishing connection
                            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["CsWin"].ConnectionString;

                            //invoking the LoginRepository class by passing connection string (with the reference of ILoginRepository to achieve abstraction)
                            ILoginRepository loginRepo = new LoginRepository(connectionString);

                            //using obj created with the reference of  ILoginRepository calling the LoginAsync method in the class by passing username and password 
                            // and storing the result to a var variable
                            var result = await loginRepo.LoginAsync(username, password);

                            //checking the return result after the method returns the value

                            if(result.returnValue == -1)
                            {
                                Console.WriteLine("Invalid Username and Password");
                                break;
                            }
                            //for successful Receptionist login
                            else if (result.roleId == 1) // Receptionist
                            {
                                LoggedInContext.SetSession(employeeId: result.employeeId,roleId: result.roleId);

                                IReceptionistRepository receptionistRepo = new ReceptionistRepository(connectionString);

                                IReceptionistServices receptionistService = new ReceptionistServices(receptionistRepo);

                                ReceptionistDashboard menu = new ReceptionistDashboard(receptionistService);

                                await menu.ShowMenu();

                                LoggedInContext.Clear(); // logout cleanup
                                continue;
                            }
                            //for successful doctor login
                            else if (result.roleId == 2)
                            {
                                var loginresult = await loginRepo.LoginAsync(username, password);
                                LoggedInContext.SetSession(
                                    loginresult.employeeId,
                                    loginresult.roleId,
                                    loginresult.doctorId   

                                );


                                IDoctorRepository doctorRepo = new DoctorRepository(connectionString);

                                IDoctorServices doctorService = new DoctorServices(doctorRepo);

                                DoctorDashboard menu = new DoctorDashboard(doctorService);

                                await menu.ShowMenu();

                                LoggedInContext.Clear();
                                continue;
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
        #endregion


    }
}
