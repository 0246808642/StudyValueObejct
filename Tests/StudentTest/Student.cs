using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Shared.ValueObject;

namespace Tests.StudentTest
{
    [TestClass]
    public class Student
    {
        [TestMethod]
        public void TestMethod1()
        {
            var name = NameValue.Create("Caique", "Pinheiro");
            var document = DocumentValue.Create("12345678900");
            var birthDate = new DateTime(2004, 05, 28);
            var student = new User.Student(name, document,birthDate);

            Assert.AreEqual("Caique", student.Name.FirstName);
            Assert.AreEqual("Pinheiro", student.Name.LastName);
            Assert.AreEqual(birthDate, student.BirthDate);

            Assert.AreEqual("Caique Pinheiro", student.Name.ToString());
            
        }
    }
}