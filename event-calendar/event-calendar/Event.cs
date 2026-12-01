using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace event_calendar
{
    internal class Event
    {
        // Declare class properties with getters and setters
        public bool AgeRestriction { get; set; }
        public float TicketPrice { get; set; }
        public string Date { get; set; }
        public Venue Location { get; set; }
        public Artist[] Performers { get; set; }

        // Class constructor function
        public Event(string date, Venue location, Artist[] performers, float ticketPrice, bool ageRestricted)
        {
            Date = date;
            Location = location;
            Performers = performers;
            TicketPrice = ticketPrice;
            AgeRestriction = ageRestricted;
        }
    }
}
