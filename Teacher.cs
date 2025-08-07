using System;

public class Teacher : Person
{
    string[] _subjects;
    string[] _classes;
    int _sCount;
    int _cCount;


    public Teacher(int? id, string? name, string? email, string? pass, string? fname, string? gender) : base(id, name, email, pass, fname, gender)
    {
        _subjects = new string[4];
        _classes = new string[4];
        _sCount = 3;
        _cCount = 3;

    }//End of parameterized constructo
    public void setClass(string className)
    {
        if (_cCount < 4)
        {
            _classes[_cCount] = className;
            _cCount--;
        }
        else
        {
            Console.WriteLine("You have already added 4 classes.");
        }
    }

    public string  getClass(int i)
    {
        if (i < 0 || i>3)
        {
            Console.WriteLine("Not In Range.");
            return " ";
        }
        else
        {
            return _classes[i];
        }
    }
    public void setSubject(string subjectName)
    {
        if (_sCount < 4)
        {
            _subjects[_sCount] = subjectName;
            _sCount--;
        }
        else
        {
            Console.WriteLine("You have already added 4 subjects.");
        }
    }
    public string getSubject(int i)
    {
        if (i < 0 || i > 3)
        {
            Console.WriteLine("Not In Range.");
            return " ";
        }
        else
        {
            return _subjects[i];
        }
    }
    public new void displayData()
    {
        base.displayData();
        Console.WriteLine("Following are the subjects {0} {1} teaches ",(base.Gender == "Male" ? "Mr." : "Mrs."), base.Name);
        for (int i = 3; i > _sCount; i--) 
        {
            Console.WriteLine("{0}.{1}",(4-i),_subjects[i]);
        }

        Console.WriteLine("Following are the classes "+(base.Gender == "Male" ? "Mr." : "Mrs.")+ _name+ " teaches \\/");
        
        for (int i = 3; i > _cCount; i--)
        {
            Console.WriteLine("{0}.{1}",(4-i) , _classes[i]);
        }
    }
}//End of class Teacher
