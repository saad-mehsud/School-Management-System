using System;

class Student : Person
{

    private string _class;
    private string[] _subjects;
    private int _totalSubjects;
    int count;

    public Student() :
        this(null, null)
    { }//End of Constructor
    public Student(string className, int? tSubjects)
    {
        this._class = className;
        this._totalSubjects = tSubjects ?? 0;
        this._subjects = new string[_totalSubjects];
        count = 0;
    }//End of parameterized Constructor
    public void DisplayStudentInfo()
    {
        Console.WriteLine("Name: " + _name);
        Console.WriteLine("Email: " + _email);
        Console.WriteLine("ID: " + _id);
        Console.WriteLine("Father's Name: " + _fatherName);
        Console.WriteLine("Class: " + _class);
    }//End of student info display method
    public string ClassName
    {
        get { return _class; }
        set { _class = value; }
    }//End  of Class property
    public string[] Subjects
    {
        get { return _sunjects[count]; }
        set
        {
            if(count< _totalSubjects)
            {              
                _subjects[count] = value;
                count++;
            }
            else
            {
                Console.WriteLine("Cannot add more subjects, limit reached.");
            }
        }

    }//End of class Student