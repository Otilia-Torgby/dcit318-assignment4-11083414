using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MedicalApp
{
    public partial class ManageAppointmentsForm : Form
    {
        private DataGridView dgvAppointments;
        private Button btnUpdate;
        private Button btnDelete;

        public ManageAppointmentsForm()
        {
            // === Form settings ===
            this.Text = "Manage Appointments";
            this.Width = 700;
            this.Height = 400;

            // === DataGridView ===
            dgvAppointments = new DataGridView
            {
                Dock = DockStyle.Top,
                Height = 250,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            // === Buttons ===
            btnUpdate = new Button
            {
                Text = "Update Date",
                Dock = DockStyle.Left,
                Width = 120
            };
            btnUpdate.Click += btnUpdate_Click;

            btnDelete = new Button
            {
                Text = "Delete Appointment",
                Dock = DockStyle.Right,
                Width = 150
            };
            btnDelete.Click += btnDelete_Click;

            // === Bottom Panel ===
            Panel panel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 50
            };
            panel.Controls.Add(btnUpdate);
            panel.Controls.Add(btnDelete);

            // Add controls to form
            this.Controls.Add(dgvAppointments);
            this.Controls.Add(panel);

            // Load appointments when form opens
            this.Load += ManageAppointmentsForm_Load;
        }

        private void ManageAppointmentsForm_Load(object sender, EventArgs e)
        {
            LoadAppointments();
        }

        private void LoadAppointments()
        {
            try
            {
                using (var conn = Db.GetConn())
                using (var cmd = Db.Cmd(conn, "SELECT AppointmentID, DoctorID, PatientID, AppointmentDate, Notes FROM Appointments"))
                {
                    conn.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(rdr);
                        dgvAppointments.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading appointments: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvAppointments.CurrentRow.Cells["AppointmentID"].Value);

            try
            {
                using (var conn = Db.GetConn())
                using (var cmd = Db.Cmd(conn, "DELETE FROM Appointments WHERE AppointmentID=@id"))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Appointment deleted!");
                LoadAppointments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete failed: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvAppointments.CurrentRow.Cells["AppointmentID"].Value);

            // Date picker popup
            DateTimePicker picker = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Now
            };

            Form dateForm = new Form
            {
                Text = "Select New Date",
                Width = 250,
                Height = 120
            };
            Button okBtn = new Button { Text = "OK", Dock = DockStyle.Bottom };
            okBtn.Click += (s, ev) => dateForm.DialogResult = DialogResult.OK;

            dateForm.Controls.Add(picker);
            dateForm.Controls.Add(okBtn);

            if (dateForm.ShowDialog() == DialogResult.OK)
            {
                DateTime newDate = picker.Value;

                try
                {
                    using (var conn = Db.GetConn())
                    using (var cmd = Db.Cmd(conn, "UPDATE Appointments SET AppointmentDate=@date WHERE AppointmentID=@id"))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@date", newDate);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Appointment updated!");
                    LoadAppointments();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Update failed: " + ex.Message);
                }
            }
        }
    }
}