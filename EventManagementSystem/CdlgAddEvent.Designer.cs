namespace EventManagementSystem
{
    partial class CdlgAddEvent
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtEventName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblOrganiserInstructor = new System.Windows.Forms.Label();
            this.txtOrganiserInstructor = new System.Windows.Forms.TextBox();
            this.nudWorkshopCapacity = new System.Windows.Forms.NumericUpDown();
            this.lblTopic = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.dtpEventDate = new System.Windows.Forms.DateTimePicker();
            this.btnAdd = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radSeminar = new System.Windows.Forms.RadioButton();
            this.radWorkshop = new System.Windows.Forms.RadioButton();
            this.txtTopic = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.nudWorkshopCapacity)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtEventName
            // 
            this.txtEventName.Location = new System.Drawing.Point(9, 108);
            this.txtEventName.Name = "txtEventName";
            this.txtEventName.Size = new System.Drawing.Size(232, 22);
            this.txtEventName.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 88);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "Event Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 145);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 17);
            this.label2.TabIndex = 3;
            this.label2.Text = "Date";
            // 
            // lblOrganiserInstructor
            // 
            this.lblOrganiserInstructor.AutoSize = true;
            this.lblOrganiserInstructor.Location = new System.Drawing.Point(9, 209);
            this.lblOrganiserInstructor.Name = "lblOrganiserInstructor";
            this.lblOrganiserInstructor.Size = new System.Drawing.Size(130, 17);
            this.lblOrganiserInstructor.TabIndex = 7;
            this.lblOrganiserInstructor.Text = "OrganiserInstructor";
            // 
            // txtOrganiserInstructor
            // 
            this.txtOrganiserInstructor.Location = new System.Drawing.Point(9, 229);
            this.txtOrganiserInstructor.Name = "txtOrganiserInstructor";
            this.txtOrganiserInstructor.Size = new System.Drawing.Size(232, 22);
            this.txtOrganiserInstructor.TabIndex = 6;
            // 
            // nudWorkshopCapacity
            // 
            this.nudWorkshopCapacity.Location = new System.Drawing.Point(9, 344);
            this.nudWorkshopCapacity.Name = "nudWorkshopCapacity";
            this.nudWorkshopCapacity.Size = new System.Drawing.Size(66, 22);
            this.nudWorkshopCapacity.TabIndex = 8;
            // 
            // lblTopic
            // 
            this.lblTopic.AutoSize = true;
            this.lblTopic.Location = new System.Drawing.Point(9, 269);
            this.lblTopic.Name = "lblTopic";
            this.lblTopic.Size = new System.Drawing.Size(43, 17);
            this.lblTopic.TabIndex = 10;
            this.lblTopic.Text = "Topic";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(9, 324);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(130, 17);
            this.label6.TabIndex = 11;
            this.label6.Text = "Workshop Capacity";
            // 
            // dtpEventDate
            // 
            this.dtpEventDate.Location = new System.Drawing.Point(9, 165);
            this.dtpEventDate.Name = "dtpEventDate";
            this.dtpEventDate.Size = new System.Drawing.Size(235, 22);
            this.dtpEventDate.TabIndex = 12;
            // 
            // btnAdd
            // 
            this.btnAdd.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnAdd.Location = new System.Drawing.Point(86, 390);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(89, 34);
            this.btnAdd.TabIndex = 13;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radWorkshop);
            this.groupBox1.Controls.Add(this.radSeminar);
            this.groupBox1.Location = new System.Drawing.Point(11, 16);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(236, 69);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "EventType";
            // 
            // radSeminar
            // 
            this.radSeminar.AutoSize = true;
            this.radSeminar.Location = new System.Drawing.Point(12, 30);
            this.radSeminar.Name = "radSeminar";
            this.radSeminar.Size = new System.Drawing.Size(81, 21);
            this.radSeminar.TabIndex = 15;
            this.radSeminar.TabStop = true;
            this.radSeminar.Text = "Seminar";
            this.radSeminar.UseVisualStyleBackColor = true;
            this.radSeminar.CheckedChanged += new System.EventHandler(this.EventTypeCheckedChanged);
            // 
            // radWorkshop
            // 
            this.radWorkshop.AutoSize = true;
            this.radWorkshop.Location = new System.Drawing.Point(120, 30);
            this.radWorkshop.Name = "radWorkshop";
            this.radWorkshop.Size = new System.Drawing.Size(93, 21);
            this.radWorkshop.TabIndex = 17;
            this.radWorkshop.TabStop = true;
            this.radWorkshop.Text = "Workshop";
            this.radWorkshop.UseVisualStyleBackColor = true;
            this.radWorkshop.CheckedChanged += new System.EventHandler(this.EventTypeCheckedChanged);
            // 
            // txtTopic
            // 
            this.txtTopic.Location = new System.Drawing.Point(9, 289);
            this.txtTopic.Name = "txtTopic";
            this.txtTopic.Size = new System.Drawing.Size(232, 22);
            this.txtTopic.TabIndex = 15;
            // 
            // CdlgAddEvent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(267, 440);
            this.Controls.Add(this.txtTopic);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dtpEventDate);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lblTopic);
            this.Controls.Add(this.nudWorkshopCapacity);
            this.Controls.Add(this.lblOrganiserInstructor);
            this.Controls.Add(this.txtOrganiserInstructor);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtEventName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "CdlgAddEvent";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add Event";
            ((System.ComponentModel.ISupportInitialize)(this.nudWorkshopCapacity)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtEventName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblOrganiserInstructor;
        private System.Windows.Forms.TextBox txtOrganiserInstructor;
        private System.Windows.Forms.NumericUpDown nudWorkshopCapacity;
        private System.Windows.Forms.Label lblTopic;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DateTimePicker dtpEventDate;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radWorkshop;
        private System.Windows.Forms.RadioButton radSeminar;
        private System.Windows.Forms.TextBox txtTopic;
    }
}