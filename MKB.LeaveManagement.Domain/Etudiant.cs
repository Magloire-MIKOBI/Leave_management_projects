using System;
using System.Collections.Generic;
using System.Text;

namespace MKB.LeaveManagement.Domain
{
    public class Student
    {
        protected string Name { get; private set; }
        protected string Email { get; private set; }
        private Student(string name, string email)
        {
            Name = name;
            Email = email;
        }

        public static Student Create(string name, string email)
        {
            // On applique les règles métiers sur les deux entrées (name et email)
            var student = new Student(name, email);

            return student;
        }
    }

    public class StudentRepository
    {
        public void Add()
        {
            // On fait appel à la méthode qui permet de créer un étudiant
            var newStudent = Student.Create("Israël MUKENDI", "Email@gmail.com"); 

            // Enfin, on persiste dans la BD
            // ...
        }
    }
}
