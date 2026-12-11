using System;
using System.Collections;


class Creator
{
    public static Building CreateBuild()
    {
        Building building = new Building();
        buildings.Add(building.GetNumber(), building);
        return building;
    }

    public static Building CreateBuild(double height, int floors,
        int apartments, int entrances)
    {
        Building building = CreateBuild();
        building.SetData(height, floors, apartments, entrances);
        return building;
    }

    public static void DeleteBuild(int number)
    {
        if (buildings.ContainsKey(number))
            buildings.Remove(number);
    }

    private Creator()
    {
        
    }
    private static Hashtable buildings = new Hashtable();
    
}
class Building
{
    // Статическое поле — хранит последний номер здания
    private static int lastNumber = 0;

    // Закрытые поля класса
    private int number;
    private double height;
    private int floors;
    private int apartments;
    private int entrances;

    // Метод увеличения номера здания
    private static int IncreaseNumber()
    {
        lastNumber++;
        return lastNumber;
    }

    // Конструктор класса
    internal Building()
    {
        number = IncreaseNumber();
    }

    // Метод заполнения полей
    public void SetData(double height, int floors,
                        int apartments, int entrances)
    {
        if (height <= 0 || floors <= 0 ||
            apartments <= 0 || entrances <= 0)
        {
            Console.WriteLine("Ошибка: значения должны быть больше нуля!");
            return;
        }

        this.height = height;
        this.floors = floors;
        this.apartments = apartments;
        this.entrances = entrances;
    }

    // Методы получения значений полей
    public int GetNumber()
    {
        return number;
    }

    public double GetHeight()
    {
        return height;
    }

    public int GetFloors()
    {
        return floors;
    }

    public int GetApartments()
    {
        return apartments;
    }

    public int GetEntrances()
    {
        return entrances;
    }

    // Вычисление высоты одного этажа
    public double CalculateFloorHeight()
    {
        return height / floors;
    }

    // Вычисление количества квартир в одном подъезде
    public double CalculateApartmentsPerEntrance()
    {
        return (double)apartments / entrances;
    }

    // Вычисление количества квартир на одном этаже
    public double CalculateApartmentsPerFloor()
    {
        return (double)apartments / floors;
    }

    // Вывод информации о здании
    public void PrintInfo()
    {
        Console.WriteLine("Номер здания: " + GetNumber());
        Console.WriteLine("Высота: " + GetHeight() + " м");
        Console.WriteLine("Количество этажей: " + GetFloors());
        Console.WriteLine("Количество квартир: " + GetApartments());
        Console.WriteLine("Количество подъездов: " + GetEntrances());

        Console.WriteLine("Высота одного этажа: " +
                          CalculateFloorHeight() + " м");

        Console.WriteLine("Квартир в одном подъезде: " +
                          CalculateApartmentsPerEntrance());

        Console.WriteLine("Квартир на одном этаже: " +
                          CalculateApartmentsPerFloor());
    }
}

class Program
{
    static void Main()
    {
        Building building1 = Creator.CreateBuild(30, 10, 100, 4);
        Building building2 = Creator.CreateBuild(45, 15, 180, 6);

        // Вывод информации
        Console.WriteLine("ИНФОРМАЦИЯ О ЗДАНИЯХ");

        Console.WriteLine("\nПервое здание:");
        building1.PrintInfo();
        Creator.DeleteBuild(building1.GetNumber());
        Console.WriteLine("\nВторое здание:");
        building2.PrintInfo();
        Creator.DeleteBuild(building2.GetNumber());
    }
}