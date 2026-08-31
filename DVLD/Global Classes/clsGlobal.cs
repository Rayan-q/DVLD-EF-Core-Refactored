
using Microsoft.Win32;
using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Xml.Serialization;
using UsersBusinessL;

namespace DVLD.Global_Classes
{
    /// <summary>
    /// This class is used as a descriptive attribute for classes
    /// </summary>
    public class DescribeAttribute : Attribute
    {
        public string Description { get; set; }
        public DescribeAttribute(string description)
        {
            this.Description = description; 
        }
    }

    /// <summary>
    /// This class contains members and methods used accross the entire system
    /// </summary>
    internal static class clsGlobal
    {
        /// <summary>
        /// This user object repreasents the current logged in user
        /// </summary>
        public static clsUser CurrentGlobalUser = new clsUser();

        [Obsolete("This method is not suggested to store sensitive information, use SaveUserInfoInRegistry for better protection")]
        [Describe("Used to save user info to text file")]
        public static bool SaveUsernameAndPasswordToFile(string username, string password)
        {
            try
            {
                File.WriteAllLines("DVLDUserInfo", new[] { username, password });
                return true;
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Saving User Info Failed: " + ex.Message);
                return false;
            }
        }
        public static bool SaveUserInfoInRegistry(string Username, string Password)
        {

            try
            {
                string UserInfoHolderPath = @"HKEY_CURRENT_USER\SOFTWARE\DVLDUserInfo";
                string UserNameHolder = "UserNameHolder";
                string PasswordHolder = "PasswordHolder";

                Registry.SetValue(UserInfoHolderPath, UserNameHolder, Username);
                Registry.SetValue(UserInfoHolderPath, PasswordHolder, Password);
                return true;

            }
            catch (Exception ex)
            {
                string sourceName = "DVLD";

                if(!EventLog.SourceExists(sourceName))
                {
                    EventLog.CreateEventSource(sourceName, "Application");
                }

                EventLog.WriteEntry(sourceName, ex.Message, EventLogEntryType.Error);

                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }

        }

        public static bool GetStoredCredential(ref string Username, ref string Password)
        {
            //this will get the stored username and password and will return true if found and false if not found.
            try
            {
                string UserInfoHolderPath = @"HKEY_CURRENT_USER\SOFTWARE\DVLDUserInfo";

                // We use concatination to reach the value name
                string UsernameHolder = "UserNameHolder";
                string PasswordHolder = "PasswordHolder";

                string _username = Registry.GetValue(UserInfoHolderPath, UsernameHolder, null) as string;
                string _password = Registry.GetValue(UserInfoHolderPath, PasswordHolder, null) as string;

                if(_username != "" && _password != "")
                {
                    Username = _username;
                    Password = _password;
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                string sourceName = "DVLD";

                if (!EventLog.SourceExists(sourceName))
                {
                    EventLog.CreateEventSource(sourceName, "Application");
                }

                EventLog.WriteEntry(sourceName, ex.Message, EventLogEntryType.Error);

                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }

        }

        [Conditional("Encrypted_Password")]
        public static void ComputeHash(ref string input)
        {
            //SHA is Secutred Hash Algorithm.
            // Create an instance of the SHA-256 algorithm
            using (SHA256 sha256 = SHA256.Create())
            {
                // Compute the hash value from the UTF-8 encoded input string
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));


                // Convert the byte array to a lowercase hexadecimal string and stores it into the input paramter
                input = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T">Generice type accpets any type</typeparam>
        /// <param name="obj">Model which is mapped to</param>
        /// <param name="userId">User who makes the draft</param>
        /// <param name="folderName">The path wehere the draft is saved</param>
        /// <returns></returns>
        public static bool SerializeObject<T>(T obj, int userId, string folderName)
        {
            // Get the path next to EXE
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string folderPath = Path.Combine(baseDirectory, folderName);

            // Create folder if does not exist
            if(!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string fileName = $"userId{userId}Draft.xml";
            string fullPath = Path.Combine(folderPath, fileName);

            XmlSerializer serializer = new XmlSerializer(typeof(T));
            try
            {
                using (TextWriter writer = new StreamWriter(fullPath))
                {
                    serializer.Serialize(writer, obj);
                }
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }
        }

        public static bool DeserializeObject<T>(ref T obj, string fullPath)
        {

            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(T));

                using (TextReader reader = new StreamReader(fullPath))
                {
                    obj = (T)serializer.Deserialize(reader);
                }
                return true;
            }

            catch (Exception ex)
            {
                return false;
            }
            
        }

        public static void ClearDraft()
        {
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string folderPath = Path.Combine(baseDirectory, "PeopleDrafts");

            string fileName = $"userId{clsGlobal.CurrentGlobalUser.UserID}Draft.xml";
            string fullPath = Path.Combine(folderPath, fileName);

            try
            {
                if (File.Exists(fullPath))
                    File.Delete(fullPath);
            }
            catch (Exception ex)
            {
                string sourceName = "DVLD";

                if (!EventLog.SourceExists(sourceName))
                {
                    EventLog.CreateEventSource(sourceName, "Application");
                }

                EventLog.WriteEntry(sourceName, ex.Message, EventLogEntryType.Error);
            }
           
        }

        public async static Task ExportToCSVAsync(DataTable dt, string filePath, CancellationToken token)
        {
            // Ensure the data table actually contains records
            if (dt == null || dt.Rows.Count == 0)
            {
                throw new ArgumentException("The data table is empty or null.");
            }

            // Use UTF8 encoding to properly handle special characters or names
            using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                // 1. Write the Header Row (Column Names)
                string[] columnNames = new string[dt.Columns.Count];// Get the number of columns to initilize the array
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    token.ThrowIfCancellationRequested();
                    columnNames[i] = EscapeCSVValue(dt.Columns[i].ColumnName);// Fill the array with the names of columns
                }
                await writer.WriteLineAsync(string.Join(",", columnNames));// Write the column names to files

                // 2. Write Data Rows
                foreach (DataRow row in dt.Rows)
                {
                    token.ThrowIfCancellationRequested();

                    string[] cellValues = new string[dt.Columns.Count];// get the number of columns for a row
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        cellValues[i] = EscapeCSVValue(row[i].ToString());// get the cell
                    }
                    await writer.WriteLineAsync(string.Join(",", cellValues));// write the entire row to files
                }
            }
        }

        // Helper method to sanitize values containing commas or quotes
        private static string EscapeCSVValue(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";

            // If the value contains a comma, new line, or quote, it must be enclosed in quotes
            if (value.Contains(",") || value.Contains("\"") || value.Contains("\r") || value.Contains("\n"))
            {
                // Escape any existing double quotes by doubling them up
                value = value.Replace("\"", "\"\"");
                return $"\"{value}\"";
            }

            return value;
        }
    }
}
