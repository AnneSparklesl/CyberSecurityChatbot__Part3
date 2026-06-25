using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

// Returning user recognition added
// Part 3 - Task Assistant button and Activity Log button added

// MainWindow class - controls the GUI and connects all chatbot classes together
namespace CyberChatbot__Part2
{// start of namespace
    public partial class MainWindow : Window
    {// start of class

        // global variable - create an instance of the ChatBot class
        private ChatBot chatBot;

        // constructor - runs when the window opens
        public MainWindow()
        {// start of constructor
            InitializeComponent();

            // play the voice greeting when app starts
            // called in constructor like class notes showed us
            new greet_voice();

        }// end of constructor

        // window loaded event - runs after the window is fully loaded
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {// start of Window_Loaded

            // create an instance of ascii_display
            ascii_display logo = new ascii_display();

            // display the ASCII logo text in the logo screen textblock
            txtLogo.Text = logo.getLogo();

        }// end of Window_Loaded

        // start button click - moves from logo screen to username screen
        private void btnStart_Click(object sender, RoutedEventArgs e)
        {// start of btnStart_Click

            // hide logo grid
            logo_grid.Visibility = Visibility.Hidden;

            // show username grid
            username_grid.Visibility = Visibility.Visible;

            // focus the textbox so user can type immediately
            txtUsername.Focus();

        }// end of btnStart_Click

        // key down event on username textbox - allows pressing Enter to submit
        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {// start of txtUsername_KeyDown

            // check if Enter key was pressed
            if (e.Key == Key.Enter)
            {// start of if
                // call the submit name method
                SubmitName();
            }// end of if

        }// end of txtUsername_KeyDown

        // submit button click event
        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {// start of btnSubmit_Click

            // call the submit name method
            SubmitName();

        }// end of btnSubmit_Click

        // method to validate and submit the username
        private void SubmitName()
        {// start of SubmitName

            // get the name the user typed
            string name = txtUsername.Text.Trim();

            // check if the name is empty
            if (string.IsNullOrEmpty(name))
            {// start of if
                // show error message
                txtNameError.Text = "Please enter your name to continue!";
                return;
            }// end of if

            // clear any error message
            txtNameError.Text = string.Empty;

            // create an instance of Memory to check if returning user
            Memory memory = new Memory();

            // check if the user has visited before
            bool isReturning = memory.IsReturningUser(name);

            // create the chatbot with the username
            chatBot = new ChatBot(name);

            // update the header with the username
            txtHeader.Text = "CYPHER AI  |  " + name;

            // hide the username grid
            username_grid.Visibility = Visibility.Hidden;

            // show the chat grid
            chat_grid.Visibility = Visibility.Visible;

            // display different welcome based on new or returning user
            if (isReturning)
            {// start of if

                // welcome back message for returning user
                AddBotMessage("Welcome back " + name + "! Great to see you again.");
                AddBotMessage("I remember you! Ask me anything about cybersecurity.");

                // check if they have saved interests from before
                string interests = memory.GetInterests(name);

                // if interests exist remind them
                if (!string.IsNullOrEmpty(interests))
                {// start of if
                    AddBotMessage("Last time you were interested in " + interests + ". Want to continue from there?");
                }// end of if

            }// end of if
            else
            {// start of else

                // welcome message for new user
                AddBotMessage("Hello " + name + "! I am CYPHER your Cybersecurity Assistant.");
                AddBotMessage("You can ask me about passwords, phishing, scams, privacy, malware, vpn, firewall, 2fa and more!");

                // Part 3 - updated welcome message to mention new features
                AddBotMessage("NEW in Part 3: Use the ✅ Tasks button to manage your cybersecurity to-do list! Type 'menu' for all commands.");

            }// end of else

            // focus the input box
            txtInput.Focus();

        }// end of SubmitName

        // key down event on chat input - allows pressing Enter to send
        private void txtInput_KeyDown(object sender, KeyEventArgs e)
        {// start of txtInput_KeyDown

            // check if Enter key was pressed
            if (e.Key == Key.Enter)
            {// start of if
                // call the send message method
                SendMessage();
            }// end of if

        }// end of txtInput_KeyDown

        // send button click event
        private void btnSend_Click(object sender, RoutedEventArgs e)
        {// start of btnSend_Click

            // call the send message method
            SendMessage();

        }// end of btnSend_Click

        // random tip button click event
        private void btnRandomTip_Click(object sender, RoutedEventArgs e)
        {// start of btnRandomTip_Click

            // get a random tip from the chatbot
            string tip = chatBot.GetRandomTip();

            // display the tip
            AddBotMessage(tip);

            // scroll to the bottom
            lstChat.ScrollIntoView(lstChat.Items[lstChat.Items.Count - 1]);

        }// end of btnRandomTip_Click

        // clear chat button click event
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {// start of btnClear_Click

            // clear all messages from the ListView
            lstChat.Items.Clear();

            // add confirmation message
            AddBotMessage("Chat cleared! How can I help you stay safe today?");

        }// end of btnClear_Click

        // menu button click event
        private void btnMenu_Click(object sender, RoutedEventArgs e)
        {// start of btnMenu_Click

            // get the menu from chatbot and display it
            string menu = chatBot.GetMenu();

            // display the menu
            AddBotMessage(menu);

            // scroll to the bottom
            lstChat.ScrollIntoView(lstChat.Items[lstChat.Items.Count - 1]);

        }// end of btnMenu_Click

        // Part 3 - task assistant button click event - opens the TaskWindow
        private void btnTasks_Click(object sender, RoutedEventArgs e)
        {// start of btnTasks_Click

            // get the current username from the header text
            // the header is formatted as "CYPHER AI  |  username"
            string username = txtHeader.Text.Replace("CYPHER AI  |  ", "").Trim();

            // create a new TaskWindow and pass the username
            TaskWindow taskWindow = new TaskWindow(username);

            // open the task window - ShowDialog keeps it on top
            taskWindow.ShowDialog();

            // after closing the task window confirm to the user
            AddBotMessage("Task Assistant closed. Your tasks are saved in the database!");

            // scroll to bottom
            if (lstChat.Items.Count > 0)
            {// start of if
                lstChat.ScrollIntoView(lstChat.Items[lstChat.Items.Count - 1]);
            }// end of if

        }// end of btnTasks_Click

        // Part 3 - quiz button click event - opens the QuizWindow
        private void btnQuiz_Click(object sender, RoutedEventArgs e)
        {// start of btnQuiz_Click

            // log the quiz start in the chatbot activity log
            chatBot.LogQuizActivity("Quiz started by " + txtHeader.Text.Replace("CYPHER AI  |  ", "").Trim() + ".");

            // create a new QuizWindow instance
            QuizWindow quizWindow = new QuizWindow();

            // open the quiz window on top
            quizWindow.ShowDialog();

            // after closing - log the final score if quiz was completed
            if (!string.IsNullOrEmpty(quizWindow.FinalScoreSummary))
            {// start of if
                chatBot.LogQuizActivity(quizWindow.FinalScoreSummary);
            }// end of if

            // confirm to the user in chat
            AddBotMessage("Quiz finished! Chat with me about any topics you found tricky.");

            // scroll to bottom
            if (lstChat.Items.Count > 0)
            {// start of if
                lstChat.ScrollIntoView(lstChat.Items[lstChat.Items.Count - 1]);
            }// end of if

        }// end of btnQuiz_Click

        // Part 3 - activity log button click event - shows the log in chat
        private void btnActivityLog_Click(object sender, RoutedEventArgs e)
        {// start of btnActivityLog_Click

            // get the activity log from the chatbot
            string log = chatBot.GetActivityLog();

            // display it as a bot message in the chat
            AddBotMessage(log);

            // scroll to bottom
            lstChat.ScrollIntoView(lstChat.Items[lstChat.Items.Count - 1]);

        }// end of btnActivityLog_Click

        // method to handle sending a message
        private void SendMessage()
        {// start of SendMessage

            // get the text the user typed
            string userInput = txtInput.Text.Trim();

            // check if the input is empty
            if (string.IsNullOrEmpty(userInput))
            {// start of if
                return;
            }// end of if

            // display the user message on the right side
            AddUserMessage("You : " + userInput);

            // get the response from the chatbot
            string response = chatBot.GetResponse(userInput);

            // display the bot response on the left side
            AddBotMessage(response);

            // clear the input box
            txtInput.Text = string.Empty;

            // scroll to the bottom of the chat
            lstChat.ScrollIntoView(lstChat.Items[lstChat.Items.Count - 1]);

        }// end of SendMessage

        // method to add a bot message - appears on LEFT side
        private void AddBotMessage(string message)
        {// start of AddBotMessage

            // create a new ChatMessage object
            ChatMessage chatMessage = new ChatMessage();

            // set the message text
            chatMessage.Message = message;

            // set as bot message
            chatMessage.IsBot = true;

            // add to the ListView
            lstChat.Items.Add(chatMessage);

        }// end of AddBotMessage

        // method to add a user message - appears on RIGHT side
        private void AddUserMessage(string message)
        {// start of AddUserMessage

            // create a new ChatMessage object
            ChatMessage chatMessage = new ChatMessage();

            // set the message text
            chatMessage.Message = message;

            // set as user message
            chatMessage.IsBot = false;

            // add to the ListView
            lstChat.Items.Add(chatMessage);

        }// end of AddUserMessage

    }// end of class
}// end of namespace