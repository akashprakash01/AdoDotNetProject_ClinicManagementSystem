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
        public static bool IsValidPhoneNumber(string _phoneNumber)
        {
            //checking if the user input is empty
            if (string.IsNullOrEmpty(_phoneNumber))
            {
                return false;
            }
            else
            {
                //if the user input is not empty, then checking the input satisfies the given validation regex
                return Regex.IsMatch(_phoneNumber, @"^[+]{1}(?:[0-9\-\(\)\/\.]\s?){6, 15}[0-9]{1}$");
            }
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

        //common validator for address.medicine-frequency,dosage,duration, instruction,symptoms,diagnosis,advice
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
    }
}
