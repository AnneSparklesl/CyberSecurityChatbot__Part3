using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

// Part 3 - TaskWindow code behind - controls the task assistant GUI
// handles add , view , delete and mark complete for cybersecurity tasks
// all task data is stored and loaded from MySQL using the TaskManager class

namespace CyberChatbot__Part2
{// start of namespace

    public partial class TaskWindow : Window
    {// start of class

        // global variable - instance of TaskManager to handle all database operations
        private TaskManager taskManager;

        // global variable - stores the current logged in username
        private string currentUser;

        // global variable - tracks the currently selected task id
        private int selectedTaskId = -1;

        // global variable - stores the optional reminder date chosen by user
        private DateTime? chosenReminderDate = null;

        // constructor - receives the username from MainWindow
        public TaskWindow(string username)
        {// start of constructor

            // initialise the XAML components
            InitializeComponent();

            // store the username
            currentUser = username;

            // create an instance of TaskManager
            taskManager = new TaskManager();

            // update the window title with the username
            this.Title = "CYPHER - Task Assistant | " + currentUser;

            // load existing tasks for this user
            LoadTasks();

        }// end of constructor

        // method to load all tasks for the current user from the database
        // called on startup and after any changes
        private void LoadTasks()
        {// start of method LoadTasks

            // clear the listbox first
            lstTasks.Items.Clear();

            // reset the selected task id
            selectedTaskId = -1;

            // get all tasks for this user from the database
            List<CyberTask> tasks = taskManager.GetTasksForUser(currentUser);

            // check if any tasks were found
            if (tasks.Count == 0)
            {// start of if
                lstTasks.Items.Add("No tasks yet! Add your first cybersecurity task.");
            }// end of if
            else
            {// start of else

                // loop through each task and add to the list
                foreach (CyberTask task in tasks)
                {// start of foreach

                    // build the display text for this task
                    string display = BuildTaskDisplayText(task);

                    // add the display text to the listbox
                    lstTasks.Items.Add(display);

                }// end of foreach

            }// end of else

            // update the task count label
            txtTaskCount.Text = " (" + tasks.Count + ")";

            // disable the action buttons - nothing is selected
            btnComplete.IsEnabled = false;
            btnDelete.IsEnabled = false;

            // reset the selected info text
            txtSelectedTask.Text = "Select a task to manage it.";

        }// end of method LoadTasks

        // private method - builds a nicely formatted display string for a task
        private string BuildTaskDisplayText(CyberTask task)
        {// start of method BuildTaskDisplayText

            // start with status icon and title
            string statusIcon = task.IsCompleted ? "[✔]" : "[ ]";
            string display = statusIcon + " [ID:" + task.TaskId + "] " + task.Title;

            // add description on next line indented
            if (!string.IsNullOrEmpty(task.Description))
            {// start of if
                display += "\n     " + task.Description;
            }// end of if

            // add reminder date if one was set
            if (task.ReminderDate.HasValue)
            {// start of if
                display += "\n     Reminder: " + task.ReminderDate.Value.ToString("dd MMM yyyy");
            }// end of if

            return display;

        }// end of method BuildTaskDisplayText

        // event - fires when the reminder checkbox is ticked
        private void chkReminder_Checked(object sender, RoutedEventArgs e)
        {// start of chkReminder_Checked

            // show the reminder date panel
            reminderPanel.Visibility = Visibility.Visible;

        }// end of chkReminder_Checked

        // event - fires when the reminder checkbox is unticked
        private void chkReminder_Unchecked(object sender, RoutedEventArgs e)
        {// start of chkReminder_Unchecked

            // hide the reminder date panel
            reminderPanel.Visibility = Visibility.Collapsed;

            // clear the chosen date
            chosenReminderDate = null;

            // clear the date picker
            dpReminder.SelectedDate = null;

            // clear the display label
            txtReminderDisplay.Text = string.Empty;

        }// end of chkReminder_Unchecked

        // event - fires when the date picker selection changes
        private void dpReminder_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {// start of dpReminder_SelectedDateChanged

            // check if a date was actually selected
            if (dpReminder.SelectedDate.HasValue)
            {// start of if

                // store the selected date
                chosenReminderDate = dpReminder.SelectedDate.Value;

                // show confirmation text
                txtReminderDisplay.Text = "Reminder set for: " + chosenReminderDate.Value.ToString("dd MMM yyyy");

            }// end of if

        }// end of dpReminder_SelectedDateChanged

        // event - quick reminder button - sets reminder to tomorrow
        private void btnRemind1Day_Click(object sender, RoutedEventArgs e)
        {// start of btnRemind1Day_Click

            // set the date picker to tomorrow
            dpReminder.SelectedDate = DateTime.Today.AddDays(1);

        }// end of btnRemind1Day_Click

        // event - quick reminder button - sets reminder to 3 days from now
        private void btnRemind3Days_Click(object sender, RoutedEventArgs e)
        {// start of btnRemind3Days_Click

            // set the date picker to 3 days from today
            dpReminder.SelectedDate = DateTime.Today.AddDays(3);

        }// end of btnRemind3Days_Click

        // event - quick reminder button - sets reminder to 7 days from now
        private void btnRemind7Days_Click(object sender, RoutedEventArgs e)
        {// start of btnRemind7Days_Click

            // set the date picker to 7 days from today
            dpReminder.SelectedDate = DateTime.Today.AddDays(7);

        }// end of btnRemind7Days_Click

        // event - fires when the Add Task button is clicked
        private void btnAddTask_Click(object sender, RoutedEventArgs e)
        {// start of btnAddTask_Click

            // get the title from the input box
            string title = txtTaskTitle.Text.Trim();

            // validate - title cannot be empty
            if (string.IsNullOrEmpty(title))
            {// start of if
                txtFormStatus.Text = "Please enter a task title.";
                txtFormStatus.Foreground = System.Windows.Media.Brushes.OrangeRed;
                return;
            }// end of if

            // get the description - it is optional
            string description = txtTaskDesc.Text.Trim();

            // if no description was entered use a default one
            if (string.IsNullOrEmpty(description))
            {// start of if
                description = "No description provided.";
            }// end of if

            // create a new CyberTask object
            CyberTask newTask = new CyberTask();

            // fill in the task details
            newTask.Title = title;
            newTask.Description = description;
            newTask.Username = currentUser;
            newTask.IsCompleted = false;

            // set the reminder date if one was chosen
            if (chkReminder.IsChecked == true && chosenReminderDate.HasValue)
            {// start of if
                newTask.ReminderDate = chosenReminderDate;
            }// end of if
            else
            {// start of else
                newTask.ReminderDate = null;
            }// end of else

            // try to save the task to the database
            bool success = taskManager.AddTask(newTask);

            if (success)
            {// start of if

                // show success message in green
                txtFormStatus.Foreground = System.Windows.Media.Brushes.LimeGreen;

                // build a feedback message
                if (newTask.ReminderDate.HasValue)
                {// start of if
                    txtFormStatus.Text = "Task added! Reminder set for " + newTask.ReminderDate.Value.ToString("dd MMM yyyy") + ".";
                }// end of if
                else
                {// start of else
                    txtFormStatus.Text = "Task '" + title + "' added successfully!";
                }// end of else

                // clear the form inputs
                txtTaskTitle.Text = string.Empty;
                txtTaskDesc.Text = string.Empty;
                chkReminder.IsChecked = false;
                chosenReminderDate = null;
                dpReminder.SelectedDate = null;
                txtReminderDisplay.Text = string.Empty;

                // refresh the task list to show the new task
                LoadTasks();

            }// end of if
            else
            {// start of else

                // show error message in red
                txtFormStatus.Foreground = System.Windows.Media.Brushes.OrangeRed;
                txtFormStatus.Text = "Could not save task. Check your database connection.";

            }// end of else

        }// end of btnAddTask_Click

        // event - fires when the user selects a task in the list
        private void lstTasks_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {// start of lstTasks_SelectionChanged

            // check if something is actually selected
            if (lstTasks.SelectedIndex >= 0)
            {// start of if

                // get the selected display text
                string selectedText = lstTasks.SelectedItem as string;

                // check if it is the empty message
                if (selectedText != null && selectedText.StartsWith("No tasks"))
                {// start of if
                    // do nothing - nothing real selected
                    return;
                }// end of if

                // try to extract the task id from the display text
                // format is [✔] [ID:X] or [ ] [ID:X]
                try
                {// start of try

                    // find the ID: part in the text
                    int idStart = selectedText.IndexOf("[ID:") + 4;
                    int idEnd = selectedText.IndexOf("]", idStart);
                    string idString = selectedText.Substring(idStart, idEnd - idStart);

                    // parse the id
                    selectedTaskId = int.Parse(idString);

                    // enable the action buttons
                    btnComplete.IsEnabled = true;
                    btnDelete.IsEnabled = true;

                    // show which task is selected
                    txtSelectedTask.Text = "Selected task ID: " + selectedTaskId;
                    txtActionStatus.Text = string.Empty;

                }// end of try
                catch
                {// start of catch
                    // parsing failed - reset
                    selectedTaskId = -1;
                    btnComplete.IsEnabled = false;
                    btnDelete.IsEnabled = false;
                }// end of catch

            }// end of if
            else
            {// start of else

                // nothing selected - disable buttons
                selectedTaskId = -1;
                btnComplete.IsEnabled = false;
                btnDelete.IsEnabled = false;
                txtSelectedTask.Text = "Select a task to manage it.";

            }// end of else

        }// end of lstTasks_SelectionChanged

        // event - fires when Mark Complete button is clicked
        private void btnComplete_Click(object sender, RoutedEventArgs e)
        {// start of btnComplete_Click

            // check a task is selected
            if (selectedTaskId == -1)
            {// start of if
                txtActionStatus.Text = "No task selected.";
                return;
            }// end of if

            // ask the user to confirm
            MessageBoxResult confirm = MessageBox.Show(
                "Mark task ID " + selectedTaskId + " as completed?",
                "Confirm Complete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            // only proceed if user clicked yes
            if (confirm == MessageBoxResult.Yes)
            {// start of if

                // call the task manager to update the database
                bool success = taskManager.MarkTaskCompleted(selectedTaskId);

                if (success)
                {// start of if

                    // show success in green
                    txtActionStatus.Foreground = System.Windows.Media.Brushes.LimeGreen;
                    txtActionStatus.Text = "Task " + selectedTaskId + " marked as completed!";

                    // refresh the task list
                    LoadTasks();

                }// end of if
                else
                {// start of else

                    // show error in red
                    txtActionStatus.Foreground = System.Windows.Media.Brushes.OrangeRed;
                    txtActionStatus.Text = "Could not update task. Check your database connection.";

                }// end of else

            }// end of if

        }// end of btnComplete_Click

        // event - fires when Delete Task button is clicked
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {// start of btnDelete_Click

            // check a task is selected
            if (selectedTaskId == -1)
            {// start of if
                txtActionStatus.Text = "No task selected.";
                return;
            }// end of if

            // ask the user to confirm deletion - this cannot be undone
            MessageBoxResult confirm = MessageBox.Show(
                "Delete task ID " + selectedTaskId + "? This cannot be undone.",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            // only proceed if user clicked yes
            if (confirm == MessageBoxResult.Yes)
            {// start of if

                // call the task manager to delete from the database
                bool success = taskManager.DeleteTask(selectedTaskId);

                if (success)
                {// start of if

                    // show success in green
                    txtActionStatus.Foreground = System.Windows.Media.Brushes.LimeGreen;
                    txtActionStatus.Text = "Task " + selectedTaskId + " deleted successfully!";

                    // refresh the task list
                    LoadTasks();

                }// end of if
                else
                {// start of else

                    // show error in red
                    txtActionStatus.Foreground = System.Windows.Media.Brushes.OrangeRed;
                    txtActionStatus.Text = "Could not delete task. Check your database connection.";

                }// end of else

            }// end of if

        }// end of btnDelete_Click

        // event - fires when the Refresh button is clicked
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {// start of btnRefresh_Click

            // reload the task list from the database
            LoadTasks();

            // show confirmation
            txtActionStatus.Foreground = System.Windows.Media.Brushes.LimeGreen;
            txtActionStatus.Text = "Task list refreshed!";

        }// end of btnRefresh_Click

    }// end of class

}// end of namespace
