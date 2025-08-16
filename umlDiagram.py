from graphviz import Digraph

# Create a UML class diagram using Graphviz
dot = Digraph("SchoolManagementSystem", format="png")
dot.attr(rankdir="TB", size="8")

# Common style for classes
def add_class(name, attributes, methods=None):
    label = f"<<TABLE BORDER='1' CELLBORDER='0' CELLSPACING='0'>"
    label += f"<TR><TD BGCOLOR='lightblue'><B>{name}</B></TD></TR>"
    if attributes:
        for attr in attributes:
            label += f"<TR><TD ALIGN='LEFT'>{attr}</TD></TR>"
    if methods:
        label += f"<TR><TD BGCOLOR='lightgrey'></TD></TR>"
        for method in methods:
            label += f"<TR><TD ALIGN='LEFT'>{method}()</TD></TR>"
    label += "</TABLE>>"
    dot.node(name, label=label, shape="plaintext")

# User (Base class)
add_class("User", ["- Name", "- Email", "- Password"], ["Login"])

# Student & Teacher (inherit User)
add_class("Student", ["- StudentID", "- Class: SchoolClass"],
          ["ViewSubjects", "ViewMarks", "ViewAttendance", "ViewQuizzesAndAssignments"])
add_class("Teacher", ["- TeacherID", "- AssignedSubjects[3]"],
          ["MarkAttendance", "EnterMarks", "UploadQuizOrAssignment", "ViewStudentList"])

# SchoolClass
add_class("SchoolClass", ["- ClassID", "- ClassName", "- Students[ ]", "- Subjects[8]"], None)

# Subject
add_class("Subject", ["- SubjectID", "- SubjectName", "- Teacher:Teacher",
                      "- Quizzes[ ]", "- Assignments[ ]", "- AttendanceRecords[ ]", "- MarksRecords[ ]"], None)

# AttendanceRecord
add_class("AttendanceRecord", ["- Date", "- StudentID", "- Status"], None)

# MarksRecord
add_class("MarksRecord", ["- StudentID", "- QuizMarks", "- AssignmentMarks", "- ExamMarks", "- TotalMarks"], None)

# Quiz
add_class("Quiz", ["- Title", "- Description", "- UploadDate", "- DueDate"], None)

# Assignment
add_class("Assignment", ["- Title", "- Description", "- UploadDate", "- DueDate"], None)

# Relationships
dot.edge("User", "Student", arrowhead="onormal")  # Inheritance
dot.edge("User", "Teacher", arrowhead="onormal")  # Inheritance

dot.edge("SchoolClass", "Student", arrowhead="crow", label="contains *")
dot.edge("SchoolClass", "Subject", arrowhead="crow", label="contains 8")

dot.edge("Subject", "Teacher", arrowhead="vee", label="assigned to 1")
dot.edge("Subject", "AttendanceRecord", arrowhead="crow")
dot.edge("Subject", "MarksRecord", arrowhead="crow")
dot.edge("Subject", "Quiz", arrowhead="crow")
dot.edge("Subject", "Assignment", arrowhead="crow")

# Render the diagram
output_path = r"D:\C#\School Management System\umlDiagram"
dot.render(output_path, cleanup=True)

output_path + ".png"
