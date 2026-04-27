using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Services
{
    public  class AuthService
    {
        // creating the method which return the status 
        public static bool LoginForm()
        {
            Console.WriteLine(" Welcome to The Employee management System ");
            bool status = false;
            int attempts = 3;
            // it will give  3 attempts to do  
            while (attempts > 0)
            {
                Console.Write(" Enter the User Name :");
                string name = Console.ReadLine().Trim();
                Console.Write(" Enter the password :");
                string password = Console.ReadLine().Trim();

                bool result = ValidateUser(name, password);
                if (result)
                {
                    Console.WriteLine($"\n Login Successful! Welcome {name} ");
                    status = true;
                    return status;
                    
                }
                attempts--;
                Console.WriteLine($" Invalid Credintial \n Attempts Left {attempts}");
            }
            Console.WriteLine("Account Locked!");
            return status;

        }

        public static bool ValidateUser(string name, string password)
        {
            if (name.ToLower() == "admin" && password == "1234")
            {
                return true;
            }

            else if (name.ToLower() == "user" && password == "pass")
            {
                return true;
            }

            else
            {
                return false;
            }


        }
    }
    }


