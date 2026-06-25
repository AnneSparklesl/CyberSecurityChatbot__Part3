using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

// Part 3 - QuizWindow code behind - controls the cybersecurity quiz GUI
// loads 12 questions , handles answers , gives feedback and tracks the score

namespace CyberChatbot__Part2
{// start of namespace

    public partial class QuizWindow : Window
    {// start of class

        // global variable - list to hold all quiz questions
        private List<QuizQuestion> questions = new List<QuizQuestion>();

        // global variable - tracks which question we are on (0 based index)
        private int currentQuestionIndex = 0;

        // global variable - tracks how many correct answers the user got
        private int score = 0;

        // global variable - tracks total questions answered
        private int totalAnswered = 0;

        // global variable - tracks if the current question has been answered
        private bool questionAnswered = false;

        // global variable - stores the full width of the progress bar container
        private double progressBarMaxWidth = 680;

        // Part 3 - public property - stores the final score so MainWindow can log it
        public string FinalScoreSummary { get; private set; }

        // constructor
        public QuizWindow()
        {// start of constructor

            // initialise the XAML components
            InitializeComponent();

            // load all the quiz questions
            LoadQuestions();

            // display the first question
            DisplayQuestion();

        }// end of constructor

        // private method - loads all 12 cybersecurity questions into the list
        // mix of multiple choice and true or false as required
        private void LoadQuestions()
        {// start of method LoadQuestions

            // ---- MULTIPLE CHOICE QUESTIONS ----

            // question 1 - phishing
            QuizQuestion q1 = new QuizQuestion();
            q1.QuestionText = "What should you do if you receive an email asking for your password?";
            q1.Options.Add("A) Reply with your password");
            q1.Options.Add("B) Delete the email");
            q1.Options.Add("C) Report the email as phishing");
            q1.Options.Add("D) Ignore it and do nothing");
            q1.CorrectAnswer = "C";
            q1.Explanation = "Always report phishing emails! Reporting helps prevent others from falling victim to the same scam.";
            q1.QuestionType = "MC";
            questions.Add(q1);

            // question 2 - passwords
            QuizQuestion q2 = new QuizQuestion();
            q2.QuestionText = "What is the minimum recommended length for a strong password?";
            q2.Options.Add("A) 6 characters");
            q2.Options.Add("B) 8 characters");
            q2.Options.Add("C) 10 characters");
            q2.Options.Add("D) 12 characters");
            q2.CorrectAnswer = "D";
            q2.Explanation = "A strong password should be at least 12 characters long and include a mix of uppercase, lowercase, numbers and symbols.";
            q2.QuestionType = "MC";
            questions.Add(q2);

            // question 3 - 2FA
            QuizQuestion q3 = new QuizQuestion();
            q3.QuestionText = "What does 2FA stand for in cybersecurity?";
            q3.Options.Add("A) Two Factor Authentication");
            q3.Options.Add("B) Two File Access");
            q3.Options.Add("C) Timed Firewall Activation");
            q3.Options.Add("D) Transfer File Authority");
            q3.CorrectAnswer = "A";
            q3.Explanation = "2FA stands for Two Factor Authentication. It adds an extra layer of security by requiring a second form of verification.";
            q3.QuestionType = "MC";
            questions.Add(q3);

            // question 4 - malware
            QuizQuestion q4 = new QuizQuestion();
            q4.QuestionText = "Which of the following is the best protection against malware?";
            q4.Options.Add("A) Using a strong password");
            q4.Options.Add("B) Installing trusted antivirus software and keeping it updated");
            q4.Options.Add("C) Avoiding social media");
            q4.Options.Add("D) Using a VPN at all times");
            q4.CorrectAnswer = "B";
            q4.Explanation = "Installing and regularly updating trusted antivirus software is the best defence against malware infections on your device.";
            q4.QuestionType = "MC";
            questions.Add(q4);

            // question 5 - public wifi
            QuizQuestion q5 = new QuizQuestion();
            q5.QuestionText = "What is the safest thing to do when using public WiFi?";
            q5.Options.Add("A) Check your bank account");
            q5.Options.Add("B) Use a VPN to encrypt your connection");
            q5.Options.Add("C) Share your hotspot with others");
            q5.Options.Add("D) Download files freely");
            q5.CorrectAnswer = "B";
            q5.Explanation = "Using a VPN encrypts your internet traffic on public WiFi, protecting your data from hackers who may be monitoring the network.";
            q5.QuestionType = "MC";
            questions.Add(q5);

            // question 6 - social engineering
            QuizQuestion q6 = new QuizQuestion();
            q6.QuestionText = "A stranger calls claiming to be IT support and asks for your password. What do you do?";
            q6.Options.Add("A) Give them the password since they are IT");
            q6.Options.Add("B) Ask them to verify their identity first");
            q6.Options.Add("C) Refuse and hang up immediately");
            q6.Options.Add("D) Give them a fake password");
            q6.CorrectAnswer = "C";
            q6.Explanation = "This is a social engineering attack. Legitimate IT support will never ask for your password over the phone. Always refuse and report it.";
            q6.QuestionType = "MC";
            questions.Add(q6);

            // question 7 - encryption
            QuizQuestion q7 = new QuizQuestion();
            q7.QuestionText = "What does the padlock icon in your browser address bar indicate?";
            q7.Options.Add("A) The website is popular");
            q7.Options.Add("B) The website is free to use");
            q7.Options.Add("C) Your connection to the website is encrypted");
            q7.Options.Add("D) The website has been verified by police");
            q7.CorrectAnswer = "C";
            q7.Explanation = "The padlock icon means the website uses HTTPS encryption, which protects data transmitted between your browser and the website.";
            q7.QuestionType = "MC";
            questions.Add(q7);

            // question 8 - password manager
            QuizQuestion q8 = new QuizQuestion();
            q8.QuestionText = "What is the best way to manage multiple strong passwords?";
            q8.Options.Add("A) Write them all in a notebook");
            q8.Options.Add("B) Use the same password for everything");
            q8.Options.Add("C) Use a trusted password manager");
            q8.Options.Add("D) Save them all in a text file on your desktop");
            q8.CorrectAnswer = "C";
            q8.Explanation = "A trusted password manager securely stores all your passwords and can generate strong unique passwords for each account.";
            q8.QuestionType = "MC";
            questions.Add(q8);

            // ---- TRUE OR FALSE QUESTIONS ----

            // question 9 - true false
            QuizQuestion q9 = new QuizQuestion();
            q9.QuestionText = "TRUE or FALSE: It is safe to reuse the same password across multiple websites.";
            q9.Options.Add("A) True");
            q9.Options.Add("B) False");
            q9.CorrectAnswer = "B";
            q9.Explanation = "FALSE! Reusing passwords is very dangerous. If one account is hacked, all your other accounts using the same password are also at risk.";
            q9.QuestionType = "TF";
            questions.Add(q9);

            // question 10 - true false
            QuizQuestion q10 = new QuizQuestion();
            q10.QuestionText = "TRUE or FALSE: A VPN hides your IP address and encrypts your internet connection.";
            q10.Options.Add("A) True");
            q10.Options.Add("B) False");
            q10.CorrectAnswer = "A";
            q10.Explanation = "TRUE! A VPN both hides your IP address from websites and encrypts your internet traffic, making it much harder for hackers to intercept.";
            q10.QuestionType = "TF";
            questions.Add(q10);

            // question 11 - true false
            QuizQuestion q11 = new QuizQuestion();
            q11.QuestionText = "TRUE or FALSE: Clicking a link in an unexpected email is always safe if it looks legitimate.";
            q11.Options.Add("A) True");
            q11.Options.Add("B) False");
            q11.CorrectAnswer = "B";
            q11.Explanation = "FALSE! Phishing emails are designed to look legitimate. Always verify the sender and hover over links to check where they really go before clicking.";
            q11.QuestionType = "TF";
            questions.Add(q11);

            // question 12 - true false
            QuizQuestion q12 = new QuizQuestion();
            q12.QuestionText = "TRUE or FALSE: Keeping your software and operating system updated helps protect against cyberattacks.";
            q12.Options.Add("A) True");
            q12.Options.Add("B) False");
            q12.CorrectAnswer = "A";
            q12.Explanation = "TRUE! Software updates often contain important security patches that fix vulnerabilities hackers could exploit to attack your device.";
            q12.QuestionType = "TF";
            questions.Add(q12);

        }// end of method LoadQuestions

        // private method - displays the current question on screen
        private void DisplayQuestion()
        {// start of method DisplayQuestion

            // check if we have run out of questions
            if (currentQuestionIndex >= questions.Count)
            {// start of if
                ShowResults();
                return;
            }// end of if

            // get the current question
            QuizQuestion current = questions[currentQuestionIndex];

            // reset the answered flag
            questionAnswered = false;

            // hide feedback panel
            feedbackPanel.Visibility = Visibility.Collapsed;

            // show question panel
            questionPanel.Visibility = Visibility.Visible;

            // disable next button until they answer
            btnNext.IsEnabled = false;

            // update question number label
            txtQuestionNumber.Text = "Question " + (currentQuestionIndex + 1) + " of " + questions.Count;

            // update score label
            txtScore.Text = "Score: " + score + " / " + totalAnswered;

            // update question type badge
            if (current.QuestionType == "TF")
            {// start of if
                txtQuestionType.Text = "TRUE OR FALSE";
            }// end of if
            else
            {// start of else
                txtQuestionType.Text = "MULTIPLE CHOICE";
            }// end of else

            // set the question text
            txtQuestion.Text = current.QuestionText;

            // update the progress bar width
            double progress = ((double)(currentQuestionIndex) / questions.Count) * progressBarMaxWidth;
            progressBar.Width = progress;

            // reset all button styles back to default
            ResetButtonStyles();

            // show or hide buttons based on question type
            if (current.QuestionType == "TF")
            {// start of if - true false question - only show 2 buttons

                // show only A and B
                btnOptionA.Visibility = Visibility.Visible;
                btnOptionB.Visibility = Visibility.Visible;
                btnOptionC.Visibility = Visibility.Collapsed;
                btnOptionD.Visibility = Visibility.Collapsed;

                // set the text for the 2 options
                btnOptionA.Content = current.Options[0];
                btnOptionB.Content = current.Options[1];

            }// end of if
            else
            {// start of else - multiple choice - show all 4 buttons

                // show all 4 options
                btnOptionA.Visibility = Visibility.Visible;
                btnOptionB.Visibility = Visibility.Visible;
                btnOptionC.Visibility = Visibility.Visible;
                btnOptionD.Visibility = Visibility.Visible;

                // set the text for each option
                btnOptionA.Content = current.Options[0];
                btnOptionB.Content = current.Options[1];
                btnOptionC.Content = current.Options[2];
                btnOptionD.Content = current.Options[3];

            }// end of else

        }// end of method DisplayQuestion

        // private method - resets all answer button styles back to default purple
        private void ResetButtonStyles()
        {// start of method ResetButtonStyles

            // reset button A
            btnOptionA.Background = new SolidColorBrush(Color.FromRgb(0x1a, 0x00, 0x33));
            btnOptionA.Foreground = new SolidColorBrush(Color.FromRgb(0xff, 0x66, 0xff));
            btnOptionA.IsEnabled = true;

            // reset button B
            btnOptionB.Background = new SolidColorBrush(Color.FromRgb(0x1a, 0x00, 0x33));
            btnOptionB.Foreground = new SolidColorBrush(Color.FromRgb(0xff, 0x66, 0xff));
            btnOptionB.IsEnabled = true;

            // reset button C
            btnOptionC.Background = new SolidColorBrush(Color.FromRgb(0x1a, 0x00, 0x33));
            btnOptionC.Foreground = new SolidColorBrush(Color.FromRgb(0xff, 0x66, 0xff));
            btnOptionC.IsEnabled = true;

            // reset button D
            btnOptionD.Background = new SolidColorBrush(Color.FromRgb(0x1a, 0x00, 0x33));
            btnOptionD.Foreground = new SolidColorBrush(Color.FromRgb(0xff, 0x66, 0xff));
            btnOptionD.IsEnabled = true;

        }// end of method ResetButtonStyles

        // event - fires when any answer option button is clicked
        private void btnOption_Click(object sender, RoutedEventArgs e)
        {// start of btnOption_Click

            // check if already answered
            if (questionAnswered)
            {// start of if
                return;
            }// end of if

            // mark the question as answered
            questionAnswered = true;
            totalAnswered++;

            // get the button that was clicked
            Button clickedButton = sender as Button;

            // get the answer tag from the button - A B C or D
            string selectedAnswer = clickedButton.Tag.ToString();

            // get the current question
            QuizQuestion current = questions[currentQuestionIndex];

            // check if the answer is correct
            bool isCorrect = selectedAnswer == current.CorrectAnswer;

            // update score if correct
            if (isCorrect)
            {// start of if
                score++;
            }// end of if

            // highlight the clicked button - green if correct red if wrong
            if (isCorrect)
            {// start of if
                clickedButton.Background = new SolidColorBrush(Color.FromRgb(0x00, 0x99, 0x44));
                clickedButton.Foreground = Brushes.White;
            }// end of if
            else
            {// start of else
                clickedButton.Background = new SolidColorBrush(Color.FromRgb(0xcc, 0x00, 0x22));
                clickedButton.Foreground = Brushes.White;
            }// end of else

            // also highlight the correct answer button in green
            HighlightCorrectAnswer(current.CorrectAnswer);

            // disable all answer buttons so user cannot change answer
            btnOptionA.IsEnabled = false;
            btnOptionB.IsEnabled = false;
            btnOptionC.IsEnabled = false;
            btnOptionD.IsEnabled = false;

            // show the feedback panel
            feedbackPanel.Visibility = Visibility.Visible;

            // set feedback result text
            if (isCorrect)
            {// start of if
                txtFeedbackResult.Text = "✔ Correct! Well done!";
                txtFeedbackResult.Foreground = new SolidColorBrush(Color.FromRgb(0x00, 0xff, 0x99));
            }// end of if
            else
            {// start of else
                txtFeedbackResult.Text = "✘ Incorrect! The correct answer was " + current.CorrectAnswer + ".";
                txtFeedbackResult.Foreground = new SolidColorBrush(Color.FromRgb(0xff, 0x44, 0x44));
            }// end of else

            // show the explanation
            txtFeedbackExplanation.Text = current.Explanation;

            // update score display
            txtScore.Text = "Score: " + score + " / " + totalAnswered;

            // enable the next button
            btnNext.IsEnabled = true;

        }// end of btnOption_Click

        // private method - highlights the correct answer button in green
        private void HighlightCorrectAnswer(string correctAnswer)
        {// start of method HighlightCorrectAnswer

            // find the button that matches the correct answer tag
            Button correctButton = null;

            if (correctAnswer == "A") correctButton = btnOptionA;
            else if (correctAnswer == "B") correctButton = btnOptionB;
            else if (correctAnswer == "C") correctButton = btnOptionC;
            else if (correctAnswer == "D") correctButton = btnOptionD;

            // highlight it green if found
            if (correctButton != null)
            {// start of if
                correctButton.Background = new SolidColorBrush(Color.FromRgb(0x00, 0x99, 0x44));
                correctButton.Foreground = Brushes.White;
            }// end of if

        }// end of method HighlightCorrectAnswer

        // event - fires when the Next button is clicked
        private void btnNext_Click(object sender, RoutedEventArgs e)
        {// start of btnNext_Click

            // move to the next question
            currentQuestionIndex++;

            // display the next question or show results if done
            DisplayQuestion();

        }// end of btnNext_Click

        // private method - shows the final results screen
        // private method - shows the final results screen
        private void ShowResults()
        {// start of method ShowResults

            // hide the question panel
            questionPanel.Visibility = Visibility.Collapsed;

            // hide the feedback panel
            feedbackPanel.Visibility = Visibility.Collapsed;

            // hide the next button
            btnNext.Visibility = Visibility.Collapsed;

            // show the results panel
            resultsPanel.Visibility = Visibility.Visible;

            // fill the progress bar completely
            progressBar.Width = progressBarMaxWidth;

            // update the score display
            txtScore.Text = "Score: " + score + " / " + questions.Count;
            txtQuestionNumber.Text = "Quiz Complete!";

            // set the final score text
            txtFinalScore.Text = "You scored " + score + " out of " + questions.Count + "!";

            // set result feedback message based on score
            double percentage = ((double)score / questions.Count) * 100;

            // store the final score summary so MainWindow can log it
            FinalScoreSummary = "Quiz completed - Score: " + score + " / " + questions.Count + " (" + (int)percentage + "%)";

            if (percentage >= 90)
            {// start of if
                txtResultMessage.Text = "Outstanding! You are a true Cybersecurity Pro!\nYou have excellent knowledge to protect yourself online.";
            }// end of if
            else if (percentage >= 70)
            {// start of else if
                txtResultMessage.Text = "Great job! You have a solid understanding of cybersecurity.\nKeep learning to stay ahead of the threats!";
            }// end of else if
            else if (percentage >= 50)
            {// start of else if
                txtResultMessage.Text = "Good effort! You know the basics but there is room to grow.\nKeep chatting with CYPHER to learn more!";
            }// end of else if
            else
            {// start of else
                txtResultMessage.Text = "Keep learning to stay safe online!\nChat with CYPHER about cybersecurity topics to boost your knowledge.";
            }// end of else

        }// end of method ShowResults


        // event - fires when Play Again button is clicked
        private void btnPlayAgain_Click(object sender, RoutedEventArgs e)
        {// start of btnPlayAgain_Click

            // reset all counters
            currentQuestionIndex = 0;
            score = 0;
            totalAnswered = 0;
            questionAnswered = false;

            // hide results panel
            resultsPanel.Visibility = Visibility.Collapsed;

            // show next button again
            btnNext.Visibility = Visibility.Visible;

            // reload and shuffle the questions
            questions.Clear();
            LoadQuestions();
            ShuffleQuestions();

            // display the first question
            DisplayQuestion();

        }// end of btnPlayAgain_Click

        // private method - shuffles the questions list for variety on replay
        private void ShuffleQuestions()
        {// start of method ShuffleQuestions

            // create a random object
            Random rng = new Random();

            // loop backwards through the list swapping random elements
            int n = questions.Count;
            while (n > 1)
            {// start of while
                n--;
                int k = rng.Next(n + 1);
                QuizQuestion temp = questions[k];
                questions[k] = questions[n];
                questions[n] = temp;
            }// end of while

        }// end of method ShuffleQuestions

    }// end of class

}// end of namespace

