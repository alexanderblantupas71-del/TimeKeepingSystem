using System;

using static System.Net.Mime.MediaTypeNames;


namespace TimeKeepingSystem
{

    internal class Program
    {
        static void Main(string[] args)
        {


            Class1 userLogin = new Class1();

            int EmployeeNumber = 1;
            int BossNumber = 1;
            string choice = userLogin.Login();

            while (choice != "3")
            {
                int UserInput;

                if (choice == "1")
                {

                    userLogin.AuthenticateEmployee();
                }
                else if (choice == "2")
                {
                    Console.WriteLine("Enter your boss number: ");
                    UserInput = Convert.ToInt16(Console.ReadLine());

                    if (UserInput == BossNumber)
                    {
                        int BossInput;

                        Console.WriteLine("Enter employee number you wanna check: ");
                        BossInput = Convert.ToInt16(Console.ReadLine());

            
                        string TimeIn = userLogin.GetTimeInRecord(BossInput);
                        string TimeOut = userLogin.GetTimeOutRecord(BossInput);

                        if (TimeIn != "")
                        {
                            Console.WriteLine($"The employee {EmployeeNumber} Time in at {TimeIn}");
                            Console.WriteLine($"The employee {EmployeeNumber} Time out at {TimeOut}");
                        }
                        else
                        {
                            Console.WriteLine("Absent");
                        }
                    }
                }
                else
                {
                    break;
                }

                Console.WriteLine("1) Employee Login");
                Console.WriteLine("2) Boss Login");
                Console.WriteLine("3) Exit");
                Console.Write("Choose: ");
                choice = Console.ReadLine() ?? "";
            }

            Console.WriteLine("bye");
        }
    }
}
