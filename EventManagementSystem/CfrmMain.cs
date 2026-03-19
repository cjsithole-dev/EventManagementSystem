using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EventManagementSystem
{
    public partial class CfrmMain : Form
    {
        public CfrmMain()
        {
            InitializeComponent();
            TestData();
            // bind listbox to static event store and show the Name property
            lstbxEvents.DataSource = CEvent.GetAllEvents();
            lstbxEvents.DisplayMember = "Name";
        }//ctor

        private void TestData()
        {
            // Sample seminars
            CEvent.AddEvent(new CSeminar("Tech Trends Seminar", new DateTime(2023, 10, 20), "Emerging Technologies", "Tech Solutions Inc."));
            CEvent.AddEvent(new CSeminar("Marketing Strategies Seminar", new DateTime(2023, 11, 8), "Digital Marketing", "Marketing Pro LLC"));
            CEvent.AddEvent(new CSeminar("Finance Workshop", new DateTime(2023, 10, 28), "Investment Planning", "Finance Experts Ltd."));

            // Sample workshops
            CEvent.AddEvent(new CWorkshop("Coding Workshop for Beginners", new DateTime(2023, 10, 15), "Alice Johnson", 25));
            CEvent.AddEvent(new CWorkshop("Photography Masterclass", new DateTime(2023, 11, 5), "Photography Pros", 30));
            CEvent.AddEvent(new CWorkshop("Cooking Class: Italian Cuisine", new DateTime(2023, 11, 12), "Chef Maria", 20));
        }

        private void lstbxEvents_DoubleClick(object sender, EventArgs e)
        {
            if (lstbxEvents.SelectedItem != null)
            {
                CEvent ev = (CEvent)lstbxEvents.SelectedItem;
                // show detailed information for selected event
                MessageBox.Show(ev.ToString(), "Event Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }//lstbxEvents_DoubleClick

        private void btnAddEvent_Click(object sender, EventArgs e)
        {
            using (var dlg = new CdlgAddEvent())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    // refresh binding
                    lstbxEvents.DataSource = null;
                    lstbxEvents.DataSource = CEvent.GetAllEvents();
                    lstbxEvents.DisplayMember = "Name";
                }
                else
                {
                    MessageBox.Show("Incomplete event details entered", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }//btnAddEvent_Click
    }//class
}//namespace
