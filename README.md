# CybersecurityChatbot - CYPHER

PROG6221 - Cybersecurity Awareness Chatbot - Part 3 / POE

## Description

CYPHER is a WPF-based Cybersecurity Awareness Chatbot built in C#.
It educates users on cybersecurity topics through an interactive GUI
and now includes a Task Assistant, Quiz Mini-Game, NLP Simulation and Activity Log.

## How to Run

1. Clone the repository
2. Open CyberChatbot\_\_Part2.sln in Visual Studio
3. Make sure greet.wav and logo.jpg are in the project root
4. Set Copy to Output Directory to Copy Always for greet.wav and logo.jpg
5. Install MySQL (XAMPP recommended) and start the MySQL service
6. Create a database called cypher\_db in phpMyAdmin (the table is created automatically)
7. Install the MySql.Data NuGet package if not already installed
8. Build and run the project - press F5

## Features - Part 1

* Voice greeting on startup using WAV file
* ASCII logo display
* Personalised user interaction
* Cybersecurity topic responses
* Input validation

## Features - Part 2

* Full WPF GUI with futuristic purple theme
* Multi screen flow Logo - Name Entry - Chat
* Returning user recognition with file storage
* Memory and recall using Dictionary and text files
* Keyword detection with 12 cybersecurity topics
* 4 random responses per topic for variety
* Sentiment detection - worried, curious, frustrated
* Conversation flow - tell me more, another tip
* Auto interest reminder every 3 messages
* Save and recall user interests from file
* Chat bubbles - bot on left, user on right
* Random Tip, Clear Chat and Menu buttons
* Delegate pattern for response handling
* Ignore words list for smarter keyword matching
* Special character removal from input
* Default response for unrecognised input

## Features - Part 3

### Task 1 - Task Assistant with MySQL Database

* Add cybersecurity tasks with a title, description and optional reminder date
* Tasks stored in MySQL database (cypher\_db)
* View all tasks for the current user
* Mark tasks as completed
* Delete tasks permanently
* Quick reminder buttons - Tomorrow, 3 Days, 7 Days
* Task Assistant opens in a separate GUI window

### Task 2 - Cybersecurity Mini-Game Quiz

* 12 questions - 8 multiple choice and 4 true or false
* Questions cover phishing, passwords, malware, VPN, 2FA, encryption, WiFi and social engineering
* One question displayed at a time
* Answers highlight green for correct and red for wrong immediately
* Brief explanation shown after every answer to reinforce learning
* Progress bar shows quiz progress
* Score tracked throughout and displayed in header
* Final score screen with personalised feedback message
* Questions shuffle on replay for variety

### Task 3 - NLP Simulation

* Detects add task intent from varied phrasings
e.g. "add task", "i need to", "i want to", "can you add", "create task"
* Detects view tasks intent from varied phrasings
e.g. "view tasks", "show my tasks", "what tasks do i have"
* Detects reminder intent from varied phrasings
e.g. "remind me to", "set a reminder for", "remind me about"
* Detects quiz intent from varied phrasings
e.g. "quiz", "test me", "challenge me", "lets play", "trivia"
* Conversational task flow - bot asks if user wants a reminder after adding a task
* Varied default responses so the bot does not always say the same thing

### Task 4 - Activity Log

* All key actions logged with timestamps
* Logs tasks added via chat and via Task Assistant
* Logs reminders set
* Logs quiz start and final score with percentage
* Logs when user views the activity log
* User can type "activity log", "show log", "what have you done" to view log
* Activity Log button in main chat toolbar
* Displays last 10 actions in numbered list format

## Classes

* MainWindow.xaml.cs - GUI controller
* ChatBot.cs - Core chatbot logic with delegates and NLP
* Memory.cs - User data storage and recall
* SentimentDetector.cs - Emotion detection
* ChatMessage.cs - Chat bubble model
* CyberTask.cs - Task model class
* TaskManager.cs - MySQL database operations
* TaskWindow.xaml.cs - Task Assistant GUI
* QuizQuestion.cs - Quiz question model class
* QuizWindow.xaml.cs - Quiz Mini-Game GUI
* greet\_voice.cs - WAV voice greeting
* ascii\_display.cs - ASCII logo display
* ascii\_logo.cs - Image to ASCII converter

## Cybersecurity Topics

password, phishing, scam, privacy, malware,
vpn, firewall, 2fa, encryption, browsing, wifi, hacker

## Chat Commands

* Type any topic name for cybersecurity tips
* tell me more - get another tip on the last topic
* menu - see all available topics and commands
* add task \[name] - add a task via chat
* view tasks - see your task list in chat
* remind me \[topic] - set a reminder via chat
* quiz / test me - get directed to the quiz
* activity log - view recent bot actions
* what have you done - view recent bot actions
* i am interested in \[topic] - save your interest

## Database Setup

1. Install XAMPP from https://www.apachefriends.org
2. Start Apache and MySQL in XAMPP Control Panel
3. Go to http://localhost/phpmyadmin
4. Click New and create a database named cypher\_db
5. The cyber\_tasks table is created automatically when the app runs

## GitHub Repository

https://github.com/AnneSparklesI/CybersecurityChatbot\_\_Part2

## YouTube Presentation

\[Add your YouTube link here]















