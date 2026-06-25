using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

// ascii_logo class - converts logo jpg image into ASCII art and returns it as a string for WPF display
namespace CyberChatbot__Part2
{// start of namespace
    public class ascii_logo
    {// start of class

        // global variable to store the generated ASCII art string
        private string asciiResult = string.Empty;

        // constructor - runs when the class is created
        public ascii_logo()
        {// start of constructor

            // call the ascii method
            asci();

        }// end of constructor

        // public method to return the ASCII art string to the GUI
        public string getAsciiArt()
        {// start of method getAsciiArt

            // return the generated ASCII art
            return asciiResult;

        }// end of method getAsciiArt

        // private method to convert the logo image to ASCII art
        private void asci()
        {// start of method

            // auto get the full path and combine with logo filename
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logo.jpg");

            // create a string builder to build the ASCII art string
            StringBuilder sb = new StringBuilder();

            try
            {// start of try - in case the image file is not found

                // check if the file exists first
                if (!File.Exists(path))
                {// start of if
                    asciiResult = "[ CYPHER - Cybersecurity Assistant ]";
                    return;
                }// end of if

                // load the logo image
                System.Drawing.Bitmap image = new System.Drawing.Bitmap(path);

                // resize for better GUI fit
                int width = 80;
                int height = 40;

                // use fully qualified name to avoid conflict with System.Windows.Media
                System.Drawing.Bitmap resized = new System.Drawing.Bitmap(image, new System.Drawing.Size(width, height));

                // asciiChars holds the characters we use to represent pixels
                // dark pixels use @ and # , light pixels use . and space
                string asciiChars = "@#S%?*+;:,. ";

                // start by the height
                for (int y = 0; y < resized.Height; y++)
                {// start of height loop

                    // then width
                    for (int x = 0; x < resized.Width; x++)
                    {// start of width loop

                        // get the pixel colour on x and y
                        // use fully qualified name to avoid conflict
                        System.Drawing.Color pixel = resized.GetPixel(x, y);

                        // convert to grayscale
                        // we average the Red , Green and Blue values to get brightness
                        int gray = (pixel.R + pixel.G + pixel.B) / 3;

                        // map grayscale to ASCII
                        // this converts the brightness (0-255) to an index in asciiChars
                        int index = (gray * (asciiChars.Length - 1)) / 255;

                        // append the character that matches this pixel to the string builder
                        sb.Append(asciiChars[index]);

                    }// end of width loop

                    // move to the next line after each row of pixels
                    sb.AppendLine();

                }// end of height loop

                // store the result in the global variable
                asciiResult = sb.ToString();

            }// end of try
            catch (Exception)
            {// start of catch - if image not found use a default message
                asciiResult = "[ CYPHER - Cybersecurity Assistant ]";
            }// end of catch

        }// end of method asci

    }// end of class
}// end of namespace
