using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace event_calendar
{
    // Singleton class used to manage moving between menus of the application
    public sealed class MenuManager
    {
        // Variable declaration to store a reference to this singleton
        private static MenuManager instance = null;

        public MainMenu mainMenu;

        // Constructor that cannot be called by other classes
        private MenuManager() 
        {
            
        }

        // Retrieve the singleton instance, creating it if it hasn't already been created
        public static MenuManager Instance
        {
            get 
            {
                if (instance == null)
                {
                    instance = new MenuManager();
                }
                return instance;
            }
        }
    }
}
