using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

// ChatMessage class - represents one single message in the chat ListView
// every message displayed in the chat is a ChatMessage object
namespace CyberChatbot__Part2
{// start of namespace
    public class ChatMessage
    {// start of class

        // property to store the message text
        public string Message { get; set; }

        // property to store the message colour
        public Brush MessageColor { get; set; }

        // property to check if this is a bot message
        public bool IsBot { get; set; }

        // property to control bot bubble visibility
        public Visibility BotVisibility
        {// start of property
            get
            {// start of get
                // show bot bubble if IsBot is true
                return IsBot ? Visibility.Visible : Visibility.Collapsed;
            }// end of get
        }// end of property

        // property to control user bubble visibility
        public Visibility UserVisibility
        {// start of property
            get
            {// start of get
                // show user bubble if IsBot is false
                return IsBot ? Visibility.Collapsed : Visibility.Visible;
            }// end of get
        }// end of property

    }// end of class
}// end of namespace