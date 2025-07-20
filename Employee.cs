using System;

public class Employee:Person
{
	private float _salary;
	private string _status;
	private string _grade;
	private	string _dateOfJoining;
	private string _dateOfLeaving;

	public Employee() :
		this(null, null, null, null, null)
	{ }//End of default constructor
    public Employee(float? salary, int status, string grade, string dateOfJoining, string dateOfLeaving)
	{
		this._salary = salary ?? 0;
		this._status = status;
		this._grade = grade;
		this._dateOfJoining = dateOfJoining;
		this._dateOfLeaving = dateOfLeaving;
    }//End of parameterized constructor

	public float Salary
	{
		get { return _salary; }
		set { _salary = value; }//Don't think so there is a need 
	}//End of property salary

	public string status;
	{
		get { return _status; }
		set
		{
			if (value.ToUpper != "ACTIVE" || value.ToUpper != "RETIRED" || value.ToUpper != "SUSPENDED" || value.ToUpper != "TERMINATED")
			{
				throw new Exception("Please enter a valid status: Active, Retired, Suspended, or Terminated.");
            }
			else
			{
				_status = value
			}

        }//End of set method
    }//End of property status
	public string Grade
	{
		get { return _grade; }
		set
		{
			if(!Regex.IsMatch(value,@"[4-22]"))
			{
				throw new Exception("The Constitution of Pakistan only allows grades from 4 to 22.");
            }
			else
			{
				_grade = value;
            }
        }//End of set method
    }//End of property Grade
	public string DateOfJoining
	{
		get { return _dateOfJoining; }//An employee can only join once 
    }//End of property DateOfJoining
	public string DateOfLeaving
	{
		get { return _dateOfLeaving; }//An Employee can only leave once
		set { _dateOfLeaving = value; }
    }//End of property DateOfLeaving
}//End of Employee Class
