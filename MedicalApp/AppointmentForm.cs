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
    public partial class AppointmentForm : Form
    {
        public AppointmentForm()
        {
            InitializeComponent();
            this.Load += AppointmentForm_Load;
        }

        private void AppointmentForm_Load(object sender, EventArgs e)
        {
            // Load doctors into combo box
            try
            {
                using (var conn = Db.GetConn())
                using (var cmd = Db.Cmd(conn, "SELECT DoctorID, FullName FROM Doctors"))
                {
                    conn.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(rdr);
                        cboDoctor.DisplayMember = "FullName";
                        cboDoctor.ValueMember = "DoctorID";
                        cboDoctor.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load doctors: " + ex.Message);
            }
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = Db.GetConn())
                using (var cmd = Db.Cmd(conn, "INSERT INTO Appointments (DoctorID, PatientID, AppointmentDate, Notes) VALUES (@DoctorID, @PatientID, @AppointmentDate, @Notes)"))
                {
                    cmd.Parameters.AddWithValue("@DoctorID", cboDoctor.SelectedValue);
                    cmd.Parameters.AddWithValue("@PatientID", txtPatientID.Text);
                    cmd.Parameters.AddWithValue("@AppointmentDate", dtpDate.Value);
                    cmd.Parameters.AddWithValue("@Notes", txtNotes.Text);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                        MessageBox.Show("Appointment booked successfully!");
                    else
                        MessageBox.Show("Booking failed.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error booking appointment: " + ex.Message);
            }
        }
    }
}
