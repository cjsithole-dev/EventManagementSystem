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
    public partial class CdlgAddEvent : Form
    {
        // ctor
        public CdlgAddEvent()
        {
            InitializeComponent();

            // start with inputs disabled until a type is selected
            txtEventName.Enabled = dtpEventDate.Enabled = txtOrganiserInstructor.Enabled = txtTopic.Enabled = nudWorkshopCapacity.Enabled = false;

            // ensure radio button changes update UI
            radSeminar.CheckedChanged += EventTypeCheckedChanged;
            radWorkshop.CheckedChanged += EventTypeCheckedChanged;
            btnAdd.Click += btnAdd_Click;
        }//ctor

        private void EventTypeCheckedChanged(object sender, EventArgs e)
        {
            txtEventName.Enabled = dtpEventDate.Enabled = txtOrganiserInstructor.Enabled = true;
            if (radSeminar.Checked)
            {
                txtTopic.Enabled = true;
                // when seminar selected, workshop capacity is not applicable
                nudWorkshopCapacity.Enabled = false;
                nudWorkshopCapacity.Value = 0;
            }
            else if (radWorkshop.Checked)
            {
                // when workshop selected, enable capacity and disable topic
                nudWorkshopCapacity.Enabled = true;
                txtTopic.Enabled = false;
                txtTopic.Text = string.Empty;
            }
            else
            {
                // no selection
                txtTopic.Enabled = nudWorkshopCapacity.Enabled = false;
            }
        }//EventTypeCheckedChanged

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (radSeminar.Checked)
                {
                    // validate seminar inputs
                    if (string.IsNullOrWhiteSpace(txtEventName.Text) ||
                        string.IsNullOrWhiteSpace(txtTopic.Text) ||
                        string.IsNullOrWhiteSpace(txtOrganiserInstructor.Text))
                    {
                        MessageBox.Show("Please complete all seminar fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        this.DialogResult = DialogResult.None;
                        return;
                    }

                    var sem = new CSeminar(
                        txtEventName.Text.Trim(),
                        dtpEventDate.Value,
                        txtTopic.Text.Trim(),
                        txtOrganiserInstructor.Text.Trim());

                    CEvent.AddEvent(sem);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else if (radWorkshop.Checked)
                {
                    // validate workshop inputs
                    if (string.IsNullOrWhiteSpace(txtEventName.Text) ||
                        string.IsNullOrWhiteSpace(txtOrganiserInstructor.Text) ||
                        nudWorkshopCapacity.Value <= 0)
                    {
                        MessageBox.Show("Please complete all workshop fields and specify a capacity greater than 0.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        this.DialogResult = DialogResult.None;
                        return;
                    }

                    var ws = new CWorkshop(
                        txtEventName.Text.Trim(),
                        dtpEventDate.Value,
                        txtOrganiserInstructor.Text.Trim(),
                        (int)nudWorkshopCapacity.Value);

                    CEvent.AddEvent(ws);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Please select an event type.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.DialogResult = DialogResult.None;
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.None;
            }
        }//btnAdd_Click
    }//class
}//namespace
