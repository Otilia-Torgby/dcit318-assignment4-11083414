using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmacyApp
{
    public partial class Form1 : Form
    {
        // Connection string (make sure it matches your App.config)
        string connStr = ConfigurationManager.ConnectionStrings["PharmacyDB"].ConnectionString;

        // Controls
        TextBox txtName, txtCategory, txtPrice, txtQuantity, txtSearch;
        Button btnAdd, btnSearch, btnUpdate, btnRecordSale, btnViewAll;
        DataGridView dgvMedicines;

        public Form1()
        {
            // === Form Setup ===
            this.Text = "Pharmacy Management System";
            this.Width = 800;
            this.Height = 500;

            // === Input fields ===
            Label lblName = new Label { Text = "Name", Top = 20, Left = 20, Width = 80 };
            txtName = new TextBox { Top = 20, Left = 120, Width = 200 };

            Label lblCategory = new Label { Text = "Category", Top = 50, Left = 20, Width = 80 };
            txtCategory = new TextBox { Top = 50, Left = 120, Width = 200 };

            Label lblPrice = new Label { Text = "Price", Top = 80, Left = 20, Width = 80 };
            txtPrice = new TextBox { Top = 80, Left = 120, Width = 200 };

            Label lblQuantity = new Label { Text = "Quantity", Top = 110, Left = 20, Width = 80 };
            txtQuantity = new TextBox { Top = 110, Left = 120, Width = 200 };

            // === Buttons ===
            btnAdd = new Button { Text = "Add Medicine", Top = 150, Left = 20, Width = 120 };
            btnAdd.Click += btnAdd_Click;

            btnSearch = new Button { Text = "Search", Top = 150, Left = 150, Width = 80 };
            btnSearch.Click += btnSearch_Click;

            btnUpdate = new Button { Text = "Update Stock", Top = 150, Left = 240, Width = 120 };
            btnUpdate.Click += btnUpdate_Click;

            btnRecordSale = new Button { Text = "Record Sale", Top = 150, Left = 370, Width = 120 };
            btnRecordSale.Click += btnRecordSale_Click;

            btnViewAll = new Button { Text = "View All", Top = 150, Left = 500, Width = 100 };
            btnViewAll.Click += btnViewAll_Click;

            // === Search bar ===
            Label lblSearch = new Label { Text = "Search:", Top = 190, Left = 20, Width = 80 };
            txtSearch = new TextBox { Top = 190, Left = 120, Width = 200 };

            // === DataGridView ===
            dgvMedicines = new DataGridView
            {
                Top = 230,
                Left = 20,
                Width = 740,
                Height = 200,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true
            };

            // === Add controls to form ===
            this.Controls.Add(lblName);
            this.Controls.Add(txtName);
            this.Controls.Add(lblCategory);
            this.Controls.Add(txtCategory);
            this.Controls.Add(lblPrice);
            this.Controls.Add(txtPrice);
            this.Controls.Add(lblQuantity);
            this.Controls.Add(txtQuantity);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnSearch);
            this.Controls.Add(btnUpdate);
            this.Controls.Add(btnRecordSale);
            this.Controls.Add(btnViewAll);
            this.Controls.Add(lblSearch);
            this.Controls.Add(txtSearch);
            this.Controls.Add(dgvMedicines);
        }

        // === Button Handlers ===

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("AddMedicine", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Category", txtCategory.Text);
                cmd.Parameters.AddWithValue("@Price", decimal.Parse(txtPrice.Text));
                cmd.Parameters.AddWithValue("@Quantity", int.Parse(txtQuantity.Text));

                conn.Open();
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Medicine added!");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("SearchMedicine", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SearchTerm", txtSearch.Text);

                conn.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(rdr);
                dgvMedicines.DataSource = dt;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvMedicines.CurrentRow == null) return;

            int medId = Convert.ToInt32(dgvMedicines.CurrentRow.Cells["MedicineID"].Value);

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("UpdateStock", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MedicineID", medId);
                cmd.Parameters.AddWithValue("@Quantity", int.Parse(txtQuantity.Text));

                conn.Open();
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Stock updated!");
        }

        private void btnRecordSale_Click(object sender, EventArgs e)
        {
            if (dgvMedicines.CurrentRow == null) return;

            int medId = Convert.ToInt32(dgvMedicines.CurrentRow.Cells["MedicineID"].Value);

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("RecordSale", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MedicineID", medId);
                cmd.Parameters.AddWithValue("@QuantitySold", int.Parse(txtQuantity.Text));

                conn.Open();
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Sale recorded!");
        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("GetAllMedicines", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(rdr);
                dgvMedicines.DataSource = dt;
            }
        }
    }
}

