using System;
//logic layer
namespace TimeKeepingSystem
{
    public class Class1
    {
        private string choice = "";
        private int EmployeeNumber = 1;

        private Class2 dataStorage = new Class2();


        public string Login()
        {
            Console.WriteLine("1) Employee Login");
            Console.WriteLine("2) Boss Login");
            Console.WriteLine("3) Exit");

            Console.Write("Choose: ");
            choice = Console.ReadLine() ?? "";

            return choice;
        }

        public void AuthenticateEmployee()
        {
            Console.WriteLine("Enter your employee number: ");
            int UserInput = Convert.ToInt16(Console.ReadLine());

            if (UserInput == EmployeeNumber)
            {
                Console.WriteLine("Enter Time In: ");
                string inputTimeIn = Console.ReadLine() ?? "";

                Console.WriteLine("Enter Time Out: ");
                string inputTimeOut = Console.ReadLine() ?? "";

           
                dataStorage.SaveTimes(inputTimeIn, inputTimeOut);

                Console.WriteLine("It is recorded!");
            }
            else
            {
                Console.WriteLine("Enter a valid employee number");
            }
        }

        public string GetTimeInRecord(int empNum)
        {
            if (empNum == EmployeeNumber)
            {
                return dataStorage.SavedTimeIn;
            }
            return "";
        }

        public string GetTimeOutRecord(int empNum)
        {
            if (empNum == EmployeeNumber)
            {
                return dataStorage.SavedTimeOut;
            }
            return "";
        }
    }
}
