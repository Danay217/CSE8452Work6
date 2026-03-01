// Интерфейс стратегии
public interface IPaymentStrategy
{
    void Pay(double amount);
}

//Стратегии оплаты

// Оплата банковской картой
public class CreditCardPayment : IPaymentStrategy
{
    public void Pay(double amount)
    {
        Console.WriteLine($"Оплата {amount}₸ банковской картой выполнена.");
    }
}

// Оплата через PayPal
public class PayPalPayment : IPaymentStrategy
{
    public void Pay(double amount)
    {
        Console.WriteLine($"Оплата {amount}₸ через PayPal выполнена.");
    }
}

// Оплата криптовалютой
public class CryptoPayment : IPaymentStrategy
{
    public void Pay(double amount)
    {
        Console.WriteLine($"Оплата {amount}₸ криптовалютой выполнена.");
    }
}

// Контекст
public class PaymentContext
{
    private IPaymentStrategy _strategy;

    // установка стратегии
    public void SetStrategy(IPaymentStrategy strategy)
    {
        _strategy = strategy;
    }

    // выполнение оплаты
    public void ExecutePayment(double amount)
    {
        if (_strategy == null)
        {
            Console.WriteLine("Способ оплаты не выбран!");
            return;
        }

        _strategy.Pay(amount);
    }
}

// Клиент
class Program
{
    static void Main()
    {
        PaymentContext context = new PaymentContext();
        Console.WriteLine("Выберите способ оплаты:");
        Console.WriteLine("1 - Банковская карта");
        Console.WriteLine("2 - PayPal");
        Console.WriteLine("3 - Криптовалюта");
        int choice = int.Parse(Console.ReadLine());
        switch (choice)
        {
            case 1:
                context.SetStrategy(new CreditCardPayment());
                break;

            case 2:
                context.SetStrategy(new PayPalPayment());
                break;

            case 3:
                context.SetStrategy(new CryptoPayment());
                break;

            default:
                Console.WriteLine("Неверный выбор");
                return;
        }
        context.ExecutePayment(10000);
    }
}
// 2 задание

// Интерфейс наблюдателя 
public interface IObserver
{
    void Update(string currency, double rate);
}
// Интерфейс субъекта 
public interface ISubject
{
    void Attach(IObserver observer);
    void Detach(IObserver observer);
    void Notify();
}

// Субъект (Биржа валют) 
public class CurrencyExchange : ISubject
{
    private List<IObserver> observers = new List<IObserver>();
    private string currency;
    private double rate;
    // изменение курса
    public void SetRate(string currency, double rate)
    {
        this.currency = currency;
        this.rate = rate;
        Notify();
    }
    public void Attach(IObserver observer)
    {
        observers.Add(observer);
    }
    public void Detach(IObserver observer)
    {
        observers.Remove(observer);
    }
    public void Notify()
    {
        foreach (var observer in observers)
        {
            observer.Update(currency, rate);
        }
    }
}

// Наблюдатели 

// Пользователь
public class UserObserver : IObserver
{
    public void Update(string currency, double rate)
    {
        Console.WriteLine($"Пользователь получил новый курс {currency}: {rate}");
    }
}

// Банк
public class BankObserver : IObserver
{
    public void Update(string currency, double rate)
    {
        Console.WriteLine($"Банк обновил курс {currency}: {rate}");
    }
}

// Инвестор
public class InvestorObserver : IObserver
{
    public void Update(string currency, double rate)
    {
        Console.WriteLine($"Инвестор анализирует курс {currency}: {rate}");
    }
}

// Клиент 
class Main
{
    static void Main()
    {
        CurrencyExchange exchange = new CurrencyExchange();

        IObserver user = new UserObserver();
        IObserver bank = new BankObserver();
        IObserver investor = new InvestorObserver();

        // подписка
        exchange.Attach(user);
        exchange.Attach(bank);
        exchange.Attach(investor);

        Console.WriteLine("Изменение курса USD:");
        exchange.SetRate("USD", 495.5);

        Console.WriteLine("\nУдаляем банк из подписчиков...");
        exchange.Detach(bank);

        Console.WriteLine("\nИзменение курса EUR:");
        exchange.SetRate("EUR", 530.2);
    }
}