using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventManagementSystem
{
    public class CEvent
    {
        public string Name { get; private set; }
        private DateTime dtDate;
        public DateTime Date
        {
            get
            {
                return dtDate;
            }
            set
            {
                if (value > DateTime.Now)
                    dtDate = value;
                   

            }
        }
        public EventType TypeOfEvent { get; set; }

        // static store so callers can use CEvent.AddEvent(...) as in TestData
        private static List<CEvent> events = new List<CEvent>();

        // Base constructor
        public CEvent(string name, DateTime date, EventType type)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Event name must be provided.", nameof(name));

            Name = name;
            Date = date; // uses the property validation
            TypeOfEvent = type;
        }

        public static void AddEvent(CEvent e)
        {
            if (e == null) throw new ArgumentNullException(nameof(e));
            events.Add(e);
        }//AddEvent

        public static List<CEvent> GetAllEvents()
        {
            return events;
        }//GetAllEvents

        // Default string used for display/details — derived classes override for richer text
        public override string ToString()
        {
            return $"{Name} ({TypeOfEvent}) - {Date:d}";
        }
    }//class



}//namespace
