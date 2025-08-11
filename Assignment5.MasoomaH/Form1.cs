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
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic;
using System.Windows.Forms;


namespace Assignment5.MasoomaH
{
    public partial class Form1 : Form
    {
        private Student selectedStudent = null;
        public Form1()
        {
            InitializeComponent();
            LoadAdmissionTestScoreAndHighSchoolGradeRanges();
            dataGridView1.CellClick += dataGridView1_CellContentClick;
            textBox5.Text = "";
            textBox6.Text = "";
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

                //This part will Populate the form elements with data from the selected row
                textBox1.Text = selectedRow.Cells[0].Value?.ToString();
                textBox2.Text = selectedRow.Cells[1].Value?.ToString();
                textBox3.Text = selectedRow.Cells[2].Value?.ToString();
                textBox4.Text = selectedRow.Cells[3].Value?.ToString();
                comboBox2.SelectedItem = selectedRow.Cells[4].Value?.ToString();
                comboBox1.SelectedItem = selectedRow.Cells[5].Value?.ToString();
                comboBox3.SelectedItem = selectedRow.Cells[6].Value?.ToString();
                comboBox4.SelectedItem = selectedRow.Cells[7].Value?.ToString();
                
                string selectedProgramName = selectedRow.Cells[7].Value?.ToString();
                string selectedLocation = selectedRow.Cells[6].Value?.ToString();

                //Here we will Set the selected program in comboBox4
                foreach (program1 program in comboBox4.Items)
                {
                    if (program.ProgramName == selectedProgramName)
                    {
                        comboBox4.SelectedItem = program;
                        break;
                    }
                }

                // In this part, we will Set the selected location in comboBox3
                comboBox3.SelectedItem = selectedLocation;
            }
        }
        private void LoadAdmissionTestScoreAndHighSchoolGradeRanges()
        {
            // we will Load admission test score ranges
            for (int i = 10; i <= 90; i += 10)
            {
                comboBox1.Items.Add($"{i}");
            }
            // The , we will Load high school grade ranges
            for (int i = 10; i <= 90; i += 10)
            {
                comboBox2.Items.Add($"{i}");
            }
        }
        private string ValidateInput()
        {
            StringBuilder errorMessageBuilder = new StringBuilder();

            // This line will Validate First Name
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                errorMessageBuilder.AppendLine("Please enter a valid first name.");
            }

            // This line will Validate Last Name
            if (string.IsNullOrWhiteSpace(textBox4.Text))
            {
                errorMessageBuilder.AppendLine("Please enter a valid last name.");
            }
            // We will Validate Email here
            if (string.IsNullOrWhiteSpace(textBox2.Text) || !textBox2.Text.Contains("@"))
            {
                errorMessageBuilder.AppendLine("Please enter a valid email address.");
            }
            // We will Validate SIN here
            if (string.IsNullOrWhiteSpace(textBox3.Text) || textBox3.Text.Length != 9)
            {
                errorMessageBuilder.AppendLine("Please enter a valid SIN (unique value).");
            }
            // Will Validate High School Grade
            if (string.IsNullOrWhiteSpace(comboBox2.SelectedItem?.ToString()))
            {
                errorMessageBuilder.AppendLine("Please select a valid high school grade.");
            }
            // Will Validate Admission Test Score here
            if (string.IsNullOrWhiteSpace(comboBox1.SelectedItem?.ToString()))
            {
                errorMessageBuilder.AppendLine("Please select a valid admission test score.");
            }
            return errorMessageBuilder.ToString().Trim();
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
        
            // We will Get the selected program from comboBox4 here
            program1 selectedProgram = comboBox4.SelectedItem as program1;

            // Then will Set study period and total cost based on the selected program
            SetStudyPeriodAndTotalCost(selectedProgram?.ProgramName);
        }
        private void SetStudyPeriodAndTotalCost(string selectedProgram)
        {
            // In bthis line, we will Set default values if the program is not recognized
            string studyPeriod = "1 - 3 years";
            decimal totalCostPerYear = 10000; 

            // We Modify study period and total cost based on the selected program here
            switch (selectedProgram)
            {
                case "Computer Science":
                    studyPeriod = "4 years";
                    totalCostPerYear = 15000;
                    break;

                case "Engineering":
                    studyPeriod = "5 years";
                    totalCostPerYear = 18000;
                    break;

                case "Business Administration":
                    studyPeriod = "3 years";
                    totalCostPerYear = 12000;
                    break;

                case "French Literature":
                    studyPeriod = "4 years";
                    totalCostPerYear = 13000;
                    break;

                case "Civil Engineering":
                    studyPeriod = "5 years";
                    totalCostPerYear = 17000;
                    break;

                case "Marketing":
                    studyPeriod = "3 years";
                    totalCostPerYear = 11000;
                    break;

                case "Political Science":
                    studyPeriod = "4 years";
                    totalCostPerYear = 16000;
                    break;

                case "Information Technology":
                    studyPeriod = "3 years";
                    totalCostPerYear = 14000;
                    break;

                case "Economics":
                    studyPeriod = "4 years";
                    totalCostPerYear = 15000;
                    break;


                default:
                  
                    break;
            }
            // We will Set the values in the respective textboxes in this line
            textBox5.Text = studyPeriod;
            textBox6.Text = totalCostPerYear.ToString("C"); 
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void AddLocationsToComboBox()
        {
            // Here will Clear existing items in comboBox3
            comboBox3.Items.Clear();

            // Then we will Get the selected values from comboBox1 and comboBox2
            if (int.TryParse(comboBox1.SelectedItem?.ToString(), out int value1) &&
                int.TryParse(comboBox2.SelectedItem?.ToString(), out int value2))
            {
                int average = (value1 + value2) / 2;

                if (average >= 50 && average <= 60)
                {
                    comboBox3.Items.Add("Ontario");
                    comboBox3.Items.Add("Quebec");
                    comboBox3.Items.Add("Ottawa");
                }
                else if (average > 60 && average <= 70)
                {
                    comboBox3.Items.Add("Manitoba");
                    comboBox3.Items.Add("British Columbia");
                    comboBox3.Items.Add("Prince Edward Island");
                }
                else if (average > 70 && average <= 90)
                {
                    comboBox3.Items.Add("Saskatchewan");
                    comboBox3.Items.Add("Ontario");
                    comboBox3.Items.Add("Nova Scotia");
                }
                else if (average > 90 && average <= 100)
                {
                    comboBox3.Items.Add("Newfoundland");
                    comboBox3.Items.Add("British Columbia");
                    comboBox3.Items.Add("Saskatchewan");
                }
            }
            // In this line , we will Subscribe to the SelectedIndexChanged event for comboBox3
            comboBox3.SelectedIndexChanged += comboBox3_SelectedIndexChanged;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            // Then will Get the selected values from comboBox1 and comboBox2
            if (int.TryParse(comboBox1.SelectedItem?.ToString(), out int value1) &&
                int.TryParse(comboBox2.SelectedItem?.ToString(), out int value2))
            {
                int average = (value1 + value2) / 2;

                // We Check if the average is 50 or less
                if (average <= 50)
                {
                    // Then will Display an error message
                    MessageBox.Show("Error: There are no available programs for the provided grades and test scores.");
                }
                else
                {
                    // We Add locations to comboBox3 based on the average of comboBox1 and comboBox2
                    AddLocationsToComboBox();

                    // And will Call the ValidateInput function and get the error messages
                    string errorMessages = ValidateInput();

                    // Will Check if there are any error messages
                    if (string.IsNullOrEmpty(errorMessages))
                    {
                        // Then Perform further actions if the input is valid
                        MessageBox.Show("Please proceed with further actions by choosing a location from below.");
                        comboBox3.SelectedIndex = -1;
                    }
                    else
                    {
                        // Then will Display a message with all the error messages
                        MessageBox.Show("Input validation failed. Please correct the errors:\n\n" + errorMessages);
                    }
                }
            }
            else
            {
                // We Handle the case where parsing fails
                MessageBox.Show("Error: Unable to parse selected values from comboBox1 and comboBox2.");
            }
        }
        private void PopulateCitiesComboBox()
        {
            // In here, we will Clear previous items
            comboBox3.Items.Clear();

            // Then we Get the selected values from comboBox1 and comboBox2
            if (int.TryParse(comboBox1.SelectedItem?.ToString(), out int value1) &&
                int.TryParse(comboBox2.SelectedItem?.ToString(), out int value2))
            {
                int average = (value1 + value2) / 2;

                if (average > 50)
                {
                    if (average >= 50 && average <= 60)
                    {
                        AddCitiesToComboBox("Toronto", "Montreal", "Ottawa");
                    }
                    else if (average > 60 && average <= 70)
                    {
                        AddCitiesToComboBox("Winnipeg", "Vancouver", "Charlottetown");
                    }
                    else if (average > 70 && average <= 90)
                    {
                        AddCitiesToComboBox("Regina", "Toronto", "Halifax");
                    }
                    else if (average > 90 && average <= 100)
                    {
                        AddCitiesToComboBox("St. John's", "Vancouver", "Regina");
                    }
                }
                else
                {
                    // Here will Display an error message for average grades less than or equal to 50
                    MessageBox.Show("Error: There are no available programs for the provided grades and test scores.");
                }
            }
        }
        private void AddCitiesToComboBox(params string[] cities)
        {
            comboBox3.Items.AddRange(cities);
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Then we will Load programs based on the selected location
            LoadPrograms();
        }
        private void LoadPrograms()
        {
            // Here will Clear existing items in comboBox4
            comboBox4.Items.Clear();
            // Then we Get the selected location from comboBox3
            string selectedLocation = comboBox3.SelectedItem?.ToString();

            // We will Add programs based on the selected location
            switch (selectedLocation)
            {
                case "Ontario":
                    comboBox4.Items.Add(new program1("Marketing", 12000, 3));
                    comboBox4.Items.Add(new program1("Computer Science", 15000, 4));
                    comboBox4.Items.Add(new program1("Engineering", 18000, 5));
                   
                    break;

                case "Quebec":
                    comboBox4.Items.Add(new program1("French Literature", 13000, 4));
                    comboBox4.Items.Add(new program1("Civil Engineering", 17000, 5));
                    comboBox4.Items.Add(new program1("Business Administration", 12000, 3));
                   
                    break;

                case "Ottawa":
                    comboBox4.Items.Add(new program1("Political Science", 16000, 4));
                    comboBox4.Items.Add(new program1("Information Technology", 14000, 3));
                    comboBox4.Items.Add(new program1("Economics", 15000, 4));
                   
                    break;

                case "Nova Scotia":
                    comboBox4.Items.Add(new program1("Biology", 13000, 4));
                    comboBox4.Items.Add(new program1("History", 14000, 4));
                    comboBox4.Items.Add(new program1("Chemistry", 15000, 4));
                   
                    break;

                case "Saskatchewan":
                    comboBox4.Items.Add(new program1("Physics", 13000, 4));
                    comboBox4.Items.Add(new program1("Mathematics", 14000, 4));
                    comboBox4.Items.Add(new program1("Geology", 15000, 4));
                   
                    break;

                case "Manitoba":
                    comboBox4.Items.Add(new program1("Political Science", 13000, 4));
                    comboBox4.Items.Add(new program1("Information Technology", 14000, 3));
                    comboBox4.Items.Add(new program1("Economics", 15000, 4));
            
                    break;

                case "British Columbia":
                    comboBox4.Items.Add(new program1("Political Science", 13000, 4));
                    comboBox4.Items.Add(new program1("Information Technology", 14000, 3));
                    comboBox4.Items.Add(new program1("Economics", 15000, 4));
                    
                    break;

                case "Prince Edward Island":
                    comboBox4.Items.Add(new program1("Political Science", 13000, 4));
                    comboBox4.Items.Add(new program1("Information Technology", 14000, 3));
                    comboBox4.Items.Add(new program1("Economics", 15000, 4));
                    
                    break;


                default:
                  
                    break;
            }
        }
        // In this line, we will Check if SIN already exists in comboBox5
        private bool IsSINAlreadyExistsInComboBox(string sin)
        {
            return comboBox5.Items.Contains(sin);
        }
        private void AddStudent()
        {
            // We will Retrieve input values
            string firstName = textBox1.Text;
            string lastName = textBox4.Text;
            string sin = textBox3.Text;
            string email = textBox2.Text;
            string highSchoolGrade = comboBox2.SelectedItem?.ToString();
            string admissionGrade = comboBox1.SelectedItem?.ToString();
            string selectedProgram = comboBox4.SelectedItem?.ToString();
            string selectedLocation = comboBox3.SelectedItem?.ToString();

            // And will Check if SIN is not empty
            if (!string.IsNullOrEmpty(sin))
            {
                // We Check if SIN already exists in comboBox5
                if (!IsSINAlreadyExistsInComboBox(sin))
                {
                    // Then if SIN is unique, add it to comboBox5
                    comboBox5.Items.Add(sin);
                }
                else
                {
                    // WILL Display a message for duplicate SIN
                    MessageBox.Show("The provided SIN is already registered.", "Duplicate SIN",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return; 
                }
            }

            // Will Validate other fields here
            if (!string.IsNullOrEmpty(firstName) && !string.IsNullOrEmpty(lastName) && !string.IsNullOrEmpty(email)
                && !string.IsNullOrEmpty(highSchoolGrade) && !string.IsNullOrEmpty(admissionGrade)
                && !string.IsNullOrEmpty(selectedProgram) && !string.IsNullOrEmpty(selectedLocation))
            {
                // Will Add the data to DataGridView
                dataGridView1.Rows.Add(firstName, lastName, sin, email, highSchoolGrade, admissionGrade, selectedLocation, selectedProgram);

                // And then Clear input fields
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                textBox5.Text = "";
                textBox6.Text = "";

                comboBox2.SelectedIndex = -1;
                comboBox1.SelectedIndex = -1;
                comboBox4.SelectedIndex = -1;
                comboBox3.SelectedIndex = -1;

                // Then will Clear the program and study period information
                textBox5.Text = "";
                textBox6.Text = "";
            }
            else
            {
                //Will Display a message for incomplete information
                MessageBox.Show("Please provide all the necessary details and select a program.", "Incomplete Information",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            {
                // We will Retrieve input values
                string firstName = textBox1.Text;
                string lastName = textBox4.Text;
                string sin = textBox3.Text;
                string email = textBox2.Text;
                string highSchoolGrade = comboBox2.SelectedItem?.ToString();
                string admissionGrade = comboBox1.SelectedItem?.ToString();
                string selectedProgram = comboBox4.SelectedItem?.ToString();
                string selectedLocation = comboBox3.SelectedItem?.ToString();

                // Then we Check if SIN is not empty
                if (!string.IsNullOrEmpty(sin))
                {
                    // Then will Check if SIN already exists in comboBox5
                    if (!IsSINAlreadyExistsInComboBox(sin))
                    {
                        // If SIN is unique, will add it to comboBox5
                        comboBox5.Items.Add(sin);
                    }
                    else
                    {
                        // Will Display a message for duplicate SIN
                        MessageBox.Show("The provided SIN is already registered.", "Duplicate SIN",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return; 
                    }
                }

                // Will Validate other fields
                if (!string.IsNullOrEmpty(firstName) && !string.IsNullOrEmpty(lastName) && !string.IsNullOrEmpty(email)
                    && !string.IsNullOrEmpty(highSchoolGrade) && !string.IsNullOrEmpty(admissionGrade)
                    && !string.IsNullOrEmpty(selectedProgram) && !string.IsNullOrEmpty(selectedLocation))
                {
                    
                    //And Add data to DataGridView
                    dataGridView1.Rows.Add(firstName, lastName, sin, email, highSchoolGrade, admissionGrade, selectedLocation , selectedProgram);

                    //Then we Clear input fields
                    textBox1.Text = "";
                    textBox2.Text = "";
                    textBox3.Text = "";
                    textBox4.Text = "";
                    textBox5.Text = "";
                    textBox6.Text = "";
                    
                    comboBox2.SelectedIndex = -1;
                    comboBox1.SelectedIndex = -1;
                    comboBox4.SelectedIndex = -1;
                    comboBox3.SelectedIndex = -1;

                    //And then Clear the program and study period information
                    textBox5.Text = "";
                    textBox6.Text = "";
                }
                else
                {
                    // We will Display a message for incomplete information
                    MessageBox.Show("Please provide all the necessary details and select a program.", "Incomplete Information",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                // Create a list to store the records for serialization
                List<Student> records = new List<Student>();

                // Iterate through the DataGridView and populate the records list
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    // Assuming the order of columns in the DataGridView matches the order of properties in StudentRecord
                    Student record = new Student
                    {
                        FirstName = row.Cells[0].Value?.ToString(),
                        LastName = row.Cells[1].Value?.ToString(),
                        SIN = row.Cells[2].Value?.ToString(),
                        Email = row.Cells[3].Value?.ToString(),
                        HighSchoolGrade = row.Cells[4].Value?.ToString(),
                        AdmissionGrade = row.Cells[5].Value?.ToString(),
                        SelectedProgram = row.Cells[6].Value?.ToString(),
                        SelectedLocation = row.Cells[7].Value?.ToString()
                    };

                    records.Add(record);
                }

                // We will make a JSON string
                StringBuilder jsonBuilder = new StringBuilder();
                jsonBuilder.AppendLine("[");
                foreach (var record in records)
                {
                    jsonBuilder.AppendLine($"  {{");
                    jsonBuilder.AppendLine($"    \"FirstName\": \"{record.FirstName}\",");
                    jsonBuilder.AppendLine($"    \"LastName\": \"{record.LastName}\",");
                    jsonBuilder.AppendLine($"    \"SIN\": \"{record.SIN}\",");
                    jsonBuilder.AppendLine($"    \"Email\": \"{record.Email}\",");
                    jsonBuilder.AppendLine($"    \"HighSchoolGrade\": \"{record.HighSchoolGrade}\",");
                    jsonBuilder.AppendLine($"    \"AdmissionGrade\": \"{record.AdmissionGrade}\",");
                    jsonBuilder.AppendLine($"    \"SelectedProgram\": \"{record.SelectedProgram}\",");
                    jsonBuilder.AppendLine($"    \"SelectedLocation\": \"{record.SelectedLocation}\"");
                    jsonBuilder.AppendLine($"  }}{(record != records.Last() ? "," : "")}");
                }
                jsonBuilder.AppendLine("]");

                // Then Specify the file path
                string filePath = @"C:\Users\masoo\source\repos\Assignment5.MasoomaH\student_records.json";

                // Then will Write the JSON string to the specified file path
                File.WriteAllText(filePath, jsonBuilder.ToString());

                // And Clear the DataGridView
                dataGridView1.Rows.Clear();

                // Then Clear input controls
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                comboBox2.SelectedIndex = -1;
                comboBox1.SelectedIndex = -1;
                comboBox3.SelectedIndex = -1;
                comboBox4.SelectedIndex = -1;
                comboBox5.SelectedIndex = -1;
            
                comboBox4.Items.Clear();

                comboBox4.Items.Clear();
                comboBox4.Text = "";

                // Will Show a success message here
                MessageBox.Show("Data successfully loaded to the server.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                //We will  Handle exceptions, log them, or display an error message
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
       
        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
        private void button3_Click(object sender, EventArgs e)
        {
            // Will Check if comboBox5 has a selected SIN
            if (comboBox5.SelectedItem != null)
            {
                string selectedSIN = comboBox5.SelectedItem.ToString();

                // Then we Prompt the user to confirm deletion
                DialogResult result = MessageBox.Show($"Are you sure you want to delete records for SIN: {selectedSIN}?",
                                                      "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // We will Find the row in dataGridView1 with the matching SIN
                    DataGridViewRow rowToDelete = null;
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.Cells[2].Value != null && row.Cells[2].Value.ToString() == selectedSIN)
                        {
                            rowToDelete = row;
                            break;
                        }
                    }

                    if (rowToDelete != null)
                    {
                        // Will Remove the found row from dataGridView1 here
                        dataGridView1.Rows.Remove(rowToDelete);

                        // And the Remove the selected SIN from comboBox5
                        comboBox5.Items.Remove(selectedSIN);

                        // Will clear the input fields here
                        ClearAllFields();

                        MessageBox.Show("Record deleted successfully.", "Deletion Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        // We will Inform the user that no matching row was found for the selected SIN
                        MessageBox.Show("No matching record found in the grid for the selected SIN.", "No Match Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            else
            {
                // And will Prompt the user to select a SIN before deletion
                MessageBox.Show("Please select a SIN number before deleting.", "No SIN Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DeleteStudentRecords()
        {
            // Will Check if comboBox5 has a selected SIN here
            if (comboBox5.SelectedItem != null)
            {
                string selectedSIN = comboBox5.SelectedItem.ToString();

                // And will Prompt the user to confirm deletion
                DialogResult result = MessageBox.Show($"Are you sure you want to delete records for SIN: {selectedSIN}?",
                                                      "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Will Find the rows in dataGridView1 with the matching SIN
                    List<DataGridViewRow> rowsToDelete = new List<DataGridViewRow>();
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.Cells[2].Value != null && row.Cells[2].Value.ToString() == selectedSIN)
                        {
                            rowsToDelete.Add(row);
                        }
                    }

                    if (rowsToDelete.Count > 0)
                    {
                        // And Remove the found rows from dataGridView1
                        foreach (DataGridViewRow rowToDelete in rowsToDelete)
                        {
                            dataGridView1.Rows.Remove(rowToDelete);
                        }

                        // Then will Remove the selected SIN from comboBox5
                        comboBox5.Items.Remove(selectedSIN);

                        // Then will clear the input fields
                        ClearAllFields();

                        MessageBox.Show("Records deleted successfully.", "Deletion Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        // WILL Inform the user that no matching rows were found for the selected SIN
                        MessageBox.Show("No matching records found in the grid for the selected SIN.", "No Match Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            else
            {
                // then will Prompt the user to select a SIN before deletion
                MessageBox.Show("Please select a SIN number before deleting.", "No SIN Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ClearAllFields()
        {
            // Will Clear input fields
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            textBox6.Text = "";

            // Will Clear combo boxes
            comboBox2.SelectedIndex = -1;
            comboBox1.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;
            comboBox4.SelectedIndex = -1;
            comboBox5.SelectedIndex = -1;

            // And will Clear combo box items
            comboBox4.Items.Clear();

            // will Clear comboBox4
            comboBox4.Items.Clear();
            comboBox4.Text = "";
        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Then will Get the selected SIN from the comboBox5
            string selectedSIN = comboBox5.SelectedItem?.ToString();


            // We will Find the corresponding row in the DataGridView
            DataGridViewRow selectedRow = null;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[2].Value?.ToString() == selectedSIN)
                {
                    selectedRow = row;
                    break;
                }
            }

            // And then Populate the form elements with data from the selected row
            if (selectedRow != null)
            {
                textBox1.Text = selectedRow.Cells[0].Value?.ToString();
                textBox4.Text = selectedRow.Cells[1].Value?.ToString();
                textBox3.Text = selectedRow.Cells[2].Value?.ToString();
                textBox2.Text = selectedRow.Cells[3].Value?.ToString();
                comboBox2.SelectedItem = selectedRow.Cells[4].Value?.ToString();
                comboBox1.SelectedItem = selectedRow.Cells[5].Value?.ToString();
                comboBox3.SelectedItem = selectedRow.Cells[6].Value?.ToString();
                string selectedProgramName = selectedRow.Cells[7].Value?.ToString();

                // Will Set the selected program in comboBox4
                comboBox4.SelectedItem = selectedRow.Cells[7].Value?.ToString();

                // will Clear input fields
                textBox5.Text = "";
                textBox6.Text = "";
                comboBox4.SelectedIndex = -1;

                // here will Populate additional fields and check if the selected program exists in comboBox4
                foreach (program1 program in comboBox4.Items)
                {
                    if (program.ProgramName == selectedProgramName)
                    {
                        comboBox4.SelectedItem = program;
                        break;
                    }
                }
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            // will Check if SIN is already in comboBox5
            string sinToUpdate = comboBox5.SelectedItem?.ToString();

            // If SIN is not in comboBox5, will prompt the user to enter it
            if (string.IsNullOrEmpty(sinToUpdate))
            {
                MessageBox.Show("Please select a SIN from comboBox5.", "No SIN Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Then Search for the student with the entered SIN in dataGridView1
            DataGridViewRow rowToUpdate = null;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[2].Value?.ToString() == sinToUpdate)
                {
                    rowToUpdate = row;
                    break;
                }
            }

            // If the student is found, Will update the row with the new information from the form
            if (rowToUpdate != null)
            {
                rowToUpdate.Cells[0].Value = textBox1.Text;
                rowToUpdate.Cells[1].Value = textBox4.Text;
                rowToUpdate.Cells[2].Value = textBox3.Text;
                rowToUpdate.Cells[3].Value = textBox2.Text;
                rowToUpdate.Cells[4].Value = comboBox2.SelectedItem?.ToString();
                rowToUpdate.Cells[5].Value = comboBox1.SelectedItem?.ToString();
                rowToUpdate.Cells[6].Value = comboBox3.SelectedItem?.ToString();
                rowToUpdate.Cells[7].Value = comboBox4.SelectedItem?.ToString();

                // will Update the selected SIN in comboBox5
                int indexToUpdate = comboBox5.FindStringExact(sinToUpdate);
                if (indexToUpdate != -1)
                {
                    comboBox5.Items[indexToUpdate] = textBox3.Text; 
                }
                MessageBox.Show("Student information updated successfully.", "Update Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Student with the entered SIN not found.", "Student Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void UpdateStudentInformation()
        {
            // will Check if SIN is already in comboBox5
            string sinToUpdate = comboBox5.SelectedItem?.ToString();

            // If SIN is not in comboBox5, then will prompt the user to enter it
            if (string.IsNullOrEmpty(sinToUpdate))
            {
                MessageBox.Show("Please select a SIN from comboBox5.", "No SIN Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // will Search for the student with the entered SIN in dataGridView1
            DataGridViewRow rowToUpdate = null;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[2].Value?.ToString() == sinToUpdate)
                {
                    rowToUpdate = row;
                    break;
                }
            }

            // If the student is found, then will update the row with the new information from the form
            if (rowToUpdate != null)
            {
                rowToUpdate.Cells[0].Value = textBox1.Text;
                rowToUpdate.Cells[1].Value = textBox4.Text;
                rowToUpdate.Cells[2].Value = textBox3.Text;
                rowToUpdate.Cells[3].Value = textBox2.Text;
                rowToUpdate.Cells[4].Value = comboBox2.SelectedItem?.ToString();
                rowToUpdate.Cells[5].Value = comboBox1.SelectedItem?.ToString();
                rowToUpdate.Cells[6].Value = comboBox3.SelectedItem?.ToString();
                rowToUpdate.Cells[7].Value = comboBox4.SelectedItem?.ToString();

                MessageBox.Show("Student information updated successfully.", "Update Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Student with the entered SIN not found.", "Student Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private string PromptForInput(string promptText, string caption)
            {
            Form prompt = new Form()
            {
                Width = 500,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterScreen
            };

            Label textLabel = new Label() { Left = 50, Top = 20, Text = promptText };
            TextBox textBox = new TextBox() { Left = 50, Top = 50, Width = 400 };
            Button confirmation = new Button() { Text = "OK", Left = 350, Width = 100, Top = 70, DialogResult = DialogResult.OK };

            confirmation.Click += (sender, e) => { prompt.Close(); };

            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(textLabel);

            return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : "";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //we will  Clear all students and program information
            comboBox4.Items.Clear();
            dataGridView1.Rows.Clear();

            // we will Reset input controls to their default state
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            textBox6.Text = "";
            comboBox4.Text = "";
            comboBox2.SelectedIndex = -1;
            comboBox1.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;
            comboBox4.SelectedIndex = -1;
            comboBox5.SelectedIndex = -1;

            // then will Clear the program and study period information
            textBox5.Text = "";
            textBox6.Text = "";
            LoadAdmissionTestScoreAndHighSchoolGradeRanges();
           
        }
        private void ClearAllData()
        {
            // will Clear all students and program information
            comboBox4.Items.Clear();
            dataGridView1.Rows.Clear();


            // here will Reset input controls to their default state
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            textBox6.Text = "";
            comboBox4.Text = "";
            comboBox2.SelectedIndex = -1;
            comboBox1.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;
            comboBox4.SelectedIndex = -1;
            comboBox5.SelectedIndex = -1;

            // here will Clear the program and study period information
            textBox5.Text = "";
            textBox6.Text = "";

            LoadAdmissionTestScoreAndHighSchoolGradeRanges();
        }


        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        private void button7_Click(object sender, EventArgs e)
        {
            // will Exit the application here 
            Application.Exit();
        }

        private void registerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // here will Call the AddStudent function
            AddStudent();
        }

        private void updateRecordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateStudentInformation();
        }

        private void deleteRecordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeleteStudentRecords();
        }

        private void deleteAllRecordsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearAllData();
        }

        private void loadToToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                // we will Create a list to store the records for serialization
                List<Student> records = new List<Student>();

                // Iterate through the DataGridView and populate the records list
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                 
                    Student record = new Student
                    {
                        FirstName = row.Cells[0].Value?.ToString(),
                        LastName = row.Cells[1].Value?.ToString(),
                        SIN = row.Cells[2].Value?.ToString(),
                        Email = row.Cells[3].Value?.ToString(),
                        HighSchoolGrade = row.Cells[4].Value?.ToString(),
                        AdmissionGrade = row.Cells[5].Value?.ToString(),
                        SelectedProgram = row.Cells[6].Value?.ToString(),
                        SelectedLocation = row.Cells[7].Value?.ToString()
                    };

                    records.Add(record);
                }

                StringBuilder jsonBuilder = new StringBuilder();
                jsonBuilder.AppendLine("[");
                foreach (var record in records)
                {
                    jsonBuilder.AppendLine($"  {{");
                    jsonBuilder.AppendLine($"    \"FirstName\": \"{record.FirstName}\",");
                    jsonBuilder.AppendLine($"    \"LastName\": \"{record.LastName}\",");
                    jsonBuilder.AppendLine($"    \"SIN\": \"{record.SIN}\",");
                    jsonBuilder.AppendLine($"    \"Email\": \"{record.Email}\",");
                    jsonBuilder.AppendLine($"    \"HighSchoolGrade\": \"{record.HighSchoolGrade}\",");
                    jsonBuilder.AppendLine($"    \"AdmissionGrade\": \"{record.AdmissionGrade}\",");
                    jsonBuilder.AppendLine($"    \"SelectedProgram\": \"{record.SelectedProgram}\",");
                    jsonBuilder.AppendLine($"    \"SelectedLocation\": \"{record.SelectedLocation}\"");
                    jsonBuilder.AppendLine($"  }}{(record != records.Last() ? "," : "")}");
                }
                jsonBuilder.AppendLine("]");

                // we will Specify the file path
                string filePath = @"C:\Users\masoo\source\repos\Assignment5.MasoomaH\student_records.json";

                File.WriteAllText(filePath, jsonBuilder.ToString());

                // will Clear the DataGridView
                dataGridView1.Rows.Clear();

                // then will Clear input controls
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                comboBox2.SelectedIndex = -1;
                comboBox1.SelectedIndex = -1;
                comboBox3.SelectedIndex = -1;
                comboBox4.SelectedIndex = -1;
                comboBox5.SelectedIndex = -1;

                comboBox4.Items.Clear();
                comboBox4.Text = "";

                // will Show a success message
                MessageBox.Show("Data successfully loaded to the server.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void readHelpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 Help = new Form2();
            Help.Show();
        }

        private void techincalSupportsToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Form3 TecgnicalSupport = new Form3();
            TecgnicalSupport.Show();
        }

        private void aboutDCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form4 About = new Form4();
            About.Show();
        }
    }
}
    
