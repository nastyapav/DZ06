using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("Роддом:\n");
        Patient p1 = new Patient("Анна Петрова", 28, 39);
        Patient p2 = new Patient("Мария Сидорова", 32, 36);
        Doctor doc = new Doctor("Доктор Иванова", 10, "Родовое", "Акушер");
        Nurse nurse = new Nurse("Медсестра Ольга", 5, "Палата 3", true);
        p1.Поступить();
        p1.НачатьРоды();
        doc.ПоказатьИнфо();
        doc.Работать();
        doc.ВыполнятьОбязанности();
        doc.ПринятьРоды(p1);
        nurse.ПоказатьИнфо();
        nurse.Работать();
        nurse.ВыполнятьОбязанности();
        nurse.Наблюдать(p2);
        nurse.ИскупатьРебёнка();
        p1.Выписаться();
        Console.WriteLine("\nКонец программы");
    }
}