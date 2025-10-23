using System;
namespace DZ06.Classes
{
    public partial class Building
    {
        // Статический метод для генерации следующего номера здания
        private static int GenerateNextBuildingNumber()
        {
            return ++_lastBuildingNumber;
        }
        //Геттеры
        public int GetBuildingNumber()
        {
            return _buildingNumber;
        }
        public double GetHeight()
        {
            return _height;
        }
        public int GetFloors()
        {
            return _floors;
        }
        public int GetApartments()
        {
            return _apartments;
        }
        public int GetEntrances()
        {
            return _entrances;
        }
        //Сеттеры
        public void SetHeight(double height)
        {
            _height = height;
        }
        public void SetFloors(int floors)
        {
            _floors = floors;
        }
        public void SetApartments(int apartments)
        {
            _apartments = apartments;
        }
        public void SetEntrances(int entrances)
        {
            _entrances = entrances;
        }
        //Методы вычисления
        public double GetFloorHeight()
        {
            if (_floors <= 0)
            {
                return 0;
            }
            return _height / _floors;
        }
        public int GetApartmentsPerEntrance()
        {
            if (_entrances <= 0)
            {
                return 0;
            }
            return _apartments / _entrances;
        }
        public int GetApartmentsPerFloor()
        {
            int totalFloors = _floors * _entrances;
            if (totalFloors <= 0)
            {
                return 0;
            }
            return _apartments / totalFloors;
        }
        //Вывод информации
        public override string ToString()
        {
            return $"Здание №{_buildingNumber}: " +
                   $"высота = {_height} м, " +
                   $"этажей = {_floors}, " +
                   $"квартир = {_apartments}, " +
                   $"подъездов = {_entrances}\n" +
                   $"  → Высота этажа: {GetFloorHeight():F2} м\n" +
                   $"  → Квартир в подъезде: {GetApartmentsPerEntrance()}\n" +
                   $"  → Квартир на этаже: {GetApartmentsPerFloor()}";
        }
    }
}