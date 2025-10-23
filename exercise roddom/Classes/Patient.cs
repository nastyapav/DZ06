using System;
public class Patient
{
    private string name;
    private int age;
    private int weeks;
    private bool inLabor;
    public string Name
    {
        get { return name; }
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("Имя не может быть пустым.");
            name = value;
        }
    }
    public int Age
    {
        get { return age; }
        set
        {
            if (value <= 0 || value >= 120)
                throw new ArgumentException("Некорректный возраст.");
            age = value;
        }
    }
    public int Weeks
    {
        get { return weeks; }
        set
        {
            if (value < 0 || value > 42)
                throw new ArgumentException("Срок беременности должен быть от 0 до 42 недель.");
            weeks = value;
        }
    }
    public bool InLabor
    {
        get { return inLabor; }
        set { inLabor = value; }
    }
    public Patient() { }
    public Patient(string name, int age, int weeks)
    {
        Name = name;
        Age = age;
        Weeks = weeks;
        InLabor = weeks >= 37;
    }
    public void Поступить()
    {
        Console.WriteLine(Name + " поступила в роддом.");
    }
    public void НачатьРоды()
    {
        InLabor = true;
        Console.WriteLine(Name + " начала роды!");
    }
    public void Родить()
    {
        if (InLabor)
        {
            Console.WriteLine(Name + " родила здорового ребёнка! Поздравляем!");
            InLabor = false;
        }
        else
        {
            Console.WriteLine(Name + " ещё не в родах.");
        }
    }
    public void Выписаться()
    {
        Console.WriteLine(Name + " выписана из роддома.");
    }
    public void ПоказатьИнфо()
    {
        Console.WriteLine("Пациентка: " + Name + ", Возраст: " + Age + ", Недель: " + Weeks + ", В родах: " + InLabor);
    }
    public void ОбновитьСрок(int новые_недели)
    {
        if (новые_недели >= 0 && новые_недели <= 42)
        {
            Weeks = новые_недели;
            InLabor = новые_недели >= 37;
            Console.WriteLine(Name + ": срок обновлён до " + новые_недели + " недель.");
        }
        else
        {
            Console.WriteLine("Некорректный срок беременности.");
        }
    }
}