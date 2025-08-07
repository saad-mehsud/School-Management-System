using System;

struct Quiz
{
	private string _title;
	private string _topic;
	private int _tMarks;
	public int _oMarks;
	public Quiz(string title,string topic,int tMarks,int _oMarks)
	{
		this._title = title;
		this._topic = topic;
		this._tMarks = tMarks;
		this._oMarks = _oMarks;
    }
	public string Title
	{
		get { return _title; }
	}
	public string Topic
		{ get { return _topic; } }
	public int TMarks
	{
		get { return _tMarks; }
	}
}
public class Subject
{
	string _name;
	int _totalClasses;
	int _classTaken;
	float _attendance;
	Quiz[] _quizess;
	int quizCount;

	public Subject(string name)
	{
		this._name = name;
		this._quizess = new Quiz[4];
		quizCount = 0;
	}//End of parameterized constructor
	public void setQuiz(string title,string topic,int tMarks,int oMarks)
	{
		if(this.quizCount < 4)
		{
			_quizess[quizCount] = new Quiz(title, topic, tMarks, oMarks);
			quizCount++;
		}
		else
		{
			Console.WriteLine("Only Maximum of four quizess can be taken.");
		}
	}//End of setQui
	public void updateQuizMarks(string title)
	{
		for(int i=0;i<_quizess.Length;i++)
		{
			Quiz quiz = _quizess[i];
			if (quiz.Title.Equals(title))
			{
				Console.Write("Enter new marks of quiz out of {0} :", quiz.TMarks);
				quiz._oMarks = Convert.ToInt32(Console.ReadLine());
				Console.WriteLine("Marks updated successfully.");
				break;
			}
			else { continue; }
		}//End of foreach loop
		Console.WriteLine("Quiz not found.");
    }//End of updateQuizMarks methos
	public void setAttendence(bool isPresent)
	{
		if(isPresent )
		{
			_totalClasses++;
			_classTaken++;
		}
		else
		{
			_totalClasses++;
		}
		_attendance = (_classTaken / _totalClasses) * 100;
	}//End of setAttendence
	public float getAttendence()
	{
		return _attendance;
	}//End of getAttendence
	public string getName()
	{
		return _name;
	}
}//End of class subject
