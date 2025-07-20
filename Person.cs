using System;

public class Person
{
	protected int _id;
	private string _name;
	private string _email;
	private string _phone;
	private string _fatherName;
	private string _gender;
	private string _birthday;
	private string _password;
	public Perosn(): this(null, null,null,null,null,null,null,null)
	public Person(int? id, string name, string email,string password, string phone, string fname, string gender, string birthday)
	{
		this._id = id ?? 0;
		this._name = name;
		this._email = email;
		this._password = password;
		this._phone = phone;
		this._fatherName = fname;
		this._gender = gender;
		this._birthday = birthday;
	}

	public int Id {
		get { return _id; }//id will remain readonly because it can only be set once and in the constructor
    }//End of Id property
	public string Name
	{
		get { return _name; }
		set { _name = value; }//Can only be changed once and by admin permission only
    }//End of Name property

	public string Email
	{
		get { return _emaol; }//Email will remain readonly because the user can only use one email
    }//End of Email property

	public string Phone
	{
		get { return _phone; }
		set { _phone = value; }
	}//End of Phone property

	public string FatherName
	{
		get { retrun _fatherName; }
		set { _fatherName = value; }
	}//End of FatherName property

	public string Password
	{ 	get { return _password; }
		set { _password = value; }
    }//End of Password property
	public string Gender
	{ 
		get { return _gender; }//Gender cannot be changed once set🤪🤪🤪, so it is readonly
    }//End of gender property
	public string Birthday
	{
		get { return _birthday; }//Birthday cannot be changed once set, so it is readonly
    }
}//End of Person class
