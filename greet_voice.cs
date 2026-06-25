using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Media;
using System.IO;

// Part 2 - WPF version updated

// greet_voice class - plays the WAV greeting when the application starts
namespace CyberChatbot__Part2
{// start of namespace
    class greet_voice
    {// start of class

        // global variable - auto path to find where the project is running from
        string path = AppDomain.CurrentDomain.BaseDirectory;

        // constructor - this runs automatically when we create an instance of this class
        public greet_voice()
        {// start of constructor

            // call the voice method when the class is created
            voice();

        }// end of constructor

        // private method to play the voice greeting
        private void voice()
        {// start of method

            try
            {// start of try

                // combine the base path with the wav file name
                string joined_path = Path.Combine(path, "greet.wav");

                // check if the file exists before trying to play it
                if (File.Exists(joined_path))
                {// start of if

                    // create an instance for the SoundPlayer class
                    SoundPlayer voice_play = new SoundPlayer(joined_path);

                    // load the audio file
                    voice_play.Load();

                    // play the audio and wait until it finishes before moving on
                    voice_play.PlaySync();

                }// end of if
                else
                {// start of else

                    // file not found - do nothing and continue
                    System.Diagnostics.Debug.WriteLine("greet.wav not found at: " + joined_path);

                }// end of else

            }// end of try
            catch (Exception ex)
            {// start of catch
                // if sound fails do nothing - app continues normally
                System.Diagnostics.Debug.WriteLine("Sound error: " + ex.Message);
            }// end of catch

        }// end of method voice

    }// end of class
}// end of namespace
