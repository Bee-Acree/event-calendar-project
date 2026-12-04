using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace event_calendar
{
    internal class Venue
    {
        // Declare class properties with getters and setters
        public bool AgeRestriction { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }

        // Class constructor function
        public Venue(string name, string address, bool ageRestricted) 
        {
            Name = name;
            Address = address;
            AgeRestriction = ageRestricted;
        }
    }
}
