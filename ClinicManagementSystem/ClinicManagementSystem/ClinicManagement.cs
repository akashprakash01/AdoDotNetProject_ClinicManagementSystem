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

            while (true)
            {
                try
                {
                    Console.WriteLine("\n------Login------");

                    Console.Write("Enter Username: ");
                    string username = Console.ReadLine();

                    Console.Write("Enter Password: ");
                    string password = ReadPassword();

                    string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["CsWin"].ConnectionString;

                    ILoginRepository loginRepo = new LoginRepository(connectionString);

                    var result = await loginRepo.LoginAsync(username, password);

                    if (result.returnValue == -1)
                    {
                        Console.WriteLine("Invalid Username or Password. Try again.");
                        continue; // stay in login loop
                    }

                    if (result.roleId == 1)
                    {
                        LoggedInContext.SetSession(result.employeeId, result.roleId);

                        IReceptionistRepository receptionistRepo = new ReceptionistRepository(connectionString);

                        IReceptionistServices receptionistService = new ReceptionistServices(receptionistRepo);

                        ReceptionistDashboard menu = new ReceptionistDashboard(receptionistService);

                        Console.Clear();
                        await menu.ShowMenu();

                        LoggedInContext.Clear();
                        Console.Clear();
                        continue; // back to login
                    }

                    if (result.roleId == 2)
                    {
                        LoggedInContext.SetSession(
                            result.employeeId,
                            result.roleId,
                            result.doctorId
                        );

                        IDoctorRepository doctorRepo = new DoctorRepository(connectionString);

                        IDoctorServices doctorService = new DoctorServices(doctorRepo);

                        DoctorDashboard menu =
                            new DoctorDashboard(doctorService);

                        Console.Clear();
                        await menu.ShowMenu();

                        LoggedInContext.Clear();
                        Console.Clear();
                        continue; // back to login
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurred: {ex.Message}");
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
