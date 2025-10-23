using System;
public class Nurse : MedicalStaff
{
    private bool hasPedTraining;
    public bool HasPedTraining
    {
        get { return hasPedTraining; }
        set { hasPedTraining = value; }
    }
    public Nurse()
    {
        Name = "Неизвестная медсестра";
        Experience = 0;
        Department = "Палата";
        HasPedTraining = false;
    }
    public Nurse(string name, int exp, string dept, bool ped)
    {
        Name = name;
        Experience = exp;
        Department = dept;
        HasPedTraining = ped;
    }
    public override void ВыполнятьОбязанности()
    {
        Console.WriteLine(Name + " ухаживает за пациентками и новорождёнными.");
    }
    public override void Работать()
    {
        string extra = HasPedTraining ? " (с пед. подготовкой)" : string.Empty;
        Console.WriteLine(Name + extra + " работает в '" + Department + "'.");
    }
    public void Наблюдать(Patient patient)
    {
        Console.WriteLine(Name + " наблюдает за " + patient.Name + ".");
    }
    public void ИскупатьРебёнка()
    {
        if (HasPedTraining)
            Console.WriteLine(Name + " купает новорождённого.");
        else
            Console.WriteLine(Name + " не может купать ребёнка без подготовки.");
    }
    public void ПодготовитьПалату()
    {
        Console.WriteLine(Name + " готовит палату.");
    }
}
