using System;
using System.Collections.Generic;

// Part 3 - QuizQuestion class - represents a single cybersecurity quiz question
// stores the question text , answer options , correct answer and explanation

namespace CyberChatbot__Part2
{// start of namespace

    public class QuizQuestion
    {// start of class

        // property - the question text shown to the user
        public string QuestionText { get; set; }

        // property - list of answer options
        // for multiple choice this has 4 options A B C D
        // for true false this has 2 options True and False
        public List<string> Options { get; set; }

        // property - the correct answer e.g. "A" or "True"
        public string CorrectAnswer { get; set; }

        // property - brief explanation shown after answering
        // reinforces the cybersecurity concept
        public string Explanation { get; set; }

        // property - tracks the question type
        // "MC" for multiple choice , "TF" for true or false
        public string QuestionType { get; set; }

        // constructor - initialises the options list
        public QuizQuestion()
        {// start of constructor

            // create an empty list ready to hold the options
            Options = new List<string>();

        }// end of constructor

    }// end of class

}// end of namespace
