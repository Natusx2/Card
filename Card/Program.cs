using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Enter digits (0-9): ");
            string input = Console.ReadLine();

            int number = int.Parse(input);
            Console.WriteLine("Number: " + number);
        }
        catch (OverflowException)
        {
            Console.WriteLine("Number is out of int range.");
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid input.");
        }

        try
        {
            CreditCard card = new CreditCard(
                "1234567812345678",
                "Ivan Ivanov",
                "123",
                new DateTime(2028, 12, 31)
            );

            Console.WriteLine("Card created successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}

class CreditCard
{
    public string CardNumber { get; }
    public string OwnerName { get; }
    public string CVC { get; }
    public DateTime ExpirationDate { get; }

    public CreditCard(string cardNumber, string ownerName, string cvc, DateTime expirationDate)
    {
        if (string.IsNullOrWhiteSpace(cardNumber) || cardNumber.Length != 16)
            throw new ArgumentException("Invalid card number.");

        if (string.IsNullOrWhiteSpace(ownerName))
            throw new ArgumentException("Invalid owner name.");

        if (cvc.Length != 3)
            throw new ArgumentException("Invalid CVC.");

        if (expirationDate <= DateTime.Now)
            throw new ArgumentException("Card is expired.");

        CardNumber = cardNumber;
        OwnerName = ownerName;
        CVC = cvc;
        ExpirationDate = expirationDate;
    }
}