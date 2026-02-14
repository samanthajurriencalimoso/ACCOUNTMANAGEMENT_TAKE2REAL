using System;

namespace ACCOUNTMANAGEMENT_TAKE2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("----- ACCOUNT MANAGEMENT SYSTEM -----");
            Console.WriteLine("-------        LOG IN         -------");

            string USERNAME = "SammieCalimoso2006";
            string PASSWORD = "Sammie0205";

            Console.Write("ENTER USERNAME: ");
            string usernameInput = Console.ReadLine();

            Console.Write("ENTER PASSWORD: ");
            string passwordInput = Console.ReadLine();

            if (usernameInput == USERNAME && passwordInput == PASSWORD)
            {
                Console.WriteLine("LOGIN SUCCESSFUL! WELCOME, " + USERNAME.ToUpper() + "!");
            }
            else
            {
                Console.WriteLine("LOGIN FAILED! INVALID USERNAME OR PASSWORD.");
            }

        }
    }
}
