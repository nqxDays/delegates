using System;

class CreditCard
{
    public string CardNumber { get; set; }
    public string OwnerName { get; set; }
    public DateTime ExpirationDate { get; set; }
    private string Pin { get; set; }

    public decimal CreditLimit { get; set; }
    public decimal Balance { get; private set; }

    public event Action<decimal> MoneyAdded;
    public event Action<decimal> MoneySpent;
    public event Action<decimal> CreditStarted;
    public event Action<decimal> TargetReached;
    public event Action PinChanged;

    private decimal targetAmount;

    public CreditCard(
        string cardNumber,
        string ownerName,
        DateTime expirationDate,
        string pin,
        decimal creditLimit,
        decimal targetAmount)
    {
        CardNumber = cardNumber;
        OwnerName = ownerName;
        ExpirationDate = expirationDate;
        Pin = pin;
        CreditLimit = creditLimit;
        this.targetAmount = targetAmount;
        Balance = 0;
    }

    public void AddMoney(decimal amount)
    {
        Balance += amount;

        Console.WriteLine($"Поповнення: +{amount} грн");

        MoneyAdded?.Invoke(amount);

        if (Balance >= targetAmount)
            TargetReached?.Invoke(Balance);
    }

    public void SpendMoney(decimal amount)
    {
        if (amount <= Balance)
        {
            Balance -= amount;

            Console.WriteLine($"Витрачено: {amount} грн");

            MoneySpent?.Invoke(amount);
        }
        else
        {
            decimal credit = amount - Balance;

            if (credit <= CreditLimit)
            {
                Balance = 0;

                Console.WriteLine($"Почалося використання кредитних коштів: {credit} грн");

                CreditStarted?.Invoke(credit);
                MoneySpent?.Invoke(amount);
            }
            else
            {
                Console.WriteLine("Недостатньо коштів.");
            }
        }
    }

    public void ChangePin(string oldPin, string newPin)
    {
        if (Pin == oldPin)
        {
            Pin = newPin;

            Console.WriteLine("PIN змінено.");

            PinChanged?.Invoke();
        }
        else
        {
            Console.WriteLine("Неправильний старий PIN.");
        }
    }
}

class Program
{
    static void Main()
    {
        CreditCard card = new CreditCard(
            "1234 5678 9012 3456",
            "Іван Іванов",
            new DateTime(2028, 12, 31),
            "1234",
            10000,
            5000
        );

        card.MoneyAdded += amount =>
            Console.WriteLine($"Подія: рахунок поповнено на {amount} грн");

        card.MoneySpent += amount =>
            Console.WriteLine($"Подія: витрачено {amount} грн");

        card.CreditStarted += amount =>
            Console.WriteLine($"Подія: використано кредитних коштів {amount} грн");

        card.TargetReached += amount =>
            Console.WriteLine($"Подія: досягнуто цільової суми! Баланс: {amount} грн");

        card.PinChanged += () =>
            Console.WriteLine("Подія: PIN успішно змінено");

        card.AddMoney(6000);

        card.SpendMoney(2000);

        card.SpendMoney(6000);

        card.ChangePin("1234", "4321");

        Console.WriteLine($"Поточний баланс: {card.Balance} грн");
    }
}