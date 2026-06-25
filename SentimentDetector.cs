using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// SentimentDetector class - detects the user's emotional tone and returns an empathetic response
namespace CyberChatbot__Part2
{// start of namespace
    public class SentimentDetector
    {// start of class

        // constructor
        public SentimentDetector()
        {// start of constructor
        }// end of constructor

        // method to detect sentiment in the user input and return an appropriate response
        // returns empty string if no sentiment is detected
        public string DetectSentiment(string input)
        {// start of method DetectSentiment

            // check for worried sentiment
            if (input.Contains("worried") || input.Contains("scared") || input.Contains("nervous") || input.Contains("afraid"))
            {// start of if
                return "It is completely understandable to feel that way. Cyber threats can be very concerning.\nThe good news is that with the right knowledge you can protect yourself effectively.\nLet me share some tips to help you stay safe.";
            }// end of if

            // check for frustrated sentiment
            if (input.Contains("frustrated") || input.Contains("annoyed") || input.Contains("angry") || input.Contains("confused"))
            {// start of if
                return "I understand your frustration. Cybersecurity can feel overwhelming at times.\nLet me try to explain things more clearly so you feel more confident and in control.";
            }// end of if

            // check for curious sentiment
            if (input.Contains("curious") || input.Contains("wondering"))
            {// start of if
                return "I love your curiosity! Wanting to learn about cybersecurity is the first step to staying safe online.\nHere is what you should know.";
            }// end of if

            // check for happy sentiment
            if (input.Contains("happy") || input.Contains("excited") || input.Contains("great") || input.Contains("awesome"))
            {// start of if
                return "That is wonderful to hear! Your positive attitude will help you stay motivated about cybersecurity.\nLet me keep that energy going with some useful tips.";
            }// end of if

            // check for overwhelmed sentiment
            if (input.Contains("overwhelmed") || input.Contains("too much") || input.Contains("dont understand") || input.Contains("don't understand") || input.Contains("lost"))
            {// start of if
                return "Do not worry, we can take this one step at a time.\nCybersecurity does not have to be complicated. I am here to guide you through it simply and clearly.";
            }// end of if

            // return empty string if no sentiment detected
            return string.Empty;

        }// end of method DetectSentiment

    }// end of class
}// end of namespace
