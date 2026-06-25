using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// ChatBot updated with delegate pattern
// Part 3 - added NLP task detection and activity log to the delegate chain

// ChatBot class - the brain of CYPHER , handles all responses , memory , sentiment and keyword detection
namespace CyberChatbot__Part2
{// start of namespace

    // delegate declaration - defines a method signature for response handlers
    // this delegate is used to handle different types of responses
    public delegate string ResponseHandler(string input);

    public class ChatBot
    {// start of class

        // global variable - stores the user's name
        private string userName = string.Empty;

        // global variable - tracks the last topic discussed for conversation flow
        private string lastTopic = string.Empty;

        // global variable - tracks message count for auto interest reminder
        private int messageCount = 0;

        // global variable - create an instance of the Memory class
        private Memory memory = new Memory();

        // global variable - create an instance of the SentimentDetector class
        private SentimentDetector sentiment = new SentimentDetector();

        // global variable - Random object for random responses
        private Random random = new Random();

        // global variable - dictionary to store keyword responses
        // each keyword maps to a LIST of responses for variety
        private Dictionary<string, List<string>> keywordResponses = new Dictionary<string, List<string>>();

        // global variable - ignore words list like the lecturer showed
        private List<string> ignoreWords = new List<string>();

        // global variable - delegate instance to handle responses
        // the delegate chains multiple response handlers together
        private ResponseHandler responseChain;

        // Part 3 - global variable - activity log stored as a list with timestamps
        // stores the last 10 actions taken by the bot
        private List<string> activityLog = new List<string>();

        // Part 3 - global variable - TaskManager instance for NLP task handling
        private TaskManager taskManager;

        // Part 3 - global variable - tracks if bot is waiting for reminder input
        // used for the conversational task flow
        private bool waitingForReminder = false;

        // Part 3 - global variable - stores the last task that was added via NLP
        // used to link a follow up reminder to the right task
        private string lastAddedTaskTitle = string.Empty;

        // constructor - receives the username from MainWindow
        public ChatBot(string name)
        {// start of constructor

            // store the username
            userName = name;

            // store the name in memory
            memory.StoreMemory("name", userName);

            // save name to file
            memory.SaveUserName(userName);

            // call the method to load all keyword responses
            LoadKeywordResponses();

            // call the method to load ignore words
            LoadIgnoreWords();

            // Part 3 - create the task manager instance for DB operations
            taskManager = new TaskManager();

            // set up the delegate chain
            // each method is added to the chain and called in order
            // this is the delegate pattern - chaining response handlers
            responseChain = HandleSentiment;
            responseChain += HandleConversationFlow;
            responseChain += HandleMemoryRecall;
            responseChain += HandleInterestStorage;

            // Part 3 - added task and activity log NLP handlers to the chain
            responseChain += HandleTaskNLP;
            responseChain += HandleActivityLog;
            responseChain += HandleQuizNLP;

            responseChain += HandleKeywords;
            responseChain += HandleGeneralQuestions;

        }// end of constructor

        // Part 3 - public method to log quiz activity - called from MainWindow
        public void LogQuizActivity(string action)
        {// start of method LogQuizActivity

            // call the private log method
            LogActivity(action);

        }// end of method LogQuizActivity

        // Part 3 - private method to add an entry to the activity log with a timestamp
        // keeps only the last 10 entries to stay concise
        private void LogActivity(string action)
        {// start of method LogActivity

            // create the log entry with current timestamp
            string entry = "[" + DateTime.Now.ToString("HH:mm dd/MM") + "] " + action;

            // add to the log list
            activityLog.Add(entry);

            // keep only the last 10 entries
            if (activityLog.Count > 10)
            {// start of if
                // remove the oldest entry at index 0
                activityLog.RemoveAt(0);
            }// end of if

        }// end of method LogActivity

        // Part 3 - public method to get the full activity log as a formatted string
        // called by MainWindow when user asks for the log
        public string GetActivityLog()
        {// start of method GetActivityLog

            // check if there are any entries
            if (activityLog.Count == 0)
            {// start of if
                return "No activity recorded yet " + userName + ". Start chatting, adding tasks or taking the quiz to see your log!";
            }// end of if

            // build the log display string
            StringBuilder log = new StringBuilder();
            log.AppendLine("Here is a summary of recent actions:");
            log.AppendLine("========================================");

            // loop through each log entry and add a numbered line
            for (int i = 0; i < activityLog.Count; i++)
            {// start of for loop
                log.AppendLine((i + 1) + ". " + activityLog[i]);
            }// end of for loop

            return log.ToString();

        }// end of method GetActivityLog

        // Part 3 - delegate handler - detects NLP task-related phrases and handles them
        // this is the NLP simulation - detects varied phrasings for adding tasks and reminders
        private string HandleTaskNLP(string input)
        {// start of method HandleTaskNLP

            // check if we are waiting for a reminder response from a previous task add
            if (waitingForReminder)
            {// start of if

                // reset the waiting flag
                waitingForReminder = false;

                // check if the user said yes to a reminder
                if (input.Contains("yes") || input.Contains("remind") || input.Contains("sure") || input.Contains("ok"))
                {// start of if

                    // look for a number in the input like "3 days" or "tomorrow"
                    string reminderText = string.Empty;

                    if (input.Contains("tomorrow") || input.Contains("1 day"))
                    {// start of if
                        reminderText = "tomorrow";
                    }// end of if
                    else if (input.Contains("3 day"))
                    {// start of else if
                        reminderText = "in 3 days";
                    }// end of else if
                    else if (input.Contains("7 day") || input.Contains("week"))
                    {// start of else if
                        reminderText = "in 7 days";
                    }// end of else if
                    else
                    {// start of else
                        reminderText = "soon";
                    }// end of else

                    // log the reminder activity
                    LogActivity("Reminder set for task '" + lastAddedTaskTitle + "' " + reminderText + ".");

                    return "Got it! I will remind you about '" + lastAddedTaskTitle + "' " + reminderText + ". Open the Task Assistant to set an exact date.";

                }// end of if
                else
                {// start of else

                    // user said no to reminder
                    return "No reminder set for '" + lastAddedTaskTitle + "'. You can always open the Task Assistant to add one later!";

                }// end of else

            }// end of if

            // ------- NLP DETECTION - varied phrasings -------

            // detect "add task" intent - many different ways user might say it
            if (input.Contains("add task") || input.Contains("new task") ||
                input.Contains("create task") || input.Contains("add a task") ||
                input.Contains("make a task") || input.Contains("i need to") ||
                input.Contains("i want to") || input.Contains("i should") ||
                input.Contains("can you add") || input.Contains("please add") ||
                input.Contains("set up") || input.Contains("enable") && (input.Contains("2fa") || input.Contains("authentication")))
            {// start of if

                // extract the task title from the input
                // remove the command words to get the actual task name
                string taskTitle = input
                    .Replace("add task", "")
                    .Replace("add a task", "")
                    .Replace("new task", "")
                    .Replace("create task", "")
                    .Replace("make a task", "")
                    .Replace("i need to", "")
                    .Replace("please", "")
                    .Replace("can you", "")
                    .Trim();

                // capitalise the first letter of the task title
                if (!string.IsNullOrEmpty(taskTitle))
                {// start of if
                    taskTitle = char.ToUpper(taskTitle[0]) + taskTitle.Substring(1);
                }// end of if
                else
                {// start of else
                    // generic fallback title if nothing was extracted
                    taskTitle = "New Cybersecurity Task";
                }// end of else

                // create a new task object
                CyberTask newTask = new CyberTask();
                newTask.Title = taskTitle;
                newTask.Description = "Added via chat by " + userName;
                newTask.Username = userName;
                newTask.IsCompleted = false;
                newTask.ReminderDate = null;

                // try to save the task to the database
                bool saved = taskManager.AddTask(newTask);

                if (saved)
                {// start of if

                    // store the task title for the follow up reminder question
                    lastAddedTaskTitle = taskTitle;

                    // set the flag to wait for reminder response
                    waitingForReminder = true;

                    // log the activity
                    LogActivity("Task added via chat: '" + taskTitle + "'");

                    return "Task added: '" + taskTitle + "'. Would you like a reminder for this task? (Yes / No)";

                }// end of if
                else
                {// start of else
                    return "I could not save the task right now. Please open the Task Assistant directly to add it.";
                }// end of else

            }// end of if

            // detect "view tasks" intent - many phrasings
            if (input.Contains("view task") || input.Contains("show task") ||
                input.Contains("list task") || input.Contains("my task") ||
                input.Contains("what tasks") || input.Contains("show my task"))
            {// start of if

                // get all tasks for this user from the database
                List<CyberTask> tasks = taskManager.GetTasksForUser(userName);

                // log the activity
                LogActivity("Viewed task list via chat.");

                // check if any tasks exist
                if (tasks.Count == 0)
                {// start of if
                    return "You have no tasks yet " + userName + "! Type 'add task' followed by the task name, or open the Task Assistant.";
                }// end of if

                // build the task list as a string
                StringBuilder taskList = new StringBuilder();
                taskList.AppendLine("Here are your tasks " + userName + ":");
                taskList.AppendLine("========================================");

                // loop through tasks and add each one
                foreach (CyberTask t in tasks)
                {// start of foreach
                    string status = t.IsCompleted ? "[✔]" : "[ ]";
                    taskList.AppendLine(status + " " + t.Title);
                    if (t.ReminderDate.HasValue)
                    {// start of if
                        taskList.AppendLine("     Reminder: " + t.ReminderDate.Value.ToString("dd MMM yyyy"));
                    }// end of if
                }// end of foreach

                taskList.AppendLine("========================================");
                taskList.AppendLine("Open Task Assistant to manage these tasks.");

                return taskList.ToString();

            }// end of if

            // detect "remind me" intent - set a reminder via chat
            if (input.Contains("remind me") || input.Contains("set reminder") || input.Contains("set a reminder"))
            {// start of if

                // extract what they want to be reminded about
                string reminderTopic = input
                    .Replace("remind me to", "")
                    .Replace("remind me about", "")
                    .Replace("remind me", "")
                    .Replace("set reminder for", "")
                    .Replace("set a reminder for", "")
                    .Replace("set a reminder to", "")
                    .Trim();

                // capitalise first letter
                if (!string.IsNullOrEmpty(reminderTopic))
                {// start of if
                    reminderTopic = char.ToUpper(reminderTopic[0]) + reminderTopic.Substring(1);
                }// end of if

                // create a task with this reminder topic
                CyberTask reminderTask = new CyberTask();
                reminderTask.Title = "Reminder: " + reminderTopic;
                reminderTask.Description = "Reminder set via chat by " + userName;
                reminderTask.Username = userName;
                reminderTask.IsCompleted = false;

                // check if a time frame was mentioned
                if (input.Contains("tomorrow"))
                {// start of if
                    reminderTask.ReminderDate = DateTime.Today.AddDays(1);
                }// end of if
                else if (input.Contains("3 day"))
                {// start of else if
                    reminderTask.ReminderDate = DateTime.Today.AddDays(3);
                }// end of else if
                else if (input.Contains("7 day") || input.Contains("week"))
                {// start of else if
                    reminderTask.ReminderDate = DateTime.Today.AddDays(7);
                }// end of else if
                else
                {// start of else
                    reminderTask.ReminderDate = null;
                }// end of else

                // save to database
                bool saved = taskManager.AddTask(reminderTask);

                if (saved)
                {// start of if

                    // log the activity
                    LogActivity("Reminder task added: '" + reminderTask.Title + "'");

                    // build response
                    if (reminderTask.ReminderDate.HasValue)
                    {// start of if
                        return "Reminder set for '" + reminderTopic + "' on " + reminderTask.ReminderDate.Value.ToString("dd MMM yyyy") + ".";
                    }// end of if
                    else
                    {// start of else
                        return "Reminder added for '" + reminderTopic + "'. Open the Task Assistant to set an exact date!";
                    }// end of else

                }// end of if
                else
                {// start of else
                    return "Could not save reminder. Please open the Task Assistant to add it manually.";
                }// end of else

            }// end of if

            // no task NLP matched - return empty to pass to next handler
            return string.Empty;

        }// end of method HandleTaskNLP

        // Part 3 - delegate handler - detects quiz related phrases from the chat
        private string HandleQuizNLP(string input)
        {// start of method HandleQuizNLP

            // detect many ways the user might ask to start the quiz
            if (input.Contains("quiz") || input.Contains("test me") ||
                input.Contains("start quiz") || input.Contains("play quiz") ||
                input.Contains("test my knowledge") || input.Contains("trivia") ||
                input.Contains("challenge me") || input.Contains("lets play") ||
                input.Contains("game") || input.Contains("questions") ||
                input.Contains("question") && input.Contains("cyber"))
            {// start of if

                // log the quiz request
                LogActivity("User requested the quiz via chat.");

                return "Great! Click the 🎯 Quiz button at the top of the chat to start the cybersecurity quiz! " +
                       "There are 12 questions covering phishing, passwords, malware, VPNs and more. Good luck " + userName + "!";

            }// end of if

            // no match - pass to next handler
            return string.Empty;

        }// end of method HandleQuizNLP

        // Part 3 - delegate handler - detects activity log requests
        private string HandleActivityLog(string input)
        {// start of method HandleActivityLog

            // detect many ways the user might ask to see the log
            if (input.Contains("activity log") || input.Contains("show log") ||
                input.Contains("what have you done") || input.Contains("show activity") ||
                input.Contains("recent actions") || input.Contains("what did you do") ||
                input.Contains("history"))
            {// start of if

                // log this view action itself
                LogActivity("User viewed the activity log.");

                // return the formatted log
                return GetActivityLog();

            }// end of if

            // no match - pass to next handler
            return string.Empty;

        }// end of method HandleActivityLog

        // method to load ignore words - small words we skip when matching
        private void LoadIgnoreWords()
        {// start of method LoadIgnoreWords

            // add common words to ignore like the lecturer showed
            ignoreWords.Add("the");
            ignoreWords.Add("is");
            ignoreWords.Add("are");
            ignoreWords.Add("was");
            ignoreWords.Add("can");
            ignoreWords.Add("how");
            ignoreWords.Add("what");
            ignoreWords.Add("why");
            ignoreWords.Add("who");
            ignoreWords.Add("where");
            ignoreWords.Add("when");
            ignoreWords.Add("and");
            ignoreWords.Add("for");
            ignoreWords.Add("you");
            ignoreWords.Add("me");
            ignoreWords.Add("my");
            ignoreWords.Add("tell");
            ignoreWords.Add("give");
            ignoreWords.Add("about");

        }// end of method LoadIgnoreWords

        // method to load all keyword responses into the dictionary
        // each keyword has multiple responses for variety like the lecturer showed
        private void LoadKeywordResponses()
        {// start of method LoadKeywordResponses

            // password responses - 4 different responses
            keywordResponses.Add("password", new List<string>
            {
                "Use at least 12 characters in your password. Mix uppercase, lowercase, numbers and symbols for maximum security.",
                "Never reuse passwords across different accounts. If one account is breached all others remain safe. Use a password manager.",
                "Avoid using personal information in passwords like your name or birthday. Hackers can easily guess these details.",
                "Change your passwords regularly especially after a data breach is reported. Enable alerts for suspicious login attempts."
            });

            // phishing responses - 4 different responses
            keywordResponses.Add("phishing", new List<string>
            {
                "Be cautious of emails asking for personal information. Scammers often disguise themselves as trusted organisations like banks.",
                "Phishing emails create a sense of urgency. Take your time and verify before clicking any links. When in doubt do not click.",
                "Check the sender's email address carefully. Phishing emails use addresses that look almost correct but have small differences.",
                "Never click links in unexpected emails. Go directly to the website by typing the address in your browser instead."
            });

            // scam responses - 4 different responses
            keywordResponses.Add("scam", new List<string>
            {
                "Online scams are very common in South Africa. If something seems too good to be true it probably is. Stay alert.",
                "Never send money to strangers online. Always verify who you are dealing with before any transaction takes place.",
                "Scammers often pretend to be from banks or government institutions. Always call the official number to verify their identity.",
                "Be careful of romance scams on social media. Never share personal or financial information with someone you just met online."
            });

            // privacy responses - 4 different responses
            keywordResponses.Add("privacy", new List<string>
            {
                "Protect your privacy by reviewing app permissions regularly. Only give apps access to what they truly need.",
                "Avoid sharing personal details like your ID number or address on public platforms. Once online it is hard to remove.",
                "Use private browsing mode when using shared computers. This prevents your history and passwords from being saved.",
                "Regularly check your social media privacy settings. Limit who can see your posts and personal information."
            });

            // malware responses - 4 different responses
            keywordResponses.Add("malware", new List<string>
            {
                "Malware is harmful software designed to damage your device or steal data. Always install trusted antivirus software.",
                "Never download files or software from unknown or untrusted sources. Always verify the source before installing anything.",
                "Keep your operating system and apps updated. Updates often contain important security patches against malware.",
                "If your device is behaving strangely it may be infected. Run a full antivirus scan immediately and disconnect from the internet."
            });

            // vpn responses - 4 different responses
            keywordResponses.Add("vpn", new List<string>
            {
                "A VPN encrypts your internet connection keeping your data private especially on public WiFi networks.",
                "Always use a VPN when connecting to public WiFi in places like coffee shops or airports to protect your data.",
                "A VPN hides your IP address making it harder for hackers and advertisers to track your online activity.",
                "Choose a reputable VPN provider. Free VPNs often sell your data to third parties which defeats the purpose."
            });

            // firewall responses - 4 different responses
            keywordResponses.Add("firewall", new List<string>
            {
                "A firewall monitors and controls incoming and outgoing network traffic. Always keep your firewall enabled.",
                "Your firewall acts as a barrier between your device and potential threats from the internet. Never disable it.",
                "Both hardware and software firewalls exist. For maximum protection use both especially on business networks.",
                "Configure your firewall to block unauthorised access while allowing legitimate traffic through for best results."
            });

            // 2fa responses - 4 different responses
            keywordResponses.Add("2fa", new List<string>
            {
                "Two factor authentication adds an extra layer of security. Even if someone steals your password they cannot get in.",
                "Enable 2FA on all your important accounts especially email and banking. It takes seconds to set up but saves you greatly.",
                "Use an authenticator app like Google Authenticator instead of SMS for 2FA. It is more secure against SIM swapping attacks.",
                "2FA means even if your password is compromised a hacker still needs your phone or email to access your account."
            });

            // encryption responses - 4 different responses
            keywordResponses.Add("encryption", new List<string>
            {
                "Encryption converts your data into a code to prevent unauthorised access. Always look for HTTPS in website URLs.",
                "End to end encryption means only you and the recipient can read messages. Use trusted apps for sensitive conversations.",
                "Encrypt your device storage especially on laptops and phones. This protects your data if your device is stolen.",
                "Always check for the padlock icon in your browser before entering any personal or financial information on a website."
            });

            // browsing responses - 4 different responses
            keywordResponses.Add("browsing", new List<string>
            {
                "For safe browsing always look for HTTPS in the website address. The S stands for secure and means the connection is encrypted.",
                "Avoid downloading files from unknown sources and keep your browser updated to protect against the latest threats.",
                "Do not click on pop-up advertisements as they may lead you to malicious websites designed to steal your information.",
                "Always log out of websites when you are done especially on shared or public computers to protect your accounts."
            });

            // wifi responses - 4 different responses
            keywordResponses.Add("wifi", new List<string>
            {
                "Avoid accessing banking or sensitive accounts on public WiFi. Hackers can intercept your data on unsecured networks.",
                "Always use a VPN when connecting to public WiFi networks. This encrypts your data and keeps it private.",
                "Make sure your home WiFi uses WPA3 or WPA2 encryption. Never use open or WEP encrypted networks for sensitive tasks.",
                "Forget public WiFi networks after using them. Your device may auto-connect later which could put you at risk."
            });

            // hacker responses - 4 different responses
            keywordResponses.Add("hacker", new List<string>
            {
                "Hackers exploit weaknesses in systems. Keep your software updated and use strong passwords to reduce your risk.",
                "Not all hackers are malicious. Ethical hackers help find security weaknesses to make systems safer for everyone.",
                "Protect yourself from hackers by using strong unique passwords, enabling 2FA and keeping your software updated.",
                "Hackers often use social engineering to trick people into revealing passwords. Never share your credentials with anyone."
            });

        }// end of method LoadKeywordResponses

        // main method to get a response based on user input
        // uses the delegate chain to find the right response
        public string GetResponse(string userInput)
        {// start of method GetResponse

            // increment message count for auto interest reminder
            messageCount++;

            // convert input to lowercase for easy comparison
            string input = userInput.ToLower().Trim();

            // remove special characters from input
            input = RemoveSpecialCharacters(input);

            // loop through each delegate in the chain
            // each handler returns a response or empty string
            foreach (ResponseHandler handler in responseChain.GetInvocationList())
            {// start of foreach

                // call the handler with the input
                string result = handler(input);

                // if a handler returns a response use it
                if (!string.IsNullOrEmpty(result))
                {// start of if
                    return result;
                }// end of if

            }// end of foreach

            // check if we should show interests reminder every 3 messages
            if (messageCount % 3 == 0)
            {// start of if
                string interests = memory.GetInterests(userName);
                if (!string.IsNullOrEmpty(interests))
                {// start of if
                    return "Just a reminder " + userName + " - you are interested in " + interests + "!\n\n" + GetKeywordResponse(interests);
                }// end of if
            }// end of if

            // improved default response - gives suggestions instead of just saying it does not understand
            // this reduces how often the default fires by giving the user helpful options
            string[] defaultResponses = {
                "I did not quite catch that " + userName + ". Try asking about: password, phishing, vpn, malware, privacy or type 'menu' for all topics!",
                "Could you rephrase that " + userName + "? I can help with cybersecurity topics like 2fa, firewall, encryption, scams and more!",
                "Not sure I understand. Type 'menu' to see everything I can help you with " + userName + "!",
                "Hmm, I could not match that to a topic. Try asking about wifi safety, browsing tips or phishing awareness " + userName + "!"
            };

            // pick a random default response so it does not always say the same thing
            return defaultResponses[random.Next(defaultResponses.Length)];

        }// end of method GetResponse

        // delegate handler - checks for sentiment in input
        private string HandleSentiment(string input)
        {// start of method HandleSentiment

            // check for sentiment using SentimentDetector class
            string sentimentResponse = sentiment.DetectSentiment(input);

            // if sentiment found combine with a tip
            if (!string.IsNullOrEmpty(sentimentResponse))
            {// start of if
                string tip = GetKeywordResponse(input);
                if (!string.IsNullOrEmpty(tip))
                {// start of if
                    return sentimentResponse + "\n\n" + tip;
                }// end of if
                return sentimentResponse;
            }// end of if

            // return empty to pass to next handler
            return string.Empty;

        }// end of method HandleSentiment

        // delegate handler - checks for conversation flow keywords
        private string HandleConversationFlow(string input)
        {// start of method HandleConversationFlow

            // check for follow up keywords
            if (input.Contains("tell me more") || input.Contains("explain more") ||
                input.Contains("another tip") || input.Contains("more info"))
            {// start of if
                return GetMoreInfo();
            }// end of if

            // return empty to pass to next handler
            return string.Empty;

        }// end of method HandleConversationFlow

        // delegate handler - checks for memory recall requests
        private string HandleMemoryRecall(string input)
        {// start of method HandleMemoryRecall

            // check for name recall
            if (input.Contains("what is my name") || input.Contains("remember my name"))
            {// start of if
                return "Your name is " + memory.RecallMemory("name") + ". I remember everything you tell me " + userName + ".";
            }// end of if

            // check for interest recall
            if (input.Contains("what do i like") || input.Contains("my interest") || input.Contains("what did i tell you"))
            {// start of if
                string interests = memory.GetInterests(userName);
                if (!string.IsNullOrEmpty(interests))
                {// start of if
                    return "You told me you are interested in " + interests + ". Here is a related tip!\n\n" + GetKeywordResponse(interests);
                }// end of if
                return "You have not told me your interests yet " + userName + ". Try saying I am interested in privacy for example.";
            }// end of if

            // return empty to pass to next handler
            return string.Empty;

        }// end of method HandleMemoryRecall

        // delegate handler - checks for interest storage requests
        private string HandleInterestStorage(string input)
        {// start of method HandleInterestStorage

            // check for interest keywords
            if (input.Contains("interested in") || input.Contains("i like") || input.Contains("i enjoy"))
            {// start of if

                // extract the interest topic
                string interest = input.Replace("i am interested in", "")
                                       .Replace("interested in", "")
                                       .Replace("i like", "")
                                       .Replace("i enjoy", "")
                                       .Trim();

                // save interest to file using memory class
                memory.SaveInterest(userName, interest);

                return "Great! I will remember that you are interested in " + interest + " " + userName + ". I will give you tips on this topic as we chat!";

            }// end of if

            // return empty to pass to next handler
            return string.Empty;

        }// end of method HandleInterestStorage

        // delegate handler - checks for cybersecurity keywords
        private string HandleKeywords(string input)
        {// start of method HandleKeywords

            // check for menu
            if (input.Contains("menu") || input.Contains("help") || input.Contains("topics"))
            {// start of if
                return GetMenu();
            }// end of if

            // check all keywords in the dictionary
            string keywordResult = GetKeywordResponse(input);
            if (!string.IsNullOrEmpty(keywordResult))
            {// start of if
                return keywordResult;
            }// end of if

            // return empty to pass to next handler
            return string.Empty;

        }// end of method HandleKeywords

        // delegate handler - checks for general questions
        private string HandleGeneralQuestions(string input)
        {// start of method HandleGeneralQuestions

            // check for greeting
            if (input.Contains("hello") || input.Contains("hi") || input.Contains("hey"))
            {// start of if
                return "Hello " + userName + "! How can I help you stay safe online today? Type menu to see all topics!";
            }// end of if

            // check for how are you
            if (input.Contains("how are you"))
            {// start of if
                return "I am always running at full capacity " + userName + "! Ready to help you stay cyber safe. How can I assist you?";
            }// end of if

            // check for purpose
            if (input.Contains("purpose") || input.Contains("what can you do") || input.Contains("what are you"))
            {// start of if
                return "I am CYPHER your personal cybersecurity assistant! I educate and guide you on staying safe online. Type menu to see everything I can help with!";
            }// end of if

            // check for goodbye
            if (input.Contains("bye") || input.Contains("goodbye") || input.Contains("exit"))
            {// start of if
                return "Stay safe online " + userName + "! Remember to keep your passwords strong and never click suspicious links. Goodbye!";
            }// end of if

            // return empty - no match found
            return string.Empty;

        }// end of method HandleGeneralQuestions

        // method to get a keyword response from the dictionary
        // picks a RANDOM response from the list each time
        private string GetKeywordResponse(string input)
        {// start of method GetKeywordResponse

            // split input into individual words
            string[] words = input.Split(new char[] { ' ', ',', '.', '?', '!' },
                             StringSplitOptions.RemoveEmptyEntries);

            // loop through each word in the input
            foreach (string word in words)
            {// start of foreach

                // skip ignored words and very short words
                if (word.Length < 3 || ignoreWords.Contains(word.ToLower()))
                {// start of if
                    continue;
                }// end of if

                // loop through each keyword in the dictionary
                foreach (KeyValuePair<string, List<string>> keyword in keywordResponses)
                {// start of foreach

                    // check if the word matches a keyword
                    if (word.ToLower().Contains(keyword.Key) || keyword.Key.Contains(word.ToLower()))
                    {// start of if

                        // store last topic for conversation flow
                        lastTopic = keyword.Key;

                        // pick a RANDOM response from the list each time
                        int index = random.Next(keyword.Value.Count);
                        return keyword.Value[index];

                    }// end of if

                }// end of foreach keywords

            }// end of foreach words

            // return empty if no keyword found
            return string.Empty;

        }// end of method GetKeywordResponse

        // method to get more info on the last topic
        private string GetMoreInfo()
        {// start of method GetMoreInfo

            // check if there was a previous topic
            if (string.IsNullOrEmpty(lastTopic))
            {// start of if
                return "What topic would you like to know more about " + userName + "? Try asking about passwords, phishing, scams or privacy!";
            }// end of if

            // get another random response for the last topic
            if (keywordResponses.ContainsKey(lastTopic))
            {// start of if
                int index = random.Next(keywordResponses[lastTopic].Count);
                return "Here is another tip about " + lastTopic + " " + userName + ":\n\n" + keywordResponses[lastTopic][index];
            }// end of if

            return "I do not have more details on that topic right now. Try asking about something else " + userName + "!";

        }// end of method GetMoreInfo

        // method to get a random tip from any topic
        public string GetRandomTip()
        {// start of method GetRandomTip

            // get all topics as a list
            List<string> allTopics = new List<string>(keywordResponses.Keys);

            // pick a random topic
            int topicIndex = random.Next(allTopics.Count);
            string randomTopic = allTopics[topicIndex];

            // pick a random response from that topic
            int responseIndex = random.Next(keywordResponses[randomTopic].Count);

            return "Random Tip about " + randomTopic + ":\n\n" + keywordResponses[randomTopic][responseIndex];

        }// end of method GetRandomTip

        // method to remove special characters from input
        private string RemoveSpecialCharacters(string input)
        {// start of method RemoveSpecialCharacters

            // create a string builder
            StringBuilder sanitized = new StringBuilder();

            // loop through each character
            foreach (char c in input)
            {// start of foreach

                // keep letters numbers and spaces
                if (char.IsLetterOrDigit(c) || char.IsWhiteSpace(c) || c == '\'' || c == '-')
                {// start of if
                    sanitized.Append(c);
                }// end of if
                else
                {// start of else
                    sanitized.Append(' ');
                }// end of else

            }// end of foreach

            // clean up extra spaces
            string result = sanitized.ToString();
            result = System.Text.RegularExpressions.Regex.Replace(result, @"\s+", " ").Trim();
            return result;

        }// end of method RemoveSpecialCharacters

        // method to display the smart menu
        public string GetMenu()
        {// start of method GetMenu

            return
                "========================================\n" +
                "           CYPHER TOPICS MENU          \n" +
                "========================================\n" +
                "  password   - Password safety tips    \n" +
                "  phishing   - Phishing awareness      \n" +
                "  scam       - Online scam tips        \n" +
                "  privacy    - Privacy protection      \n" +
                "  malware    - Malware protection      \n" +
                "  vpn        - VPN explained           \n" +
                "  firewall   - Firewall information    \n" +
                "  2fa        - Two factor auth         \n" +
                "  encryption - Encryption basics       \n" +
                "  browsing   - Safe browsing tips      \n" +
                "  wifi       - Public WiFi safety      \n" +
                "  hacker     - Hacker protection       \n" +
                "========================================\n" +
                "  tell me more     - Another tip       \n" +
                "  what do i like   - Recall interests  \n" +
                "  add task [name]  - Add a task        \n" +
                "  view tasks       - See my tasks      \n" +
                "  remind me [task] - Set a reminder    \n" +
                "  activity log     - View activity     \n" +
                "========================================";

        }// end of method GetMenu

    }// end of class
}// end of namespace
