/*
Student Name: Masooma Haidari
Date: 2023-12-07
Description: The task for this assignment is to write a succinct college admissions application in C#. 
Administrators of student records oversee information such as name, email, SIN, grade in high school, and results of admission tests. 
Some of the main features of the user-friendly interface are eligibility checks, registration, updating, removing, and loading/saving data to a JSON file. 
Specific details are handled by the Program and Campus classes, and the app enables effective data management, duplicate prevention, and input integrity. 
Access keys and appropriate exception handling make it a simplified method for managing college admissions.
*/


using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment5.MasoomaH
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
