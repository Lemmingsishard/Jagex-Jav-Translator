using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;
using System.IO;

namespace Jagex_Jav_Translator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void changesButton_Click(object sender, EventArgs e)
        {
            RegistryKey javKey = Registry.CurrentUser.OpenSubKey(@"Software\\Classes\\jagex-jav\\shell\\open\\command", true);
            if (javKey != null)
            {
                /*Console.WriteLine("testing");
                Console.WriteLine(javKey.Name);
                Console.WriteLine(javKey.GetValue(""));*/
                javKey.SetValue("", $"\"{Directory.GetCurrentDirectory()}\\Jagex-Jav-Translator.exe\" \"%1\"");
                javKey.Close();
                MessageBox.Show("Done!!!", "Done!!!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            RegistryKey javKey = Registry.CurrentUser.OpenSubKey(@"Software\\Classes\\jagex-jav\\shell\\open\\command", true);
            if (javKey != null)
            {
                javKey.SetValue("", "\"C:\\Users\\somer\\OneDrive\\jagexcache\\jagexlauncher\\bin\\JagexLauncher.exe\" \"oldschool\" \"C:\\Users\\somer\\OneDrive\\jagexcache\\jagexlauncher\\oldschool\\oldschool.prm\" \"%1\"");
                javKey.Close();
                MessageBox.Show("Done!!!", "Done!!!");
            }
        }
    }
}
