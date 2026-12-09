using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;
namespace DVLD.Global_Classes
{
    public class Logger
    {

        private static string App = "DVDl";
        private void exitAppSource()
        {
            if (!EventLog.Exists(App))
            {

                EventLog.CreateEventSource(App, "Application");
                
            }

           
         
        }

               
         public static void  eventLoge( string  typeEvent,string error)
        {

            if (!EventLog.Exists(App))
            {

                EventLog.CreateEventSource(App, "Application");


               EventLog.WriteEntry(App, error);
            }


        }

    }

}
