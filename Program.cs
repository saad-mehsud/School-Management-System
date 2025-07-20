using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Globalization;
namespace System;
class Program
{
    public static bool VerifyDate(string Date,out string newDate)
    {
        CultureInfo enUS = new CultureInfo("en-US");

        if (Date == null)
        {
            Console.WriteLine("Date cannot be null.");
            newDate = null;
            return false;
        }
        else if (!DateTime.TryParseExact(Date, "D",enUS,DateTimeStyles.None,out DateTime dateTime))
        {
            Console.WriteLine("Invalid date. Please enter a valid date.");
            newDate = null;
            return false;

        }//End of else if
        else
        {
            newDate = DateTime.ParseExact(Date, "D", enUS).ToString("MM/dd/yyyy", enUS);
            Console.WriteLine("Valid date: {0}", newDate);
            return true;
            // You can add more logic here if needed, such as storing the date or performing further operations.
        }

    }//End of VerifyDate method

    static void Main(String[] args)
    {
        Program program = new Program();
        Student student = new Student();
        Student[] studentList = new Student[100];
        string name, email, password = null, fatherName, className, dateOfBirth = null;
        int id = 1000,count=0;
        int choice = 0;
        bool flag = true;
        while (flag)
        {
            Console.WriteLine("1.Enter New Student Details");
            Console.WriteLine("2.Display All Student Details Student Details");
            Console.WriteLine("3.Search Student Details");
            Console.WriteLine("4.Delete Student Record");
            Console.WriteLine("5.Exit");
            choice = int.Parse(Console.ReadLine());
            switch (choice)
            {
                case 1:
                    Console.Write("Enter Student Name In CNIC:");
                    name = Console.ReadLine();
                    Console.Write("Enter Father Name:");
                    fatherName = Console.ReadLine();
                    Console.Write("Enter Student Email:");
                    email = Console.ReadLine();
                    do {
                        if (password == null || !program.validPassword(password))
                        { 
                        Console.WriteLine("The Password Should Contain Special Characters and should be Alphanumeric");
                        Console.Write("Enter Password:");
                        password = Console.ReadLine();
                        }//End of if
                        if (dateOfBirth == null || !VerifyDate(dateOfBirth, out dateOfBirth))
                        {
                            Console.Write("Enter Date Of Birth(mm/dd/YYYY):");
                            dateOfBirth = Console.ReadLine();
                        }//End of if
                        } while (!VerifyDate(dateOfBirth,out dateOfBirth) | !program.validPassword(password));
                    Console.Write("Enter Class Name:");
                    className = Console.ReadLine();
                    student = new Student(name, email, password, id++, fatherName, className, dateOfBirth);
                    studentList[++count] = student;

                    break;
                case 2:
                    foreach(Student s in studentList)
                    {
                        s.DisplayStudentInfo();
                    }//End of foreach
                    break;
                case 3:
                    Console.Write("Enter Student ID to Search:");
                    id=int.Parse(Console.ReadLine());

                    if ((student = searchStudent(studentList, id)) != null)
                    {
                        student.DisplayStudentInfo();
                    }
                    else
                    {
                        Console.WriteLine("Student with ID {0} not found.", id);
                    }
                        break;
                case 4:
                    Console.Write("Enter Student ID to Delete:");
                    id = int.Parse(Console.ReadLine());
                    int index;
                    if ( (index= searchStudentIndex(studentList, id)) == -1)
                    {
                        break;
                    }
                    for(int i = index; i < studentList.Length - 1; i++)
                    {
                        studentList[i] = studentList[i + 1];

                    }
                    studentList[count - 1] = null; // Clear the last element
                    count--; // Decrease the count of students
                    break;
                case 5:
                    Console.WriteLine("Thank you for using the Student Management System. Goodbye!");
                    flag = false; // Exit the loop
                    break;
            }//End of switch    
        }//End of while loop
    }//End of main method






    public bool validPassword(string password)
    {
        if (password == null || password.Length < 8)
        {
            Console.WriteLine("Password must be at least 8 characters long.");
            return false;
        }//End of if
        else if (!Regex.IsMatch(password, @"[,;'[]?|\{}!@#$%^*()_-=+]"))
        {
            Console.WriteLine("Password must contain at least one special character.");
            return false;
        }//End of else if
        else if (!Regex.IsMatch(password, @"[A-Z]"))
        {
            Console.WriteLine("Password must contain at least one uppercase letter.");
            return false;
        }//End of else if
        else if (!Regex.IsMatch(password, @"[a-z]"))
        {
            Console.WriteLine("Password must contain at least one lowercase letter.");
            return false;
        }//End of else if
        else if (!Regex.IsMatch(password, @"[0-9]"))
        {
            Console.WriteLine("Password must contain at least one digit.");
            return false;
        }//End of else if
        else
        {
            Console.WriteLine("Valid Password");
            return true; 
        }//End of else
        }//End of validPassword method


        public static Student searchStudent(Student[] studentList, int id)
        {
            foreach (Student student in studentList)
            {
                if (student != null && student.Id == id)
                {
                    return student;
                }//End of if
            }//End of foreach
            Console.WriteLine("Student with ID {0} not found.", id);
            return null;
    }//End of searchStudent method


    public static int searchStudentIndex(Student[] studentList, int id)
    {
        for(int i=0;i<studentList.Length;i++)
        {
            if (studentList[i] != null && studentList[i].Id == id)
                {
                    Console.WriteLine("Student with ID {0} found at index {1}.", id, i);
                    return i; // Return the index of the student
                }//End of if
        }//End of if
        Console.WriteLine("Student with ID {0} not found.", id);
        return -1;
    }//End of searchStudentIndex
}//End of class Program