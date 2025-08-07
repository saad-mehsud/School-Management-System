using System;
class Program
{
    static int id, choice = 1, oMarks, tMarks;
    static string name, email, password, fname, subjectName, className;
    static float obtMarks;
    //Instances Here 👇��
    static Student student;
    static Student[] students = new Student[100];
    static Teacher teacher;
    static Class clss = new Class();
    static Class[] classes = new Class[45];
    public static bool validateLogin(string userType)
    {
        Person person = null;
        Console.WriteLine("Enter Your ID: ");
        id = Int32.Parse(Console.ReadLine());
        Console.WriteLine("Enter Your Class: ");
        className = Console.ReadLine();
        clss = findClass(className);
        Console.WriteLine(clss == null ? "No Class Found" : "Class Found");
        if (clss == null) return false;
        switch(userType)
        {            
            case "Student":
                person = clss.getStudent(id);
                break;
            case "Teacher":
                person = clss.getTeacher(id);
                break;
            default:
                Console.WriteLine("Invalid User Type");
                return false;
        }
        Console.WriteLine(student == null ? "No Student Found" : "Student Found");
        if (student == null) return false;
        do
        {
            Console.Write("Student {0} enter your password:", student.Name);
            password = Console.ReadLine();
            if (string.Equals(password, "000")) return false;
            Console.WriteLine(string.Equals(student.Pass, password) ? "Login Successful" : "Wrong Credintials \n " +
                " Enter password again or 000 to exit.");
        } while (!(string.Equals(student.Pass, password)));
        return true;
    }//End of validateLogin
    public static Class findClass( string cName)
    {
        foreach (Class cls in classes)
        {
             if (cls != null && string.Equals(cls.Name, cName))
            {
                
                return cls;
            }
        }
        return null;
    }//End of findClas

    public static void writeStudentData( Class clss)
    {
        string[] subjectNames = { "Physics", "Biology", "Chemistry", "Mutala-e-Quran", "Urdu", "English", "Mathematics", "Pak Study", "Islamiyat" };
        Student student;
        try
        {
            student = new Student(0313, "Muhammad Saad", "mehsudsaad313@gmail.com", "pakistan313", "Jahanzeb Mahsood", "Male", clss.Name, clss.Section);
            clss.setStudent(student);
            Console.WriteLine("RECORD ADDED");

        }
        catch (Exception e)
        {
            Console.WriteLine("Error: " + e.Message);
            return;
        }
            foreach (string s in subjectNames)
        {
            Subject sub = new Subject(s);
            student.setSubject(sub);
        }//End of foreach
        
    }//End of writeStudentData
    public static void writeClassData(Class[] classes)
    {

        string[,] classData =
        {
            {"P.G","A","3" },
            {"P.G","B","3" },
            {"P.G","C","3" },
            {"Nursery","A","3" },
            {"Nursery","B","3" },
            {"Nursery","C","3" },
            {"Prep","A","4"},
            {"Prep","A","4"},
            {"Prep","A","4"},
            {"1","A","6" },
            {"1","B","6" },
            {"1","C","6" },
            {"2","A","6" },
            {"2","B","6" },
            {"2","C","6" },
            {"3","A","6" },
            {"3","B","6" },
            {"3","C","6" },
            {"4","A","6" },
            {"4","B","6" },
            {"4","C","6" },
            {"5","A","6" },
            {"5","B","6" },
            {"5","C","6" },
            {"6","A","6" },
            {"6","B","6" },
            {"6","C","6" },
            {"7","A","6" },
            {"7","B","6" },
            {"7","C","6" },
            {"8","A","8" },
            {"8","B","8" },
            {"8","C","8" },
            {"9","A","8" },
            {"9","B","8" },
            {"9","C","8" },
            {"10th","A","8" },
            {"10th","B","8" },
            {"10th","C","8" },
            {"1st Yr","Pre-Med","6" },
            {"1st Yr","Pre-ICS","6" },
            {"1st Yr","Pre-Eng","6" },
            {"2nd Yr","Pre-Med","6" },
            {"2nd Yr","Pre-ICS","6" },
            {"2nd Yr","Pre-Eng","6" }
        };//End of string declaration
        for (int i = 0; i < classes.Length; i++)
        {
            classes[i] = new Class(classData[i, 0], classData[i, 1], Int32.Parse(classData[i, 2]));

        }//End of for loop
    }// End of writeClassDadta
    public static void displayClassData(Class[] classes)
    {
        foreach (Class cls in classes)
        {
            if (cls != null)
            {
                Console.WriteLine("Class Name: {0} Section: {1} Subjects: {2}", cls.Name, cls.Section, cls.SubCount);
            }
        }//End of foreach loop
    }//End of displayClassData
    public static void Main(String[] args)
    {
        //Variables Here 👇🏿
       
        writeClassData(classes);
        writeStudentData(findClass( "10th"));
        while(choice != 0)
        {
            Console.WriteLine("Please Select Your Designation");
            Console.WriteLine("1. Student");
            Console.WriteLine("2. Teacher");
            Console.WriteLine("0. Exit");
            switch(choice=Int32.Parse(Console.ReadLine()))
            {
                case 1:

                    if (validateLogin("Student"))
                    {

                       
                        while(choice !=0)
                        {
                            Console.WriteLine("Please select the operation you want to perform.");
                            Console.WriteLine("1. Check Attendence");
                            Console.WriteLine("2. Check Marks");
                            Console.WriteLine("3. See Upcoming Quizess");
                            Console.WriteLine("0. Logout");
                            switch(choice = Int32.Parse(Console.ReadLine()))
                            {
                                case 1:
                                    Console.WriteLine("Atendece is not implemented yet.");
                                    break;
                                case 2:
                                    Console.WriteLine("Marks are not implemented yet.");
                                    break;
                                case 3:
                                    Console.WriteLine("Upcoming Quizess are not implemented yet.");
                                    break;
                                case 0:
                                    Console.WriteLine("Logging out...");
                                    break;
                                default:
                                    Console.WriteLine("Please Select a valid output");
                                    break;
                            }//End of switch
                        }//End of while loop
                        choice = 1; //Reset choice for next iteration
                    }//End of if 
                    else
                    {
                        Console.WriteLine("Login Failed");
                    }//end of else
                        break;
                case 2:
                    if (validateLogin("Teacher"))
                    {
                        while (choice != 0)
                        {
                            Console.WriteLine("1. Mark Attendence");
                            Console.WriteLine("2. Upload Quiz");
                            Console.WriteLine("3. Uplaod Marks");
                            Console.WriteLine("4. View Students");
                            try 
                            {
                                choice = Int32.Parse(Console.ReadLine());
                                switch (choice)
                                {
                                    case 1:
                                        Console.WriteLine("Attendence is not implemented yet.");
                                        break;
                                    case 2:
                                        Console.WriteLine("Quiz Upload is not implemented yet.");
                                        break;
                                    case 3:
                                        Console.WriteLine("Marks Upload is not implemented yet.");
                                        break;
                                    case 4:
                                        Console.WriteLine("Students are not implemented yet.");
                                        break;
                                    case 0:
                                        Console.WriteLine("Logging out...");
                                        break;
                                    default:
                                        Console.WriteLine("Please Select a valid output");
                                        break;
                                }//End of switch

                            }//End of try block
                            catch(Exception e) { Console.WriteLine(e.ToString()); }
                        }//End of while loop
                    }//End of if statemnent
                        break;
            }//End of switch
        }//End of while
        Console.WriteLine("Press Enter to exit.");
        Console.ReadLine();
        Console.WriteLine("Thank you for using the application!");
    }//End of Main method
}//End of Program class