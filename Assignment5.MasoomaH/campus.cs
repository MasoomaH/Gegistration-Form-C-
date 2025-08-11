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
using System.Text;
using System.Threading.Tasks;

namespace Assignment5.MasoomaH
{
    public class Campus
    {
        public int HSGradeReq { get; set; }
        public int AdmissionTSReq { get; set; }
        public int RegFees { get; set; }
        public List<program1> AvailablePrograms { get; set; }

        public Campus(int hsGradeReq, int admissionTSReq, int regFees)
        {
            HSGradeReq = hsGradeReq;
            AdmissionTSReq = admissionTSReq;
            RegFees = regFees;
            AvailablePrograms = new List<program1>();
        }
    }
}