using System;

// Part 3 - CyberTask class - represents a single cybersecurity task stored in the database
// each task has an id , title , description , reminder date , and completed status

namespace CyberChatbot__Part2
{// start of namespace

    public class CyberTask
    {// start of class

        // property - unique id from the database (auto increment)
        public int TaskId { get; set; }

        // property - short title of the task e.g. "Enable 2FA"
        public string Title { get; set; }

        // property - longer description of what the task involves
        public string Description { get; set; }

        // property - optional reminder date chosen by the user
        // stored as nullable so tasks without reminders have null
        public DateTime? ReminderDate { get; set; }

        // property - tracks if the task is done or not
        // false = pending , true = completed
        public bool IsCompleted { get; set; }

        // property - username of who owns this task
        public string Username { get; set; }

        // constructor - default empty constructor
        public CyberTask()
        {// start of constructor

            // set default values
            IsCompleted = false;
            ReminderDate = null;

        }// end of constructor

        // method - returns a formatted string for display in the task list
        // shows the title , description , reminder and status
        public string GetDisplayText()
        {// start of method GetDisplayText

            // build the display string
            string display = "[" + TaskId + "] " + Title;

            // add description on next line
            display += "\n    " + Description;

            // add reminder if one was set
            if (ReminderDate.HasValue)
            {// start of if
                display += "\n    Reminder: " + ReminderDate.Value.ToString("dd MMM yyyy");
            }// end of if
            else
            {// start of else
                display += "\n    Reminder: None";
            }// end of else

            // add completed status
            if (IsCompleted)
            {// start of if
                display += "\n    Status: Completed";
            }// end of if
            else
            {// start of else
                display += "\n    Status: Pending";
            }// end of else

            return display;

        }// end of method GetDisplayText

    }// end of class

}// end of namespace
