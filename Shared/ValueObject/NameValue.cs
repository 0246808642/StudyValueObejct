using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Shared.ValueObject
{
    public record NameValue : IValueObejct
    {
        public string FirstName { get; }
        public string LastName { get; }
        private NameValue(string firtName, string lastName)
        {
            FirstName = firtName;
            LastName = lastName;
        }

        public static NameValue Create(string firstName, string lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("First name cannot be null or empty.", nameof(firstName));

            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Last name cannot be null or empty.", nameof(lastName));

            if (firstName.Length < 3 || firstName.Length > 50)
                throw new ArgumentException("First name must be between 3 and 50 characters.", nameof(firstName));

            if (lastName.Length < 3 || lastName.Length > 50)
                throw new ArgumentException("Last name must be between 3 and 50 characters.", nameof(lastName));

            var onlyLetters = @"^[a-zA-Z]+$";
            if (!Regex.IsMatch(firstName, onlyLetters))
                throw new ArgumentException("First name can only contain alphabetic characters.", nameof(firstName));

            if (!Regex.IsMatch(lastName, onlyLetters))
                throw new ArgumentException("Last name can only contain alphabetic characters.", nameof(lastName));

            return new NameValue(firstName.Trim(), lastName.Trim());
        }
        public override string ToString()
        {
            return $"{FirstName} {LastName}";
        }
        
    }
}