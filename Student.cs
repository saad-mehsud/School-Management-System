using System;

public class Student : Person
{
	private string? _class;
	private Subject[] _subjects;
	private int _subCounter;
	//public Student() : this(null, null) { }

	public Student(int? id, string? name, string? email, string? pass, string? fname, string? gender,string clas): base(id, name, email, pass, fname, gender)
	{
		
        this._class = clas;
		this._subjects = new Subject[8];
		_subCounter = 0;
	}
	
    public string? Class
	{
		get { return this._class; }
		set { this._class = value; }
    }

    public new void displayData()
	{
		base.displayData();
		Console.WriteLine("Class: {0}", this._class);
    }
	public void setSubject(Subject subject)
	{
		if(_subCounter< this._subjects.Length)
		{
			this._subjects[this._subCounter] = subject;
			this._subCounter++;
		}
		else
		{
			Console.WriteLine("Maximum Number Of Subjects Selected");
		}//End of Else
	}//End of setSubject
	public Subject getSubject(string name)
	{
		foreach(Subject s in this._subjects)
		{
			if(s != null && string.Equals(s.getName(),name))
			{
				return s;
			}
		}
		return null;
	}
}//End of student class