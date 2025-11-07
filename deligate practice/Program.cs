using System;
using System.Collections.Generic;
using System.Linq;
using StudentClass;

namespace StudentManagement
{
    // Delegate declaration - student Management Actions
    delegate void StudentAction(List<Student> students);
    // Delegate declaration - student search criteria
    delegate bool StudentFilter(Student student);

    class Program
    {
        static List<Student> students = new List<Student>();

        static void Main(string[] args)
        {
            // Delegate variable declarations
            StudentAction addStudentAction = AddStudent;
            StudentAction viewAllStudentsAction = ViewAllStudents;
            StudentAction updateStudentAction = UpdateStudent;
            StudentAction deleteStudentAction = DeleteStudent;
            StudentAction searchStudentAction = SearchStudent;

            Console.WriteLine("===========================================");
            Console.WriteLine("   Student Management System - Delegate Practice");
            Console.WriteLine("===========================================\n");

            while (true)
            {
                Console.WriteLine("\nSelect a menu option:");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. View All Students");
                Console.WriteLine("3. Update Student Information");
                Console.WriteLine("4. Delete Student");
                Console.WriteLine("5. Search Student");
                Console.WriteLine("0. Exit");
                Console.Write("\nChoice: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        addStudentAction(students);
                        break;
                    case "2":
                        viewAllStudentsAction(students);
                        break;
                    case "3":
                        updateStudentAction(students);
                        break;
                    case "4":
                        deleteStudentAction(students);
                        break;
                    case "5":
                        searchStudentAction(students);
                        break;
                    case "0":
                        Console.WriteLine("\nExiting program.");
                        return;
                    default:
                        Console.WriteLine("\nInvalid choice. Please try again.");
                        break;
                }
            }
        }

        // Add student method
        static void AddStudent(List<Student> studentList)
        {
            Console.WriteLine("\n--- Add Student ---");

            Console.Write("Name: ");
            string? name = Console.ReadLine();

            Console.Write("Gender (M/F): ");
            string? gender = Console.ReadLine();

            Console.Write("Age: ");
            int age;
            while (!int.TryParse(Console.ReadLine(), out age) || age <= 0)
            {
                Console.Write("Please enter a valid age: ");
            }

            Console.Write("Department: ");
            string? department = Console.ReadLine();

            Student newStudent = new Student(name, gender, age, department);
            studentList.Add(newStudent);

            Console.WriteLine($"\nStudent '{name}' has been added.");
        }

        // View all students method
        static void ViewAllStudents(List<Student> studentList)
        {
            Console.WriteLine("\n--- All Students List ---");

            if (studentList.Count == 0)
            {
                Console.WriteLine("No students registered.");
                return;
            }

            for (int i = 0; i < studentList.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {studentList[i]}");
            }
        }

        // Update student information method
        static void UpdateStudent(List<Student> studentList)
        {
            Console.WriteLine("\n--- Update Student Information ---");

            if (studentList.Count == 0)
            {
                Console.WriteLine("No students registered.");
                return;
            }

            ViewAllStudents(studentList);

            Console.Write("\nStudent number to update: ");
            int index;
            if (!int.TryParse(Console.ReadLine(), out index) || index < 1 || index > studentList.Count)
            {
                Console.WriteLine("Invalid number.");
                return;
            }

            Student student = studentList[index - 1];
            Console.WriteLine($"\nCurrent information: {student}");

            Console.Write("\nNew name (press Enter to skip): ");
            string? name = Console.ReadLine();
            if (!string.IsNullOrEmpty(name))
                student.Name = name;

            Console.Write("New gender (press Enter to skip): ");
            string? gender = Console.ReadLine();
            if (!string.IsNullOrEmpty(gender))
                student.Gender = gender;

            Console.Write("New age (press Enter to skip): ");
            string? ageInput = Console.ReadLine();
            if (!string.IsNullOrEmpty(ageInput) && int.TryParse(ageInput, out int age))
                student.Age = age;

            Console.Write("New department (press Enter to skip): ");
            string? department = Console.ReadLine();
            if (!string.IsNullOrEmpty(department))
                student.Department = department;

            Console.WriteLine("\nStudent information has been updated.");
            Console.WriteLine($"Updated information: {student}");
        }

        // Delete student method
        static void DeleteStudent(List<Student> studentList)
        {
            Console.WriteLine("\n--- Delete Student ---");

            if (studentList.Count == 0)
            {
                Console.WriteLine("No students registered.");
                return;
            }

            ViewAllStudents(studentList);

            Console.Write("\nStudent number to delete: ");
            int index;
            if (!int.TryParse(Console.ReadLine(), out index) || index < 1 || index > studentList.Count)
            {
                Console.WriteLine("Invalid number.");
                return;
            }

            Student student = studentList[index - 1];
            studentList.RemoveAt(index - 1);

            Console.WriteLine($"\nStudent '{student.Name}' has been deleted.");
        }
        


        // Search student method (using delegate)
        static void SearchStudent(List<Student> studentList)
        {
            Console.WriteLine("\n--- Search Student ---");

            if (studentList.Count == 0)
            {
                Console.WriteLine("No students registered.");
                return;
            }

            Console.WriteLine("Select search criteria:");
            Console.WriteLine("1. Search by Name");
            Console.WriteLine("2. Search by Department");
            Console.WriteLine("3. Search by Gender");
            Console.WriteLine("4 .Search my age group");
            Console.Write("\nChoice: ");

            string? choice = Console.ReadLine();
            StudentFilter filter = null;



            
            switch (choice)
            {
                case "1":
                    Console.Write("Name to search: ");
                    string? searchName = Console.ReadLine();
                    filter = (student) => student.Name.Contains(searchName);
                    break;
                case "2":
                    Console.Write("Department to search: ");
                    string? searchDept = Console.ReadLine();
                    filter = (student) => student.Department.Contains(searchDept);
                    break;
                case "3":
                    Console.Write("Gender to search (M/F): ");
                    string? searchGender = Console.ReadLine();
                    filter = (student) => student.Gender == searchGender;
                    break;
                case "4":
                    Console.Write("Age to search ");
                   int? Age1 = int.Parse(Console.ReadLine());
                   int? Age2 = int.Parse(Console.ReadLine());   

                    filter = (student) => (student.Age >= Age1) && student.Age <= Age2;
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    return;
            }

            // Search using delegate
            List<Student> results = FindStudents(studentList, filter);

            if (results.Count == 0)
            {
                Console.WriteLine("\nNo search results found.");
            }
            else
            {
                Console.WriteLine($"\nSearch results ({results.Count} student(s)):");
                for (int i = 0; i < results.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {results[i]}");
                }
            }
        }

        // Filtering method using delegate
        static List<Student> FindStudents(List<Student> studentList, StudentFilter filter)
        {
            List<Student> results = new List<Student>();

            foreach (Student student in studentList)
            {
                if (filter(student))
                {
                    results.Add(student);
                }
            }

            return results;
        }
    }
}
