using System;

public class Person
{
	protected int? _id;
	protected string? _name;
	protected string? _email;
	protected string? _pass;
	protected string? _fatherName;
	protected string? _gender;
	public Person() : this(null, null, null, null, null, null)
	{ }//End of constructor
	public Person(int? id,string? name,string? email,string? pass,string? fname,string? gender)
	{
		this._id = id;
		this._name = name;
		this._email = email;
		this._pass = pass;
		this._fatherName = fname;
		this._gender = gender;

	}//End of parameterized constructor
	public void displayData()
	{
		Console.WriteLine("Id:{0}", this._id);
        Console.WriteLine("Name:{0}", this._name);
        Console.WriteLine("F.Name:{0}", this._fatherName);
        Console.WriteLine("Email:{0}", this._email);
        Console.WriteLine("Password:{0}", this._pass);
        Console.WriteLine("Gender:{0}", this._gender);
    }

	public int? Id
	{
		get { return this._id; }
		set { this._id = value; }
	}//End of id property
	public string? Name
	{
		get { return this._name; }
		set { this._name = value; }
    }//End of name property
	public string? Email
	{
		get { return this._email; }
		set { this._email = value; }
    }//End of email property
	public string? Pass
	{
		get { return this._pass; }
		set { this._pass = value; }
    }//End of pass property
	public string? fName
	{ 
		get { return this._fatherName; }
		set { this._fatherName = value; }
    }//End of father name property
	public string? Gender
	{
		get { return this._gender; }
	
	}//You are in Pakistan and here there are only two genders

}//End of classe person
