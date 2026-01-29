using ClinicManagementSystem.DoctorMenu;
using ClinicManagementSystem.Helper;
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
            ConsoleMessageHelper.WriteWithBackground("  Welcome to Clinic Management System  ",ConsoleColor.Yellow,ConsoleColor.Black);
            Console.WriteLine();


            while (true)
            {
                try
                {
                    ConsoleMessageHelper.WriteWithBackground("------Login------  ", ConsoleColor.Yellow, ConsoleColor.Black);

                    // Getting username and password input from the user
                    ConsoleMessageHelper.WriteCommoncolor("Enter Username: ");
                    string username = Console.ReadLine();

                    Console.Write("Enter Password: ");
                    string password = ReadPassword();

                    // Retrieving database connection string
                    string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["CsWin"].ConnectionString;

                    // Creating login repository with connection string
                    ILoginRepository loginRepo = new LoginRepository(connectionString);

                    //passing username and password for verification
                    var result = await loginRepo.LoginAsync(username, password);

                    //invalid password or username
                    if (result.returnValue == -1)
                    {
                        ConsoleMessageHelper.WriteError("Invalid Username or Password. Try again.");
                        //Console.WriteLine("Invalid Username or Password. Try again.");
                        continue; // stay in login loop
                    }

                    //receptionist successful login and redirection
                    if (result.roleId == 1)
                    {
                        //storing employeeId and roleId to login context
                        LoggedInContext.SetSession(result.employeeId, result.roleId);

                        //passing connection string to ReceptionistRepository using the reference of reception Repository interface 
                        IReceptionistRepository receptionistRepo = new ReceptionistRepository(connectionString);

                        //passing connection string to ReceptionistServices and reception repo as parameter using the reference of reception service interface 
                        IReceptionistServices receptionistService = new ReceptionistServices(receptionistRepo);

                        //creating object for reception dashboard and passing reception service as parameter
                        ReceptionistDashboard menu = new ReceptionistDashboard(receptionistService);

                        Console.Clear();
                        await menu.ShowMenu();

                        LoggedInContext.Clear();
                        Console.Clear();
                        continue; // back to login
                    }

                    // Doctor successful login and redirection
                    if (result.roleId == 2)
                    {
                        // Storing employeeId, roleId and doctorId in login context
                        LoggedInContext.SetSession(result.employeeId,result.roleId,result.doctorId);

                        // Creating DoctorServices using DoctorRepository dependency
                        IDoctorRepository doctorRepo = new DoctorRepository(connectionString);

                        //passing connection string to DoctorServices using the reference of doctor service interface 
                        IDoctorServices doctorService = new DoctorServices(doctorRepo);

                        //creating object for doctor dashboard and passing doctor service as parameter
                        DoctorDashboard menu = new DoctorDashboard(doctorService);

                        Console.Clear();
                        await menu.ShowMenu();

                        LoggedInContext.Clear();
                        Console.Clear();
                        continue; // back to login
                    }
                }
                catch (Exception ex)
                {
                    ConsoleMessageHelper.WriteError($"An error occurred: {ex.Message}");
                }
            }
        }

        //hashing the Password
        public static string ReadPassword()
        {
            string password = "";
            ConsoleKeyInfo key;

            do
            {
                key = Console.ReadKey(true);

                // Ignore special keys like Shift, Ctrl, etc.
                if (char.IsControl(key.KeyChar))
                {
                    // Handle Backspace
                    if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b"); // remove last *
                    }
                }
                else
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }

            } while (key.Key != ConsoleKey.Enter);

            Console.WriteLine(); // move to next line
            return password;
        }

        #endregion


    }
}
