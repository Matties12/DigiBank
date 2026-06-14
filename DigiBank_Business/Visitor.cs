using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiBank_Business
{
    public class Visitor
    {
        
        //fields
        private string _name;
        private string _surname;
        private DateTime _dateOfBirth;
        private string _gender;
        //properties
        public string Name
        { get { return _name; } }
        public string Surname
        { get { return _surname; } }
        public DateTime DateOfBirth
        { get { return _dateOfBirth; } }
        public string Gender
        {
            get { return _gender; }
            set { _gender = value; }
        }

        //constructor
        public Visitor(string name, string surname, DateTime dateOfBirth, string gender)
        {
            _name = name;
            _surname = surname;
            _dateOfBirth = dateOfBirth;
            // vervang onderstaande code door code die m, v of x in _gender stopt. 
            // kijk daarvoor naar de eerste letter die in de parameter gender zit.
            // als deze eerste letter een m of M is, dan wordt het m
            // als deze eerste letter een f, F, v of V is, dan wordt het f
            // in alle andere gevallen wordt het een x
            if(gender == "m" || gender == "M")
            {
                _gender = "m";
            }
            else if(gender == "f" || gender == "F" || gender =="v" || gender =="V")
            {
                _gender = "f";
            }
            else
            {
                _gender = "x";
            }
        }
        //methods
        public int GetAge()
        {
            DateTime today = DateTime.Today;
            int age = today.Year - _dateOfBirth.Year;
            if (_dateOfBirth.Date > today.AddYears(-age)) age--; 
            return age;
        }
        public override string ToString()
        {
            return _name + " " + _surname + " - " + GetAge();
        }
    }
}
