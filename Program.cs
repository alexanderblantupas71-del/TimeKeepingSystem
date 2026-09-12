namespace TimeKeepingSystem
{
    internal class Program
    {
            static void Main(string[] args)
            {
                int EmployeeNumber = 001;
                int BossNumber = 001;

                string choice = "";

                Console.WriteLine("1) Employee Login");
                Console.WriteLine("2) Boss Login");
                Console.WriteLine("3) Exit");

                Console.Write("Choose: ");
                choice = Console.ReadLine();


                string TimeIn = "";
                string TimeOut = "";

                while (choice != "3")
                {
                    int UserInput;

                    if (choice == "1")
                    {
                        Console.WriteLine("Enter your employee number: ");
                        UserInput = Convert.ToInt16(Console.ReadLine());

                        if (UserInput == EmployeeNumber)
                        {

                            Console.WriteLine("Enter Time In: ");
                            TimeIn = Console.ReadLine();

                            Console.WriteLine("Enter Time Out: ");
                            TimeOut = Console.ReadLine();

                            Console.WriteLine("It is recorded!");

                        }
                        else
                        {
                            Console.WriteLine("Enter a valid employee number");
                        }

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

                            if (TimeIn != "")
                            {
                                Console.WriteLine($"The employee {EmployeeNumber} Time in at {TimeIn}");
                                Console.WriteLine($"The employee {EmployeeNumber} Time in at {TimeOut}");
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
                    choice = Console.ReadLine();

                }

                Console.WriteLine("bye");

            }
        }
    }
