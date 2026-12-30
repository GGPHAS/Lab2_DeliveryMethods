using System.Globalization;
using System.Text;

namespace Lab2_DeliveryMethods;

public class InvalidDeliveryException : Exception
{
    public InvalidDeliveryException() { }

    public InvalidDeliveryException(string message) : base(message) { }

    public InvalidDeliveryException(string message, Exception inner) : base(message, inner) { }
}

public abstract class DeliveryMethod : IComparable<DeliveryMethod>
{
    private string _name = string.Empty;
    private double _ratePerKg;

    public string Name
    {
        get => _name;
        set => _name = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Назва способу доставки не може бути порожньою.")
            : value.Trim();
    }

    public double RatePerKg
    {
        get => _ratePerKg;
        set => _ratePerKg = (!double.IsFinite(value) || value <= 0)
            ? throw new ArgumentOutOfRangeException(nameof(value), "Тариф за кг має бути додатним числом.")
            : value;
    }

    public double ReferenceCost => CalculateCost(1.0);

    protected DeliveryMethod(string name, double ratePerKg)
    {
        Name = name;
        RatePerKg = ratePerKg;
    }

    public abstract double CalculateCost(double weightKg);

    public virtual void PrintInfo()
    {
        Console.WriteLine($"{Name} | Тариф: {RatePerKg:F2} грн/кг | Вартість за 1 кг: {ReferenceCost:F2} грн");
    }

    public int CompareTo(DeliveryMethod? other)
    {
        return other is null ? 1 : ReferenceCost.CompareTo(other.ReferenceCost);
    }

    protected static void ValidateWeight(double weightKg)
    {
        if (!double.IsFinite(weightKg) || weightKg < 0)
        {
            throw new InvalidDeliveryException("Вага посилки не може бути від'ємною.");
        }
    }
}

public class StandardDelivery : DeliveryMethod
{
    public StandardDelivery(string name, double ratePerKg) : base(name, ratePerKg) { }

    public StandardDelivery(string name) : this(name, 45.0) { }

    public override double CalculateCost(double weightKg)
    {
        ValidateWeight(weightKg);
        return weightKg * RatePerKg;
    }

    public override void PrintInfo()
    {
        Console.Write("[Стандартна] ");
        base.PrintInfo();
    }
}

public class ExpressDelivery : DeliveryMethod
{
    private double _speedMultiplier;
    private double _surcharge;

    public double SpeedMultiplier
    {
        get => _speedMultiplier;
        set => _speedMultiplier = (!double.IsFinite(value) || value <= 0)
            ? throw new InvalidDeliveryException("Коефіцієнт швидкості має бути більшим за 0.")
            : value;
    }

    public double Surcharge
    {
        get => _surcharge;
        set => _surcharge = (!double.IsFinite(value) || value < 0)
            ? throw new InvalidDeliveryException("Надбавка не може бути від'ємною.")
            : value;
    }

    public ExpressDelivery(string name, double ratePerKg, double speedMultiplier, double surcharge)
        : base(name, ratePerKg)
    {
        SpeedMultiplier = speedMultiplier;
        Surcharge = surcharge;
    }

    public ExpressDelivery(string name, double ratePerKg)
        : this(name, ratePerKg, 1.5, 60.0)
    {
    }

    public override double CalculateCost(double weightKg)
    {
        ValidateWeight(weightKg);
        return weightKg * RatePerKg * SpeedMultiplier + Surcharge;
    }

    public override void PrintInfo()
    {
        Console.WriteLine($"[Експрес]    {Name} | Тариф: {RatePerKg:F2} грн/кг | Множник: x{SpeedMultiplier:F2} | Надбавка: {Surcharge:F2} грн | За 1 кг: {ReferenceCost:F2} грн");
    }
}

internal class Program
{
    static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        List<DeliveryMethod> methods = new()
        {
            new ExpressDelivery("Нова Пошта Експрес", 55, 1.5, 80),
            new StandardDelivery("Укрпошта Стандарт", 35),
            new StandardDelivery("Meest Стандарт"),
            new ExpressDelivery("Кур'єрська по місту", 40)
        };

        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("\n=== Довідник способів доставки ===");
            Console.WriteLine("1. Додати спосіб доставки");
            Console.WriteLine("2. Розрахувати вартість доставки");
            Console.WriteLine("3. Показати всі способи доставки");
            Console.WriteLine("4. Відсортувати від найдешевшого до найдорожчого");
            Console.WriteLine("0. Вихід");

            int choice = ReadInt("Ваш вибір: ", 0, 4);

            isRunning = choice switch
            {
                1 => HandleAddDeliveryMethod(methods),
                2 => HandleCalculateCost(methods),
                3 => HandleShowAll(methods),
                4 => HandleSort(methods),
                0 => false,
                _ => true
            };
        }

        Console.WriteLine("Роботу завершено.");
    }

    static bool HandleAddDeliveryMethod(List<DeliveryMethod> methods)
    {
        Console.WriteLine("Оберіть тип доставки: 1 – Стандартна, 2 – Експрес");
        int typeChoice = ReadInt("Тип: ", 1, 2);

        Console.Write("Назва способу доставки: ");
        string name = Console.ReadLine() ?? string.Empty;
        double ratePerKg = ReadDouble("Тариф за 1 кг (грн): ");

        try
        {
            DeliveryMethod newMethod;

            if (typeChoice == 1)
            {
                newMethod = new StandardDelivery(name, ratePerKg);
            }
            else
            {
                double multiplier = ReadDouble("Коефіцієнт швидкості (наприклад, 1.5): ");
                double surcharge = ReadDouble("Фіксована надбавка (грн): ");
                newMethod = new ExpressDelivery(name, ratePerKg, multiplier, surcharge);
            }

            methods.Add(newMethod);
            Console.WriteLine("Спосіб доставки успішно додано.");
        }
        catch (InvalidDeliveryException ex)
        {
            Console.WriteLine($"Помилка параметрів доставки: {ex.Message}");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Помилка діапазону: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Помилка аргументу: {ex.Message}");
        }

        return true;
    }

    static bool HandleCalculateCost(List<DeliveryMethod> methods)
    {
        if (methods.Count == 0)
        {
            Console.WriteLine("Довідник порожній. Спочатку додайте спосіб доставки.");
            return true;
        }

        Console.WriteLine("\nДоступні способи доставки:");
        for (int i = 0; i < methods.Count; i++)
        {
            Console.Write($"{i + 1}. ");
            methods[i].PrintInfo();
        }

        int index = ReadInt("Оберіть номер способу: ", 1, methods.Count) - 1;
        double weight = ReadDouble("Введіть вагу посилки (кг): ");

        try
        {
            double cost = methods[index].CalculateCost(weight);
            Console.WriteLine($"Вартість доставки ({methods[index].Name}, {weight:F2} кг): {cost:F2} грн");
        }
        catch (InvalidDeliveryException ex)
        {
            Console.WriteLine($"Помилка ваги: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Непередбачена помилка: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Операцію розрахунку завершено.");
        }

        return true;
    }

    static bool HandleShowAll(List<DeliveryMethod> methods)
    {
        if (methods.Count == 0)
        {
            Console.WriteLine("Список способів доставки порожній.");
            return true;
        }

        Console.WriteLine("\n--- Усі способи доставки ---");
        foreach (DeliveryMethod method in methods)
        {
            method.PrintInfo();
        }

        return true;
    }

    static bool HandleSort(List<DeliveryMethod> methods)
    {
        if (methods.Count == 0)
        {
            Console.WriteLine("Немає даних для сортування.");
            return true;
        }

        methods.Sort();
        Console.WriteLine("\nСпособи доставки відсортовано від найдешевшого до найдорожчого:");
        foreach (DeliveryMethod method in methods)
        {
            method.PrintInfo();
        }

        return true;
    }

    static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            string normalized = (input ?? string.Empty).Trim().Replace(',', '.');

            if (double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                && double.IsFinite(value))
            {
                return value;
            }

            Console.WriteLine("Некоректне значення. Введіть число.");
        }
    }

    static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Некоректне значення. Введіть ціле число від {min} до {max}.");
        }
    }
}