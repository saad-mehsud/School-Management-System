using System;
using System.Runtime.InteropServices;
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
    public static bool validateLogin(string userType,out Person person,out Class clss)
    {
        person = null;
        Console.WriteLine("Enter Your ID: ");
        id = Int32.Parse(Console.ReadLine());
        Console.WriteLine("Enter Your Class: ");
        className = Console.ReadLine();
        clss = findClass(className);
        Console.WriteLine(clss == null ? "No Class Found" : "Class Found");
        if (clss == null) return false;
       Console.WriteLine("Person Before Initialization:[{0}]", person);

        switch (userType)
        {            
            case "Student":
                person = clss.getStudent(id);

                Console.WriteLine("person initialized:[{0}]",person);
                break;
            case "Teacher":
                person = clss.getTeacher(id);

                Console.WriteLine("person initialized:[{0}]", person);
                break;
            default:
                Console.WriteLine("Invalid User Type");
                return false;
        }
        Console.WriteLine(person == null ? "No {0} Found" : "{0} Found",userType);
        if (person == null) return false;
        do
        {
            Console.Write(" {0} enter your password:", person.Name);
            password = Console.ReadLine();
            if (string.Equals(password, "000")) return false;
            Console.WriteLine(string.Equals(person.Pass, password) ? "Login Successful" : "Wrong Credintials \n " +
                " Enter password again or 000 to exit.");
        } while (!(string.Equals(person.Pass, password)));
        return true;
    }//End of validateLogin

    public static void WriteStudentData(Class clss)
    {
        // Define 8 subjects of class 10th
        Subject[] subjects = new Subject[8]
        {
        new Subject("Mathematics"),
        new Subject("Physics"),
        new Subject("Chemistry"),
        new Subject("Biology"),
        new Subject("English"),
        new Subject("Urdu"),
        new Subject("Pakstudy"),
        new Subject("Islamiyat")
        };

        // Create 25 students
        Student[] students = new Student[25];

        for (int i = 0; i < 25; i++)
        {
            string studentName = "Student" + (i + 1000);
            students[i] = new Student(
                id: i + 1,
                name: studentName,
                email: studentName.ToLower() + "@school.com",
                pass: "pass123",
                fname: "Father" + (i + 1),
                gender: (i % 2 == 0) ? "Male" : "Female",
                clas: "10th-C"
            );

            // Assign all 8 subjects to this student
            foreach (Subject sub in subjects)
            {
                students[i].setSubject(sub);
            }
            clss.setStudent(students[i]);
        }
        
        // Display all student data
        foreach (Student s in students)
        {
            s.displayData();
            Console.WriteLine("Subjects:");
            foreach (Subject sub in subjects)
            {
                Console.WriteLine("- " + sub.getName());
            }
            Console.WriteLine("-----------------------------");
        }
    }


    public static Class findClass(string cName)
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

    
    public static void writeTeachertData(Class clss)
    {
        Teacher teacher;
        try
        {
            teacher = new Teacher(0307, "Shahab-ud-Din", "khang307@gmail.com", "pakistan307", "Allah Noor Khan", "Male");
            clss.setTeacher(teacher);
            Console.WriteLine("RECORD ADDED");

        }
        catch (Exception e)
        {
            Console.WriteLine("Error: " + e.Message);
            return;
        }
        teacher.setClassSubject("10th-C", "Physics");
        teacher.setClassSubject("10th-A", "Chemistry");
        teacher.setClassSubject("8th-C", "Maths");
        teacher.setClassSubject("9th-B", "Computer");

    }//End of writeStudentData
    public static void writeClassData(Class[] classes)
    {
        string[,] classData =
       {
         {"P.G-A","3"}, {"P.G-B","3"},{"P.G-C","3"},{"Nursery-A","3"}, {"Nursery-B","3"},{"Nursery-C","3"},
         {"Prep-A","4"},{"Prep-A","4"},{"Prep-A","4"},{"1-A","6"},{"1-B","6"},{"1-C","6"},{"2-A","6"},
         {"2-B","6"},{"2-C","6"},{"3-A","6"},{"3-B","6"},{"3-C","6"},{"4-A","6"},{"4-B","6"},{"4-C","6"},
         {"5-A","6"},{"5-B","6"},{"5-C","6"},{"6-A","6"},{"6-B","6"},{"6-C","6"},{"7-A","6"},{"7-B","6"},
         {"7-C","6"},{"8-A","8"},{"8-B","8"},{"8-C","8"},{"9-A","8"},{"9-B","8"}, {"9-C","8"},
         {"10th-A","8"},{"10th-B","8"},{"10th-C","8"},{"1st Yr-Pre-Med","6"},{"1st Yr-Pre-ICS","6"},
         {"1st Yr-Pre-Eng","6"},{"2nd Yr-Pre-Med","6"},{"2nd Yr-Pre-ICS","6"},{"2nd Yr-Pre-Eng","6"}
        };

        for (int i = 0; i < classes.Length; i++)
        {
            classes[i] = new Class(classData[i, 0], Int32.Parse(classData[i, 1]));

        }//End of for loop
    }// End of writeClassDadta
    public static void displayClassData(Class[] classes)
    {
        foreach (Class cls in classes)
        {
            if (cls != null)
            {
                Console.WriteLine("Class Name: {0} Section: {1} Subjects: {2}", cls.Name, cls.SubCount);
            }
        }//End of foreach loop
    }//End of displayClassData

    delegate bool dValidateLogin(string userType, out Person person,out Class c);
        public static void Main(String[] args)
    {
        //Variables Here 👇🏿
        Person person;
        dValidateLogin dValid = new dValidateLogin(validateLogin);

        writeClassData(classes);
        writeTeachertData(findClass("10th-C"));
        WriteStudentData(findClass("10th-C"));
        Console.WriteLine("Welcome to the School Management System");
        Console.WriteLine(findClass("10h"));
        Console.WriteLine(findClass("10th"));
        while (choice != 0)
        {
            Console.WriteLine("Login As:");
            Console.WriteLine("1. Student");
            Console.WriteLine("2. Teacher");
            Console.WriteLine("0. Exit");
            try
            {
                choice = Int32.Parse(Console.ReadLine());
            }
            catch(Exception e)
            { 
                    Console.WriteLine("Please Enter a valid number");
            }
            switch (choice)
            {
                case 1:

                    if (dValid("Student",out person,out clss))
                    {

                       
                        while(choice !=0)
                        {
                            Console.WriteLine("Please select the operation you want to perform.");
                            Console.WriteLine("1. Check Attendence");
                            Console.WriteLine("2. Check Marks");
                            Console.WriteLine("3. See Upcoming Quizess");
                            Console.WriteLine("4. View Profile"); 
                            Console.WriteLine("0. Logout");
                            try
                            {
                                choice = Int32.Parse(Console.ReadLine());
                                student = person as Student;
                            }
                            catch(Exception e)
                            {
                                Console.WriteLine("Please Enter a valid number");
                            }
                            switch( choice)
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
                                case 4:
                                    person.displayData();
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
                    if (dValid("Teacher",out person,out clss))
                    {
                        while (choice != 0)
                        {
                            Console.WriteLine("1. Mark Attendence");
                            Console.WriteLine("2. Upload Quiz");
                            Console.WriteLine("3. Uplaod Marks");
                            Console.WriteLine("4. View Profile");
                            Console.WriteLine("5. View Students");
                            try 
                            {
                                teacher = person as Teacher;
                                choice = Int32.Parse(Console.ReadLine());
                                switch (choice)
                                {
                                    case 1:
                                        string subjectName = teacher.getSubject(clss.Name);
                                        int i;
                                        Console.WriteLine("Attendence for {0} of class {1}",subjectName , clss.Name);
                                        foreach(Student student in clss.Students)
                                        {
                                            Console.WriteLine("Enter Attendance Status for student {0} | {1}:",student.Id,student.Name);
                                            Console.WriteLine("1.Present \n2.Absent");
                                            i = Convert.ToInt32(Console.ReadLine());
                                            Subject subject= student.getSubject(subjectName);
                                            subject.setAttendence(i==1 ? true : false);
                                        }
                                        Console.WriteLine("Attendence Marked For all the students");
                                        break;
                                    case 2:
                                        Console.WriteLine("Quiz Upload is not implemented yet.");
                                        break;
                                    case 3:
                                        Console.WriteLine("Marks Upload is not implemented yet.");
                                        break;
                                    case 4:
                                        person.displayData();
                                        break;
                                    case 5:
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