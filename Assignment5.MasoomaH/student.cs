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
public class Student
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string SIN { get; set; }
    public string Email { get; set; }
    public string HighSchoolGrade { get; set; }
    public string AdmissionGrade { get; set; }
    public string SelectedProgram { get; set; }
    public string SelectedLocation { get; set; }
}