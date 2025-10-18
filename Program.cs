using System.Globalization;
using System.Runtime.CompilerServices;

namespace task_3
{
    class instructor
    {
        public int instructorId;
        public string Name;
        public String specialization;

        public instructor(int instructorId, string name, string specialization)
        {
            this.instructorId = instructorId;
            Name = name;
            this.specialization = specialization;
        }
        public string PrintDetails()
        {
            return $"ID: {instructorId}, Name: {Name}, Specialization: {specialization}";
        }
    }
    class Course
    {
        public int courseId;
        public string title;
        public instructor Instructor;

        public Course(int courseId, string title, instructor instructor)
        {
            this.courseId = courseId;
            this.title = title;
            Instructor = instructor;
        }

        public string PrintDetails()
        {
            return $"ID: {courseId}, Title: {title}, Instructor: {Instructor.Name}";
        }
    }
    class Student
    {
        public int studentId;
        public String studeName;
        public int age;
        public List<Course> Courses;

        public Student(int studentId, string studeName, int age)
        {
            this.studentId = studentId;
            this.studeName = studeName;
            this.age = age;
            Courses = new List<Course>();


        }
        public bool Enroll(Course course)
        {
            if (Courses == null)
            {
                Courses.Add(course);
                return true;
            }
            else
            {
                for (int i = 0; i < Courses.Count; i++)
                {
                    if (Courses[i] == course)
                    {
                        return false;
                    }
                }
                Courses.Add(course);
                return true;
            }



        }
        public String PrintDetails()
        {
            return $"ID: {studentId}, Name: {studeName}, Age: {age}";
        }
    }
    class StudentManager
    {
        public List<Student> Students;
        public List<Course> Courses;
        public List<instructor> Instructors;
        int studentCount=0;
        int courseCount=0;
        int instructorCount=0;
        public StudentManager()
        {
            Students = new List<Student>();
            Courses = new List<Course>();
            Instructors = new List<instructor>();
        }
        public bool AddStudent(Student student)
        {
            if(studentCount==0)
            {
                Students.Add(student);
                studentCount++;
                return true;
            }
            else
            { 
                for (int i = 0; i < Students.Count; i++)
                {
                    if (Students[i] == student)
                    {
                        return false;
                    }
                    
                }
                Students.Add(student);
                studentCount++;
                return true;
            }

        }
        public bool AddCourse(Course course)
        {
            if (courseCount == 0)
            {
                Courses.Add(course);
                courseCount++;
                return true;
            }
            else
            {
                for (int i = 0; i < Courses.Count; i++)
                {
                    if (Courses[i] == course)
                    {
                        return false;
                    }
                }
                Courses.Add(course);
                courseCount++;
                return true;
            }
        }
        public bool AddInstructor(instructor instructor)
        {
            if (instructorCount == 0)
            {
                Instructors.Add(instructor);
                instructorCount++;
                return true;
            }
            else
            {
                for (int i = 0; i < Instructors.Count; i++)
                {
                    if (Instructors[i] == instructor)
                    {
                        return false;
                    }
                }
                Instructors.Add(instructor);
                instructorCount++;
                return true;
            }
        }

        public void ShowAllStudents()
        {
            for (int i = 0; i < Students.Count; i++)
            {
                Console.WriteLine(Students[i].PrintDetails());
            }
        }
        public void ShowAllCourses()
        {
            for (int i = 0; i < Courses.Count; i++)
            {
                Console.WriteLine($"ID: {Courses[i].courseId}, Title: {Courses[i].title}, Instructor: {Courses[i].Instructor.Name}");
            }
        }

        public void ShowAllInstructors()
        {
            for (int i = 0; i < Instructors.Count; i++)
            {
                Console.WriteLine(Instructors[i].PrintDetails());
            }
        }
        public Student FindStudent(int studentId)
        {
            for (int i = 0; i < Students.Count; i++)
            {
                if (Students[i].studentId == studentId)
                {
                    return Students[i];
                }
            }
            return null;
        }
        public Student FindStudent(string studentName)
        {
            for (int i = 0; i < Students.Count; i++)
            {
                if (Students[i].studeName==studentName)
                {
                    return Students[i];
                }
            }
            return null;
        }
        public Course FindCourse(int courseId)
        {
            for (int i = 0; i < Courses.Count; i++)
            {
                if (Courses[i].courseId == courseId)
                {
                    return Courses[i];
                }
            }
            return null;
        }
        public Course FindCourse(string courseTitle)
        {
            for (int i = 0; i < Courses.Count; i++)
            {
                if (Courses[i].title == courseTitle)
                {
                    return Courses[i];
                }
            }
            return null;
        }
        public instructor FindInstructor(int instructorId)
        {
            for (int i = 0; i < Instructors.Count; i++)
            {
                if (Instructors[i].instructorId == instructorId)
                {
                    return Instructors[i];
                }
            }
            return null;
        }

        public bool EnrollStudentInCourse(int studentId, int courseId)
        {
            for(int i=0;i<Students.Count;i++)
            {
                if(Students[i].studentId==studentId)
                {
                    for(int j=0;j<Courses.Count;j++)
                    {
                        if(Courses[j].courseId==courseId)
                        {
                            Students[i].Courses.Add(Courses[j]);
                            return true;
                        }
                    }
                }
            }
            return false;
        }
    }
    internal class Program
    {
        static void Main()
         {
            StudentManager studentManager = new StudentManager();
            bool flag = true;
            while (flag)
            {
                Console.WriteLine("======== Menu ===========================================");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Add Instructor");
                Console.WriteLine("3. Add Course");
                Console.WriteLine("4. Enroll Student in Course");
                Console.WriteLine("5. Show All Students");
                Console.WriteLine("6. Show All Courses");
                Console.WriteLine("7. Show All Instructors");
                Console.WriteLine("8. Find the student by id or name");
                Console.WriteLine("9. Fine the course by id or name");
                Console.WriteLine("10. Check if the student enrolled in specific course");
                Console.WriteLine("11. Return the instructor name by course name");
                Console.WriteLine("12. quit");
                Console.WriteLine("=========================================================");

                string choice = Console.ReadLine();

                switch(choice)
                {
                    case "1":
                        Console.WriteLine("===== adding student ===============================");
                        Console.Write("student name : ");
                        string student_name = Console.ReadLine();
                        Console.Write("student age : ");
                        int student_age = Convert.ToInt32(Console.ReadLine());
                        Console.Write("student id :");
                        int student_id = Convert.ToInt32(Console.ReadLine());
                        Student student = new Student(student_id, student_name, student_age);
                        if(studentManager.AddStudent(student))
                        {
                            Console.WriteLine("Student added successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Student already exists.");
                        }
                        break;
                    case "2":
                        Console.WriteLine("===== adding instructior ===========================");
                        Console.Write("instructor id :");
                        int instructor_id = Convert.ToInt32(Console.ReadLine());
                        Console.Write("instructor name : ");
                        string instructor_name = Console.ReadLine();
                        Console.Write("instructor specialization : ");
                        string instructor_specialization = Console.ReadLine();
                        instructor instructor= new(instructor_id,instructor_name,instructor_specialization);
                        if (studentManager.AddInstructor(instructor))
                        {
                            Console.WriteLine("Instructor added successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Instructor already exists.");
                        }
                        break;
                    case "3":
                        Console.WriteLine("===== adding coures ==============================");
                        Console.Write("course id : ");
                        int course_id = Convert.ToInt32(Console.ReadLine());
                        Console.Write("course title : ");
                        string course_title = Console.ReadLine();
                        Console.Write("instructor id for the course : ");
                        int course_instructor_id = Convert.ToInt32(Console.ReadLine());
                        instructor course_instructor = studentManager.FindInstructor(course_instructor_id);
                        if(course_instructor==null)
                        {
                            Console.WriteLine("Instructor not found. Cannot add course.");
                            break;
                        }
                        Course course = new Course(course_id, course_title, course_instructor);
                        if (studentManager.AddCourse(course))
                        {
                            Console.WriteLine("Course added successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Course already exists.");
                        }


                        break;
                    case "4":
                        Console.WriteLine("==== enroll student in coures ================");
                        Console.Write("student id : ");
                        student_id = Convert.ToInt32(Console.ReadLine());
                        Console.Write("coures id : ");
                        course_id = Convert.ToInt32(Console.ReadLine());
                        

                        if (studentManager.EnrollStudentInCourse(student_id,course_id))
                        {
                            Console.WriteLine("student enrolled successfully");
                        }
                        else
                            Console.WriteLine("please add correct student id / course id");
                        
                        break;
                    case "5":
                        Console.WriteLine("==== all students ===========================");
                        studentManager.ShowAllStudents();
                        break;
                    case "6":
                        Console.WriteLine("==== all courses ============================");
                        studentManager.ShowAllCourses();
                        break;
                    case "7":
                        Console.WriteLine("==== all instructiors =======================");
                        studentManager.ShowAllInstructors();
                        break;
                    case "8":
                        Console.WriteLine("==== find student ===========================");
                        Console.Write("enter student name or id : ");
                        string student_input = Console.ReadLine();
                        if (student_input[0]>='1'&& student_input[0] <= '9')
                        {
                            Console.WriteLine(studentManager.FindStudent(Convert.ToInt32(student_input)).PrintDetails()); 
                        }
                        else if (student_input[0] >='a' && student_input[0]<='z' || student_input[0]>='A' && student_input[0]<='Z')
                        {
                            Console.WriteLine(studentManager.FindStudent(student_input).PrintDetails()); 
                        }
                        else
                        {
                            Console.WriteLine("student not found");
                        }
                            break;
                    case "9":
                        Console.WriteLine("==== find course ===========================");
                        Console.Write("enter course name or id : ");
                        string course_input = Console.ReadLine();
                        if (course_input[0] >= '1' && course_input[0] <= '9')
                        {
                            Console.WriteLine(studentManager.FindCourse(Convert.ToInt32(course_input)).PrintDetails()); 
                        }
                        else if (course_input[0] >= 'a' && course_input[0] <= 'z' || course_input[0] >= 'A' && course_input[0] <= 'Z')
                        {
                            Console.WriteLine(studentManager.FindCourse(course_input).PrintDetails()); ;
                        }
                        else
                        {
                            Console.WriteLine("student not found");
                        }
                        break;
                    case "10":
                        Console.WriteLine();
                        Console.Write("enter student name : ");
                        student_input = Console.ReadLine();
                        if(studentManager.FindStudent(student_input)==null)
                        {
                            Console.WriteLine("student not found");
                            break;
                        }
                        if (studentManager.FindStudent(student_input).Courses==null)
                        {
                            Console.WriteLine("student not enrolled in any course");
                            break;
                        }

                        Console.WriteLine("student has been enrolled in :");
                        for(int i=0;i< studentManager.FindStudent(student_input).Courses.Count;i++)
                        {
                            Console.WriteLine(studentManager.FindStudent(student_input).Courses[i].PrintDetails());
                        }

                        break;
                    case "11":
                        Console.WriteLine();
                        Console.Write("enter course name : ");
                        course_input = Console.ReadLine();
                        if (studentManager.FindCourse(course_input) == null)
                        {
                            Console.WriteLine("course not found");
                            break;
                        }
                        Console.WriteLine($"instructor name : {studentManager.FindCourse(course_input).Instructor.Name}");
                        break;
                    case "12":
                         flag = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }
    }
}
