using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Memory class - stores and recalls user information
// saves to text files so data is remembered between sessions
namespace CyberChatbot__Part2
{// start of namespace
    public class Memory
    {// start of class

        // global variable - dictionary to store user information in memory
        private Dictionary<string, string> memoryStore = new Dictionary<string, string>();

        // global variable - file names for saving data
        private string namesFile = "user_names.txt";
        private string interestsFile = "interested_topic.txt";

        // constructor
        public Memory()
        {// start of constructor

            // create the files if they dont exist yet
            if (!File.Exists(namesFile))
            {// start of if
                File.AppendAllText(namesFile, "auto_create\n");
            }// end of if

            if (!File.Exists(interestsFile))
            {// start of if
                File.AppendAllText(interestsFile, "auto_create\n");
            }// end of if

        }// end of constructor

        // method to check if user has visited before
        // returns true if returning user , false if new user
        public bool IsReturningUser(string name)
        {// start of method IsReturningUser

            // check if the names file exists
            if (!File.Exists(namesFile))
            {// start of if
                return false;
            }// end of if

            // read all names from the file
            string[] names = File.ReadAllLines(namesFile);

            // loop through each name
            foreach (string savedName in names)
            {// start of foreach

                // check if the name matches - not case sensitive
                if (savedName.ToLower().Trim() == name.ToLower().Trim())
                {// start of if
                    return true;
                }// end of if

            }// end of foreach

            // name not found - new user
            return false;

        }// end of method IsReturningUser

        // method to save a new user name to the file
        public void SaveUserName(string name)
        {// start of method SaveUserName

            // only save if not already saved
            if (!IsReturningUser(name))
            {// start of if
                File.AppendAllText(namesFile, name + "\n");
            }// end of if

        }// end of method SaveUserName

        // method to save user interest to file
        public void SaveInterest(string username, string interest)
        {// start of method SaveInterest

            // check if file exists
            if (!File.Exists(interestsFile))
            {// start of if
                File.AppendAllText(interestsFile, "auto_create\n");
            }// end of if

            // read all lines
            string[] lines = File.ReadAllLines(interestsFile);
            bool userFound = false;

            // loop through lines to find the user
            for (int i = 0; i < lines.Length; i++)
            {// start of for loop

                // check if this line belongs to this user
                if (lines[i].StartsWith(username))
                {// start of if

                    // update existing interests
                    lines[i] = username + " interested in: " + interest;
                    File.WriteAllLines(interestsFile, lines);
                    userFound = true;
                    break;

                }// end of if

            }// end of for loop

            // if user not found add a new line
            if (!userFound)
            {// start of if
                File.AppendAllText(interestsFile, username + " interested in: " + interest + "\n");
            }// end of if

            // also store in dictionary
            StoreMemory("interest", interest);

        }// end of method SaveInterest

        // method to get user interests from file
        public string GetInterests(string username)
        {// start of method GetInterests

            // check if file exists
            if (!File.Exists(interestsFile))
            {// start of if
                return string.Empty;
            }// end of if

            // read all lines
            string[] lines = File.ReadAllLines(interestsFile);

            // loop through lines
            foreach (string line in lines)
            {// start of foreach

                // find the user's line
                if (line.StartsWith(username))
                {// start of if

                    // get the interests part after the colon
                    int colonIndex = line.IndexOf("interested in:");
                    if (colonIndex >= 0)
                    {// start of if
                        return line.Substring(colonIndex + 14).Trim();
                    }// end of if

                }// end of if

            }// end of foreach

            // return empty if no interests found
            return string.Empty;

        }// end of method GetInterests

        // method to store information into the dictionary
        public void StoreMemory(string key, string value)
        {// start of method StoreMemory

            // check if the key already exists
            if (memoryStore.ContainsKey(key))
            {// start of if
                memoryStore[key] = value;
            }// end of if
            else
            {// start of else
                memoryStore.Add(key, value);
            }// end of else

        }// end of method StoreMemory

        // method to recall information from the dictionary
        public string RecallMemory(string key)
        {// start of method RecallMemory

            // check if the key exists
            if (memoryStore.ContainsKey(key))
            {// start of if
                return memoryStore[key];
            }// end of if

            return string.Empty;

        }// end of method RecallMemory

        // method to check if a key exists in memory
        public bool HasMemory(string key)
        {// start of method HasMemory
            return memoryStore.ContainsKey(key);
        }// end of method HasMemory

    }// end of class
}// end of namespace
