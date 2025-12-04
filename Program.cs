using System;


namespace MyFirstApp
{
    class Student
    {
        readonly static string  name = "chijioke";
        readonly static int password = 1222;
        static void Main(string[] args)

        {
            static void Login()
            {
                Console.WriteLine("What is your Name:");
                string username = Console.ReadLine()!;// means i know this won't be null
                Console.WriteLine("Enter password:");
                string userpass = Console.ReadLine()!;
                int enterPass = Convert.ToInt16(userpass);
                int[] number = [1, 2, 3];
                if (username == name && enterPass == password && username.Contains('c'))
                {
                    if (number.Contains(0))
                    {
                        Console.WriteLine("login successful " + username);

                    }


                }
                else if (username == name && password != Convert.ToInt16(userpass))
                {
                    Login();

                    // for (int i = 0; i < username.Length; i++)
                    // {
                    //     if (username[i] == 'c')
                    //     {
                    //         Console.WriteLine($"hello i found {username[i]} at {username.IndexOf('c')}");
                    //     }
                    // }


                }
                else
                {
                    Console.WriteLine("wrong password");

                }


            }
            // bool isGoo = true;
            // const int  dob = 1999;
            // double bal = 0.3;
            // int _result =2;
            Login();



        }
    }
}

