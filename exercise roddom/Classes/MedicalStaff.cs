using System;
public abstract class MedicalStaff
{
    protected string name;
    protected int experience;
    protected string department;
    public string Name
    {
        get { return name; }
        set
        {
            if (value == null)
                throw new ArgumentNullException("Имя не может быть null.");
            name = value;
        }
    }
    public int Experience
    {
        get { return experience; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Опыт не может быть отрицательным.");
            experience = value;
        }
    }
    public string Department
    {
        get { return department; }
        set
        {
            if (value == null)
                throw new ArgumentNullException("Отделение не может быть null.");
            department = value;
        }
    }
    public abstract void ВыполнятьОбязанности();
    public virtual void Работать()
    {
        Console.WriteLine(Name + " работает в отделении '" + Department + "'.");
    }
    public void Отдыхать()
    {
        Console.WriteLine(Name + " отдыхает.");
    }
    public void ИдтиНаСобрание()
    {
        Console.WriteLine(Name + " идёт на собрание.");
    }
    public void ПоказатьИнфо()
    {
        Console.WriteLine("Сотрудник: " + Name + ", Стаж: " + Experience + " лет, Отделение: " + Department);
    }
}
