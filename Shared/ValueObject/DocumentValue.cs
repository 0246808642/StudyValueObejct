using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Shared.ValueObject
{
    public class DocumentValue : IValueObejct
    {
        public string Value { get; }
        private DocumentValue(string value)
        {
            Value = value;
        }

        public static DocumentValue Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Document cannot be null or empty.", nameof(value));

            if (value.Length != 11 && value.Length != 14)
                throw new ArgumentException("Document must be either 11 or 14 characters long.", nameof(value));

            return new DocumentValue(value);
        }

        public override string ToString()
        {
            return Value;
        }
    }
}