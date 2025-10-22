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
        public Student(NameValue name, DocumentValue document, DateTime birthDate)
        {
            Name = name;
            Document = document;
            BirthDate = birthDate;
        }

        public NameValue? Name { get; set; } 
        public DocumentValue? Document { get; set; }
        public DateTime BirthDate { get; set; }
        public int Id => throw new NotImplementedException();
    }
}