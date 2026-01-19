using System.Runtime.CompilerServices;

string card_no = "1234-5678";
string pin_no = "123456";
decimal balance = 0;
int loginFail = 0;

while (true)
{
    Title("Maybank");
    Console.Write("Card No: ");
    string card_input = Console.ReadLine();

    if (card_input != card_no)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Incorrect Card Number!");
        Console.ResetColor();
        continue;
    }

    Console.Clear();
    Title("Maybank");
    Console.WriteLine($"Card No: {card_input}");
    Console.Write("Pin  No: ");
    string pin_input = Console.ReadLine();

    if (pin_input != pin_no)
    {

        if (loginFail == 3)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Account Haven Been Banned!");
            Console.ResetColor();
            continue;
        }
        else
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Incorrect Pin Number!");
            Console.ResetColor();
            loginFail = loginFail + 1;
            continue;
        }

    }
    else
    {

        if (loginFail == 3)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Account Have Been Banned!");
            Console.WriteLine("Please Proceed To The Nearest Bank Branch To Initiate The Process Of Unlocking Your Account!");
            Console.ResetColor();
            continue;
        }
        else
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Login Successfully!");
            Console.ResetColor();
        }
    }

    while (true)
    {
        Title("Maybank");
        Console.WriteLine("1. Check Balance");
        Console.WriteLine("2. Deposit Funds");
        Console.WriteLine("3. Withdraw Funds");
        Console.WriteLine("4. Change PIN");
        Console.WriteLine("5. Logout");
        Console.WriteLine("6. Exit");

        Console.Write("\nEnter Your Option : ");
        string option = Console.ReadLine();
        Console.Clear();

        if (option == "1")
        {
            Console.WriteLine($"Your Current Balance : {balance.ToString("C")}");
            Console.WriteLine("\nPress Any Key To Go Back Menu . . .");
            Console.ReadKey();
            Console.Clear();
        }
        else if (option == "2")
        {
            while (true)
            {
                Title("Deposit");
                Console.WriteLine("1. Enter Amount");
                Console.WriteLine("2. Back");
                Console.Write("Enter Your Option : ");
                string menu = Console.ReadLine();
                Console.Clear();
                if (menu == "1")
                {
                    try
                    {

                        while (true)
                        {

                            Title("Deposit");
                            Console.Write("Enter Your Deposit Amount : ");
                            decimal num = Convert.ToDecimal(Console.ReadLine());
                            if (num >= 20)
                            {
                                balance += num;
                                Console.Clear();
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine("Deposit Succefully!");
                                Console.ResetColor();
                                break;
                            }
                            else
                            {
                                Console.Clear();
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Deposit Amount Must Greater Than Or At Least RM 20.00 !");
                                Console.ResetColor();
                                break;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(ex.Message);
                        Console.ResetColor();
                        continue;
                    }
                    break;
                }
                else if (menu == "2")
                {
                    break;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid Option!");
                    Console.ResetColor();
                    continue;
                }
            }
        }

        else if (option == "3")
        {
            while (true)
            {

                Title("Withdraw");
                Console.WriteLine("1. Enter Amount");
                Console.WriteLine("2. Back");
                Console.Write("Enter Your Option : ");
                string menu = Console.ReadLine();
                Console.Clear();

                if (menu == "1")
                {
                    try
                    {

                        while (true)
                        {
                            Title("Withdraw");
                            Console.WriteLine($"Your Current Balance : {balance.ToString("C")}");
                            Console.Write("\nEnter Your Withdraw Amount : ");
                            decimal num = Convert.ToDecimal(Console.ReadLine());

                            decimal checkBalance = balance - num;
                            if (checkBalance >= 20)
                            {
                                balance -= num;
                                Console.Clear();
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine("Withdraw Succefully!");
                                Console.ResetColor();
                                break;
                            }
                            else
                            {
                                Console.Clear();
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Account Balance Must Have Min RM 20.00 !");
                                Console.ResetColor();
                                break;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(ex.Message);
                        Console.ResetColor();
                        continue;
                    }
                    break;
                }
                else if (menu == "2")
                {
                    break;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid Option!");
                    Console.ResetColor();
                    continue;
                }
            }
        }

    

        else if (option == "4")
        {
            bool checkSuccess = false;
            while (true)
            {
                Title("Change Pin");
                Console.Write("Enter Your Old Pin : ");
                string oldPin = Console.ReadLine();

                if (pin_no == oldPin)
                {
                    Console.Clear();
                    while (true)
                    {
                        Title("Change Pin");
                        Console.WriteLine("1. Change Pin");
                        Console.WriteLine("2. Back");
                        Console.Write("\nEnter Your Option : ");
                        string menu2 = Console.ReadLine();
                        bool checkPin = false;

                        if (menu2 == "1")
                        {
                            Console.Clear();
                            while (true)
                            {
                                Title("Change Pin");
                                Console.Write("\nEnter Your New Pin : ");
                                string newPass = Console.ReadLine();

                                if (newPass.Length == 6)
                                {
                                    Console.Write("\nComfirm Your New Pin : ");
                                    string comfirmPAss = Console.ReadLine();

                                    if (newPass == comfirmPAss)
                                    {
                                        pin_no = newPass;
                                        Console.Clear();
                                        Console.ForegroundColor = ConsoleColor.Green;
                                        Console.WriteLine("Pin Changed Succesfully!");
                                        Console.ResetColor();
                                        checkPin = true;
                                        checkSuccess = true;
                                        break;
                                    }
                                    else
                                    {
                                        Console.Clear();
                                        Console.ForegroundColor = ConsoleColor.Red;
                                        Console.WriteLine("Please Match Your New Pin With Comfirm Pin!");
                                        Console.ResetColor();
                                        continue;
                                    }
                                }
                                else
                                {
                                    Console.Clear();
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("PIN Number Must Be Only 6 Numbers!");
                                    Console.ResetColor();
                                    break;
                                }
                            }
                            if (checkPin)
                            {
                                break;
                            }
                        }
                        else if (menu2 == "2")
                        {
                            Console.Clear();
                            break;
                        }
                        else
                        {
                            Console.Clear();
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Invalid Option!");
                            Console.ResetColor();
                            continue;
                        }
                    }
                    break;
                }
                else
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Incorrect Old Pin!");
                    Console.ResetColor();
                    break;
                }

            }
            if (checkSuccess)
            {
                break;
            }
        }

        else if (option == "5")
        {
            Console.Clear();
            break;
        }

        else if (option == "6")
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Thank You For Choosing Us. Have a Nice Day!");
            Console.ResetColor();
            Environment.Exit(0);
        }

        else
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Invalid Option!");
            Console.ResetColor();
            continue;

        }

    }

    void Title(string text)
    {
        if(text == "Change Pin")
        {
            Console.WriteLine("=========================");
            Console.WriteLine($"       Change Pin       ");
            Console.WriteLine("=========================");
        }
        else if(text =="Maybank")
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("=========================");
            Console.WriteLine($"         Maybank        ");
            Console.WriteLine("=========================");
        }
        else
        {
           
            Console.WriteLine("=========================");
            Console.WriteLine($"         {text}         ");
            Console.WriteLine("=========================");
        }

        Console.ResetColor();
    }
}
