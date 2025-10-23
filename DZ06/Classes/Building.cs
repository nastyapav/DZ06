using System;
namespace DZ06.Classes;
public partial class Building
{
    private static int _lastBuildingNumber = 1000;
    private int _buildingNumber;
    private double _height;         
    private int _floors;           
    private int _apartments;        
    private int _entrances;         
    public Building(double height, int floors, int apartments, int entrances)
    {
        _buildingNumber = GenerateNextBuildingNumber(); 
        _height = height;
        _floors = floors;
        _apartments = apartments;
        _entrances = entrances;
    }

}