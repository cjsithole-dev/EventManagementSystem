using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EventManagementSystem
{
    public class CSeminar : CEvent
    {
        public string Topic { get; private set; }
        public string OrganiserInstructor { get; private set; }

        public CSeminar(string name, DateTime date, string topic, string organiser)
            : base(name, date, EventType.Seminar)
        {
            if (string.IsNullOrWhiteSpace(topic))
                throw new ArgumentException("Topic must be provided.", nameof(topic));
            if (string.IsNullOrWhiteSpace(organiser))
                throw new ArgumentException("Organiser must be provided.", nameof(organiser));

            Topic = topic;
            OrganiserInstructor = organiser;
        }

        public override string ToString()
        {
            return $"{Name} (Seminar)\nDate: {Date:d}\nTopic: {Topic}\nOrganiser: {OrganiserInstructor}";
        }

    }//class
}//namespace