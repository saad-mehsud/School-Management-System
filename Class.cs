using System;

public class Class
{
	Student[] _students;
	Teacher[] _teachers;
	string[] _subjects;
	string _name;
	string _section;
	int _sCounter, _tCounter, _subCounter;
	public Class() : this(" "," ",0)
		{
		}
	public Class(string name, string section, int numberOfSubjects)
	{
		this._name = name;
		this._section = section;
		this._sCounter = 0;
		this._tCounter = 0;
		this._subjects = new string[numberOfSubjects];
		this._students = new Student[50];
		this._teachers = new Teacher[numberOfSubjects];
		this._subCounter = 0;
	}//End of paramterized constructor

	//Properties
	public string Name { get { return _name; } }
	public string Section { get { return _section; } }
	public int SCount { get { return _sCounter; } }
	public int TCount { get { return _tCounter; } }
	public int SubCount { get { return _subCounter; } }
	
	public Student getStudent(int id)
	{
		foreach (Student s in _students)
		{
			if (s != null && s.Id == id)
			{
				return s;
			}//End of if
		}//End of foreach loop
		return null;
	}//End of getStudent

	public void setStudent(Student student)
	{
		if (_sCounter < 50)
		{
			this._students[_sCounter] = student;
			_sCounter++;
		}
		else
		{
			Console.WriteLine("The class can have maximum of 50 students.");
			Console.WriteLine("-------------------------------------------");
		}
	}//End of setStudent
	
	public void setSubject(string subject)
	{
		if (_subCounter < subject.Length)
		{
			this._subjects[this._subCounter] = subject;
			this._subCounter++;
		}
		else
		{
			Console.WriteLine("This class have registered maximum number of subjects.");
			Console.WriteLine("------------------------------------------------------");
		}
	}//End of setSUbject
	
	public string getSubject(int i)
	{
		return i < _subCounter ? _subjects[i] : null;
	}//End of getSubject
	
	public Teacher getTeacher(int id)
	{
		foreach (Teacher t in _teachers)
		{
			if (t != null && t.Id == id)
			{ return t; }
		}//End of foreach
		return null;
	}//End of getTeaher
	
	public void setTeacher(Teacher teacher)
	{
		if (_tCounter < _subjects.Length)
		{
			this._teachers[this._tCounter] = teacher;
			this._tCounter++;
		}//End of if
		else
		{
			Console.WriteLine("Maximum number of teachers reached.");
			Console.WriteLine("-------------------------------------");
		}//End of else
	}//End of setTeacher
	
}//End of class