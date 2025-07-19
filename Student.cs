using System;

class Student
{
    private string _name;
    private string _email;
    private string _password;
    private int _id;
    private string _fatherName;
    private string _class;
    private char _gender;
    private string _birthDate;
    private string[] _subjects;
    private int _totalSubjects;

    public Student() :
        this(null, null, null, null, null, null,null)
    { }//End of Constructor
    public Student(string name, string email, string password, int? id, string fatherName, string className,string dateOfBirth)
    {
        this._name = name;
        this._email = email;
        this._password = password;
        this._id = id ?? 0 ;
        this._fatherName = fatherName;
        this._class = className;
        this._birthDate = dateOfBirth;

    }//End of parameterized Constructor
    public void DisplayStudentInfo()
    {
        Console.WriteLine("Name: " + _name);
        Console.WriteLine("Email: " + _email);
        Console.WriteLine("ID: " + _id);
        Console.WriteLine("Father's Name: " + _fatherName);
        Console.WriteLine("Class: " + _class);
    }//End of student info display method
    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }
    public int Id
    {
        get { return _id; }
        set { _id = value; }
    }
}//End of class Student