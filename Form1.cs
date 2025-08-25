using Microsoft.Data.SqlClient;
using System;
using System.Data;


namespace DataBaseAPP
{
    public partial class Form1 : Form
    {
        public string connection = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BookStore;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";
        public Form1()
        {
            InitializeComponent();
            try
            {
                using (SqlConnection connect = new SqlConnection(connection))
                {
                    string query = "Select * from LIVRE;";
                    using (SqlCommand command = new SqlCommand(query, connect))
                    {
                        connect.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            DataTable datatable = new DataTable();
                            datatable.Load(reader);
                            dataview.DataSource = datatable;
                            dataGridView1.DataSource = datatable;
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            
            if (manageCB.Text.Equals("Add Birds"))
            {
                MANAGEPAN.Controls.Clear();
                AddBirdsControl abc = new AddBirdsControl();
                MANAGEPAN.Controls.Add(abc);
            }
            else if (manageCB.Text.Equals("Add Books"))
            {
                MANAGEPAN.Controls.Clear();
                AddBookControl abc = new AddBookControl();
                MANAGEPAN.Controls.Add(abc);
            }
            else if (manageCB.Text.Equals("Manage Data"))
            {
                MANAGEPAN.Controls.Clear();
                DataManagement mdc = new DataManagement();
                MANAGEPAN.Controls.Add(mdc);
            }
            else
            {
                MANAGEPAN.Controls.Clear();
                MessageBox.Show("Please select a valid option from the dropdown menu.", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
