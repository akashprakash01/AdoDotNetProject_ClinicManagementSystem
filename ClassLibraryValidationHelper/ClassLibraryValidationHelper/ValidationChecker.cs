using System.Text.RegularExpressions;

namespace ClassLibraryValidationHelper
{
    public class ValidationChecker
    {
        //Name validation
        public static bool IsValidName(string _name)
        {
            //checking if the user input is empty
            if(string.IsNullOrEmpty(_name))
            {
                return false;
            }
            else
            {
                //if the user input is not empty, then checking the input satisfies the given validation regex
                return Regex.IsMatch(_name, @"^(?! )[A-Za-z]+( [A-Za-z]+)*$");
            }
        }

       
        //phoneNumber validation
        public static bool IsValidPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return false;

            phoneNumber = phoneNumber.Trim();

            //if the user input is not empty, then checking the input satisfies the given validation regex
            return Regex.IsMatch(phoneNumber, @"^\+[0-9]{10,15}$");
        }

        //date  validation-Format(YYYY-MM-DD)
        public static bool IsValidDate(string _dob)
        {
            if(string.IsNullOrEmpty(_dob))
            {
                //checking if the user input is empty
                return false;
            }
            else
            {
                //if the user input is not empty, then checking the input satisfies the given validation regex
                return Regex.IsMatch(_dob, @"^(\d{4})-(0[1-9]|1[0-2]|[1-9])-([1-9]|0[1-9]|[1-2]\d|3[0-1])$");
            }
        }

        //common validator for address.medicine-dosage,duration, instruction,symptoms,diagnosis,advice
        public static bool CommonValidator(string _address)
        {
            if (string.IsNullOrEmpty(_address))
            {
                //checking if the user input is empty
                return false;
            }

            else
            {
                //if the user input is not empty, then checking the input satisfies the given validation regex
                return Regex.IsMatch(_address, @"^(?![ -.&,_'"":?!/])(?!.*[- &_'"":]$)(?!.*[-.#@&,:?!/]{2})[a-zA-Z0-9- .#@&,_'"":.?!/]+$");
            }
        }

        // Frequency validation (e.g., 1-1-1 or 1-1-1-1)
        public static bool IsValidFrequency(string frequency)
        {
            if (string.IsNullOrWhiteSpace(frequency))
                return false;

            return Regex.IsMatch(frequency, @"^\d(-\d){2,3}$");
        }

    }
}
