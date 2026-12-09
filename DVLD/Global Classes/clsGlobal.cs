using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_Buisness;
using DVLD_Bussiness;
using System.Security.Cryptography;

namespace DVLD.Classes
{
    internal static  class clsGlobal
    {

        public static clsUser CurrentUser;

        public static bool RememberUsernameAndPassword(string Username, string Password, bool remember)
        {

            try
            {
                Properties.Settings1.Default.RememberMe = remember;
              
            
                    Properties.Settings1.Default.UserName = Username;
                    Properties.Settings1.Default.UserPassword = Password;
                
                //this will get the current project directory folder.


                // Define the path to the text file where you want to save the data

                Properties.Settings1.Default.Save();



                  return true;
             
            }
            catch (Exception ex)
            {
               MessageBox.Show ($"An error occurred: {ex.Message}");
                return false;
            }

        }

        public static bool GetStoredCredential(ref string Username, ref string Password)
        {
            //this will get the stored username and password and will return true if found and false if not found.
            try
            {
                //gets the current project's directory
                Username = "";
                Password = "";
                // Check if the file exists before attempting to read it
                if (!Properties.Settings1.Default.RememberMe)
                {
                    return false;
                }

            Username = Properties.Settings1.Default.UserName;
                Password = Properties.Settings1.Default.UserPassword;
                return  !String.IsNullOrWhiteSpace(Username);
                
            }
            catch (Exception ex)
            {
                MessageBox.Show ($"An error occurred: {ex.Message}");
                return false;   
            }

        }
        public static void RememberMe(bool remember)
        {
            Properties.Settings1.Default.RememberMe = remember;
            Properties.Settings1.Default.Save();
        }

         public static string hashPassword(string input)
        {
            if (String.IsNullOrEmpty(input))
                return String.Empty;
             // here the incrypting the inpiut using hash has256
            using (SHA256 sha256=SHA256.Create())
            {
                byte[] shaInput = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));

                return BitConverter.ToString(shaInput).Replace("_", "").ToLower();

            }

           
        }
    }
       

}
