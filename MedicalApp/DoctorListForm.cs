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
    public partial class DoctorListForm : Form
    {
        public DoctorListForm()
        {
            InitializeComponent();
            this.Load += DoctorListForm_Load;
        }

        private void DoctorListForm_Load(object sender, EventArgs e)
        {
            try
            {
                using (var conn = Db.GetConn())
                using (var cmd = Db.Cmd(conn, "SELECT DoctorID, FullName, Specialty, Availability FROM Doctors"))
                {
                    conn.Open();
                    using (var rdr = cmd.ExecuteReader())
                    {
                        var dt = new DataTable();
                        dt.Load(rdr);
                        dgvDoctors.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load doctors: " + ex.Message);
            }
        }

    }
    }
    

    

