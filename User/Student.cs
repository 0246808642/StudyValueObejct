using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;
using Shared.ValueObject;

namespace User
{
    public class Student : IEntity<int>
    {
        public Student(FullName name, DocumentNumber document, DateTime birthDate)
        {
            FullName = name;
            DocumentNumber = document;
            BirthDate = birthDate;
        }

        public FullName? FullName { get; set; } 
        public DocumentNumber? DocumentNumber { get; set; }
        public DateTime BirthDate { get; set; }
        public int Id => throw new NotImplementedException();
    }
}