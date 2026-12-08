using System;

namespace BasketballDesktopApp.Models
{
    // ABSTRACTION: abstract base class. You cannot write "new Person()".
    // It only holds what every person in the system has in common.
    public abstract class Person
    {
        // ENCAPSULATION: the field is private, outside code can only use the property,
        // and the property checks the value before saving it.
        private string _name;

        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Name cannot be empty.");
                _name = value.Replace("|", " ").Trim();   // '|' is used as separator in the file
            }
        }

        protected Person(string name)
        {
            Name = name;
        }

        // Every child class MUST write its own version (see Guard, Forward, Center).
        public abstract string GetRole();
    }
}
