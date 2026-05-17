using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;

namespace Jagex_Jav_Translator
{
    internal static class Program
    {
        static void Launcher(string fileLocation, string arg)
        {
            //MessageBox.Show(fileLocation, arg);
            string usefulBit = arg.Substring(9);
            //MessageBox.Show(usefulBit);
            Process launch = new Process();
            launch.StartInfo.FileName = $"\"{fileLocation}\"";
            launch.StartInfo.Arguments = $" --jav_config \"http{usefulBit}\"";
            launch.Start();
            //Process.Start($"\"{fileLocation}\" --jav_config \"http{usefulBit}\"");
        }
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new Form1());
            }
            else
            {
                try
                {
                    string runeLocation = File.ReadAllText($"C:\\Users\\{Environment.UserName}\\RuneLite_Location.txt");
                    Launcher(runeLocation, args[0]);
                }
                catch (Exception e)
                {
                    OpenFileDialog runeliteFileDialog = new OpenFileDialog();
                    runeliteFileDialog.Title = "Find RuneLite";
                    runeliteFileDialog.Filter = "Excecutable Files (*.exe) | *.exe";

                    if (runeliteFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        
                        //MessageBox.Show(e.Message);
                        //MessageBox.Show(Directory.GetCurrentDirectory());
                        File.WriteAllText($"C:\\Users\\{Environment.UserName}\\RuneLite_Location.txt", runeliteFileDialog.FileName);
                        //MessageBox.Show(runeliteFileDialog.FileName, "EEEEE");
                        Launcher(runeliteFileDialog.FileName, args[0]);
                    }
                }
                
            }
        }
    }
}
