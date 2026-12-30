
using queiz.DATA;
using queiz.Domain.Dtos;
using queiz.Domain.Entities;
using queiz.Repositories.Interface_contract;
using queiz.Repositories.Repositori_Implement;
using queiz.Services.Interface;
using queiz.Services.service;

class Program
{
    static void Main(string[] args)
    {

        string connectionString = "Data Source=.\\HOSEINABASIAN;database=BankingTransaction;Integrated Security = True; Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Application Name = \"SQL Server Management Studio\"; Command Timeout = 0";


        SqlConnectionFactory factory = new SqlConnectionFactory(connectionString);
            


 

        // Repositories
        ICardRepository cardRepository =
            new CardRepository(factory);
        var cardService = new CardService(cardRepository);

        ITransactionRepository transactionRepository =
            new TransactionRepository(factory);
        // Seed
        SeedData.Initialize(cardRepository);

        // Services
        IAuthenticationService authenticationService =
            new AuthenticationService(cardRepository);

        ITransferService transferService =
            new TransferService(
                cardRepository,
                transactionRepository,
                authenticationService);

        ITransactionService transactionService =
            new TransactionService(transactionRepository);


        ShowMainMenu(
            authenticationService,
            transferService,
            cardService,
            transactionService);
    }



    static void ShowMainMenu(
        IAuthenticationService authenticationService,
        ITransferService transferService,
         ICardService cardService,

        ITransactionService transactionService)
    {
        bool isRunning = true;

        while (isRunning)
        {
            Console.Clear();

            Console.WriteLine("================================");
            Console.WriteLine("       BANK TRANSFER SYSTEM");
            Console.WriteLine("================================");
            Console.WriteLine("1. Login");
            Console.WriteLine("2. Exit");
            Console.WriteLine("================================");
            Console.Write("Select an option: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Login(
                        authenticationService,
                        transferService,
                        cardService,
                        transactionService);
                    break;

                case "2":
                    isRunning = false;
                    Console.WriteLine("Goodbye!");
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    Console.ReadKey();
                    break;
            }
        }
    }


    static void Login(
    IAuthenticationService authenticationService,
    ITransferService transferService,
    ICardService cardService,
    ITransactionService transactionService)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("========== LOGIN ==========");

            Console.Write("Enter Card Number: ");
            string cardNumber = Console.ReadLine() ?? "";

            Console.Write("Enter Password: ");
            string password = Console.ReadLine() ?? "";

            var result = authenticationService.Authenticate(cardNumber, password);

            Console.WriteLine();
            Console.WriteLine(result.Message);

            if (result.IsSuccess)
            {
                ShowUserMenu(
                    cardNumber,
                    transferService,
                    transactionService,
                    cardService);

                return;
            }

            if (result.ErrorCode == "CARD_BLOCKED" ||
                result.ErrorCode == "CARD_NOT_FOUND")
            {
                Console.ReadKey();
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to try again...");
            Console.ReadKey();
        }
    }



    static void ShowUserMenu(
      string cardNumber,
      ITransferService transferService,
      ITransactionService transactionService,
      ICardService cardService)
    {
        bool isLoggedIn = true;

        while (isLoggedIn)
        {
            Console.Clear();

            Console.WriteLine("================================");
            Console.WriteLine("          USER PANEL");
            Console.WriteLine("================================");
            Console.WriteLine("1. Transfer Money");
            Console.WriteLine("2. View Transaction History");
            Console.WriteLine("3. Show Balance");
            Console.WriteLine("4. Logout");
            Console.WriteLine("================================");
            Console.Write("Select an option: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    TransferMoney(cardNumber, transferService);
                    break;

                case "2":
                    ShowTransactionHistory(cardNumber, transactionService);
                    break;

                case "3":
                    ShowBalance(cardNumber, cardService);
                    break;

                case "4":
                    Logout();
                    isLoggedIn = false;
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private static void ShowBalance(string cardNumber, ICardService cardService)
    {
        var result = cardService.GetCard(cardNumber);

        if (result.IsSuccess && result.Data != null)
        {
            Console.WriteLine($"Current Balance: {result.Data.Balance}");
        }
        else
        {
            Console.WriteLine("Failed to retrieve card details.");
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    static void TransferMoney(
        string sourceCardNumber,
        ITransferService transferService)
    {
        Console.Clear();

        Console.WriteLine("========== MONEY TRANSFER ==========");

        Console.Write("Enter Destination Card Number: ");
        string destinationCardNumber = Console.ReadLine() ?? "";

        Console.Write("Enter Amount: ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal amount))
        {
            Console.WriteLine("Invalid amount.");
            Console.ReadKey();
            return;
        }

        Console.Write("Enter Password: ");
        string password = Console.ReadLine() ?? "";

        var request = new TransferRequestDto
        {
            SourceCardNumber = sourceCardNumber,
            DestinationCardNumber = destinationCardNumber,
            Amount = amount,
            Password = password
        };

        var result = transferService.Transfer(request);

        Console.WriteLine();
        Console.WriteLine(result.Message);

        if (result.IsSuccess && result.Data != null)
        {
            Console.WriteLine($"Transaction ID: {result.Data.TransactionId}");
            Console.WriteLine($"Amount: {result.Data.Amount}");
            Console.WriteLine($"Date: {result.Data.TransactionDate}");
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    static void ShowTransactionHistory(
    string cardNumber,
    ITransactionService transactionService)
    {
        Console.Clear();

        Console.WriteLine("========== TRANSACTION HISTORY ==========");

        var result = transactionService.GetTransactions(cardNumber);

        Console.WriteLine();
        Console.WriteLine(result.Message);

        if (result.IsSuccess && result.Data != null)
        {
            foreach (var transaction in result.Data)
            {
                Console.WriteLine("----------------------------------");
                Console.WriteLine($"Transaction ID: {transaction.TransactionId}");
                Console.WriteLine($"Source Card: {transaction.SourceCardNumber}");
                Console.WriteLine($"Destination Card: {transaction.DestinationCardNumber}");
                Console.WriteLine($"Amount: {transaction.Amount}");
                Console.WriteLine($"Date: {transaction.TransactionDate}");
                Console.WriteLine($"Status: {(transaction.IsSuccessful ? "Successful" : "Failed")}");
            }
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
    static void Logout()
    {
        Console.WriteLine("Logged out successfully.");
        Console.ReadKey();
    }
}
