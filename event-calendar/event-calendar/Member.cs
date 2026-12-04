using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace event_calendar
{
    internal class Member : Artist
    {
        // Declare class properties with getters and setters
        public string PrimaryInstrument { get; set; }
        public Band[] Bands { get; set; }

        // Class constructor function
        public Member(string memberName, string instrument, Band[] bands) 
        { 
            Name = memberName;
            PrimaryInstrument = instrument;
            Bands = bands;
        }
    }
}
