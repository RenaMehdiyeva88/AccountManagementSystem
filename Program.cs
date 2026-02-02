using System.ComponentModel.Design;

namespace AccountManagementSystem
{

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                int choice = 0;
                do
                {
                    Menu();
                    Console.WriteLine("Enter your choice: ");
                    choice = Convert.ToInt32(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            CreateAccount();
                            break;
                        case 2:
                            ViewAccount();
                            break;
                        case 3:
                            DepositMoney();
                            break;
                        case 4:
                            WithdrawMoney();
                            break;
                        case 5:
                            Console.WriteLine("Exiting...");
                            break;
                        default:
                            Console.WriteLine("Invalid choice. Please try again.");
                            break;
                    }
                } while (choice != 5);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
            }
        }

        public static void Menu()
        {
            Console.WriteLine("1. Create Account");
            Console.WriteLine("2. View Account");
            Console.WriteLine("3. Deposit Money");
            Console.WriteLine("4. Withdraw Money");
            Console.WriteLine("5. Exit");
        }

        public static void CreateAccount()
        {
            Console.WriteLine("Enter account holder name: ");
            string accountHolderName = Console.ReadLine();

            string accountNumber = new Random().Next(10, 15).ToString();
            var files = Directory.GetFiles("C:\\PB501Files\\Accounts");
            foreach (var file in files)
            {
                var existingAccountNumber = Path.GetFileNameWithoutExtension(file).Split('_')[1];
                if (existingAccountNumber == accountNumber)
                {

                    throw new AccountException("Account Number already exists. Please try again.", Environment.StackTrace);
                    accountNumber = new Random().Next(100000, 999999).ToString();
                }
            }
            Console.WriteLine($"Account Number: {accountNumber}");
            var filePath = "C:\\PB501Files\\Accounts";
            var fileName = $"account_{accountNumber}.txt";
            var fullPath = Path.Combine(filePath, fileName);
            File.Create(fullPath).Close();
            Console.WriteLine("Account created successfully!");
        }

        public static void ViewAccount()
        {
            Console.WriteLine("Enter account number: ");
            string accountNumber = Console.ReadLine();
            var filePath = "C:\\PB501Files\\Accounts";
            var fileName = $"account_{accountNumber}.txt";
            var fullPath = Path.Combine(filePath, fileName);

            if (File.Exists(fullPath))
            {
                var list = File.ReadAllLines(fullPath);
                decimal balance = 0;
                Console.WriteLine($"Account: {accountNumber}");

                foreach (var line in list)
                {
                    Console.WriteLine(line);
                    if (line.StartsWith("Deposited: "))
                    {
                        var depositAmount = decimal.Parse(line.Substring(11));
                        balance += depositAmount;
                    }
                    else if (line.StartsWith("Withdrawn: "))
                    {
                        var withdrawalAmount = decimal.Parse(line.Substring(11));
                        balance -= withdrawalAmount;
                    }
                }

                Console.WriteLine($"Current Balance: {balance}");
            }
            else
            {
                Console.WriteLine("Account Not Found!");
            }
        }

        public static string GenerateUniqueAccountNumber()
        {
            string accountNumber;
            bool accountExists;

            do
            {
                accountNumber = new Random().Next(100000, 999999).ToString();
                var files = Directory.GetFiles("C:\\PB501Files\\Accounts");
                accountExists = false;

                foreach (var file in files)
                {
                    var existingAccountNumber = Path.GetFileNameWithoutExtension(file).Split('_')[1];
                    if (existingAccountNumber == accountNumber)
                    {
                        accountExists = true;
                        break;
                    }
                }
            } while (accountExists);

            return accountNumber;
        }

        public static void DepositMoney()
        {
            try
            {
                Console.WriteLine("Enter account number: ");
                string accountNumber = Console.ReadLine();
                Console.WriteLine("Enter amount to deposit: ");
                decimal amount = Convert.ToDecimal(Console.ReadLine());

                var filePath = "C:\\PB501Files\\Accounts";
                var fileName = $"account_{accountNumber}.txt";
                var fullPath = Path.Combine(filePath, fileName);

                if (File.Exists(fullPath))
                {

                    File.AppendAllText(fullPath, $"Deposited: {amount}\n");
                    Console.WriteLine("Amount Deposited Successfully!");
                }
                else
                {
                    throw new FileNotFoundException();
                }
            }
            catch (Exception ex)
            {
                throw;

            }
            finally
            {
                Console.WriteLine("DepositMoney Operation Completed.");

            }
        }

        public static void WithdrawMoney()
        {
            decimal balance = 0;
            Console.WriteLine("Enter account number: ");
            string accountNumber = Console.ReadLine();
            Console.WriteLine("Enter amount to withdraw: ");
            decimal amount = Convert.ToDecimal(Console.ReadLine());
            var filePath = "C:\\PB501Files\\Accounts";
            var fileName = $"account_{accountNumber}.txt";
            var fullPath = Path.Combine(filePath, fileName);

            if (File.Exists(fullPath))
            {
                var list = File.ReadAllLines(fullPath);
                float totalDeposits = 0;
                float totalWithdrawals = 0;
                foreach (var line in list)
                {
                    if (line.StartsWith("Deposited: "))
                    {
                        var depositAmount = line.Substring(11);
                        totalDeposits += float.Parse(depositAmount);
                    }
                    else if (line.StartsWith("Withdraw: "))
                    {
                        var withdrawalAmount = line.Substring(11);
                        totalWithdrawals += float.Parse(withdrawalAmount);
                    }
                }
                balance = (decimal)(totalDeposits - totalWithdrawals);
                if (balance >= amount)
                {
                    var netBalance = balance - amount;
                    File.AppendAllText(fullPath, $"Withdrawn: {amount}\n");
                    Console.WriteLine("Amount Withdrawn Successfully!");
                    Console.WriteLine("Available Balance: " + netBalance);
                    return;
                }
                else
                {
                    Console.WriteLine("Insufficient Balance!");
                    return;
                }
            }
            else
            {
                Console.WriteLine("Account Not Found!");
            }

        }
    }
}

