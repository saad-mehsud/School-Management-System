using System;
using System.Collections.Generic;

public class Teacher : Person
{
    string[] _classes;
    string[] _subjects;
    Dictionary<string, string> classSubjectDictionary;
    int _cCount;


    public Teacher(int? id, string? name, string? email, string? pass, string? fname, string? gender) : base(id, name, email, pass, fname, gender)
    {
        classSubjectDictionary = new Dictionary<string, string>() ;
        _cCount = 0;
        _subjects=new string[4] ;
        _classes=new string[4] ;

    }//End of parameterized constructor
    public string[] Classes {  get { return _classes; } }
    public void setClassSubject(string className,string subjectName)
    {
        if (_cCount < 4 && _cCount>=0)
        {
            Console.WriteLine("Condition True");
            classSubjectDictionary.Add(className, subjectName);
            _classes[_cCount] = className;
            _subjects[_cCount] = subjectName;
            _cCount++;
        }
        else
        {

            Console.WriteLine("{0}, you are already teaching to the maximum number of classes.", base.Name);
            foreach(KeyValuePair<string,string> csPair in classSubjectDictionary)
            {
                Console.WriteLine("You are teaching {0} to {1}",csPair.Value, csPair.Key);
            }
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
    public string getSubject(string key)
    {
        return classSubjectDictionary[key];
    }
    public new void displayData()
    {
        base.displayData();
        Console.WriteLine(" {0} {1}, you are teaching ",(base.Gender == "Male" ? "Mr." : "Mrs."), base.Name);
       foreach(KeyValuePair<string,string> scData in classSubjectDictionary)
        {
            Console.WriteLine("{0} to {1} ", scData.Key, scData.Value);
        }//End of foreach
    }
}//End of class Teacher
