using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// ascii_display class - returns the CYPHER ASCII logo as a string for WPF display
namespace CyberChatbot__Part2
{// start of namespace
    public class ascii_display
    {// start of class

        // method to return the ASCII logo as a string
        public string getLogo()
        {// start of method getLogo

            // return the ASCII art logo as a string
            return @"
  ██████╗██╗   ██╗██████╗ ██╗  ██╗███████╗██████╗ 
 ██╔════╝╚██╗ ██╔╝██╔══██╗██║  ██║██╔════╝██╔══██╗
 ██║      ╚████╔╝ ██████╔╝███████║█████╗  ██████╔╝
 ██║       ╚██╔╝  ██╔═══╝ ██╔══██║██╔══╝  ██╔══██╗
 ╚██████╗   ██║   ██║     ██║  ██║███████╗██║  ██║
  ╚═════╝   ╚═╝   ╚═╝     ╚═╝  ╚═╝╚══════╝╚═╝  ╚═╝
  
  [ Cybersecurity Your Personal Helper & Education Resource ]
  [ Keeping You Safe Online, One Tip At A Time             ]";

        }// end of method getLogo

    }// end of class
}// end of namespace