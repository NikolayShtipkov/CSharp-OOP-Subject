using System;

namespace Password // Validate password
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string password = Console.ReadLine();
            bool isLengthValid = password.Length > 5;
            bool hasLower = false;
            bool hasUpper = false;
            bool hasDigit = false;
            bool hasSpecial = false;

            if (isLengthValid)
            {
                foreach (char c in password)
                {
                    if (char.IsLower(c))
                    {
                        hasLower = true;
                    }
                    else if (char.IsUpper(c))
                    {
                        hasUpper = true;
                    }
                    else if (char.IsLetterOrDigit(c))
                    {
                        hasDigit = true;
                    }
                    else
                    {
                        hasSpecial = true;
                    }
                }
            }

            bool passwordIsValid = hasLower && hasUpper && hasDigit && hasSpecial;

            if (passwordIsValid) 
            {
                Console.WriteLine("Password accepted!");
            } 
            else
            {
                Console.WriteLine("Password does not adhere to requirements.");
            }
        }
    }
}