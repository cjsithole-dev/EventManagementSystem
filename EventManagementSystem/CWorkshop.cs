using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EventManagementSystem
{
    public class CWorkshop : CEvent
    {
        public string Instructor { get; private set; }
        public int Capacity { get; private set; }

        public CWorkshop(string name, DateTime date, string instructor, int capacity)
            : base(name, date, EventType.Workshop)
        {
            if (string.IsNullOrWhiteSpace(instructor))
                throw new ArgumentException("Instructor must be provided.", nameof(instructor));
            if (capacity <= 0)
                throw new ArgumentException("Capacity must be greater than zero.", nameof(capacity));

            Instructor = instructor;
            Capacity = capacity;
        }

        public override string ToString()
        {
            return $"{Name} (Workshop)\nDate: {Date:d}\nInstructor: {Instructor}\nCapacity: {Capacity}";
        }

    }//class
}//namespace
