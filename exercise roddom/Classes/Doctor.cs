using System;
public class Doctor : MedicalStaff
{
    private string specialty;
    public string Specialty
    {
        get { return specialty; }
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("Специальность не может быть пустой.");
            specialty = value;
        }
    }
    public Doctor()
    {
        Name = "Неизвестный врач";
        Experience = 0;
        Department = "Общее";
        Specialty = "Общая практика";
    }
    public Doctor(string name, int exp, string dept, string spec)
    {
        Name = name;
        Experience = exp;
        Department = dept;
        Specialty = spec;
    }
    public override void ВыполнятьОбязанности()
    {
        Console.WriteLine(Name + " осматривает пациентку как " + Specialty + ".");
    }
    public override void Работать()
    {
        Console.WriteLine(Name + " (врач-" + Specialty + ") работает в '" + Department + "'.");
    }
    public void ПринятьРоды(Patient patient)
    {
        if (patient.InLabor)
        {
            Console.WriteLine(Name + " принимает роды у " + patient.Name + ".");
            patient.Родить();
        }
        else
        {
            Console.WriteLine(Name + " говорит: '" + patient.Name + " ещё не в родах.'");
        }
    }
    public void ВыписатьЛекарство(string лекарство)
    {
        Console.WriteLine(Name + " выписал(а): " + лекарство + ".");
    }
    public void Проконсультировать(Patient patient)
    {
        Console.WriteLine(Name + " консультирует " + patient.Name + ".");
    }
}