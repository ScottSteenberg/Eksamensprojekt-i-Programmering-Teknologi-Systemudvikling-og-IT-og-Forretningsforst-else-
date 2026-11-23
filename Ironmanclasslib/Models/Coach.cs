namespace Ironmanclasslib.Models;

public class Coach
{
    private int _id;
    private string _name;
    private int _age;
    private string _locationArea;

    public Coach(int id, string name, int age, string locationArea)
    {
        _id = id;
        _name = name;
        _age = age;
        _locationArea = locationArea;
    }

    public int Id { 
        get { return _id; } 
        set { _id = value; } 
    }

    public string Name { 
        get { return _name; } 
        set { _name = value; } 
    }

    public int Age { 
        get { return _age; } 
        set { _age = value; } 
    }

    public string LocationArea { 
        get { return _locationArea; } 
        set { _locationArea = value; } 
    }
    
}