using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace event_calendar
{
    internal class Band : Artist
    {
        // Declare class properties with getters and setters
        public string PrimaryGenre { get; set; }
        public string HomeCity { get; set; }
        public Member[] Members { get; set; }

        // Class constructor function
        public Band(string bandName, string genre, string city, Member[] bandMembers)
        {
            Name = bandName;
            PrimaryGenre = genre;
            HomeCity = city;
            Members = bandMembers;
        }
    }
}