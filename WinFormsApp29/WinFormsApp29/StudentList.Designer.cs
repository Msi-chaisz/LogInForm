namespace WinFormsApp29
{
    partial class StudentList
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
            label1 = new Label();
            btnRefresh = new Button();
            txtSearchName = new TextBox();
            btnSearch = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            label2 = new Label();
            txtID = new TextBox();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            cmbCourse = new ComboBox();
            cmbSection = new ComboBox();
            txtAge = new TextBox();
            btnSave = new Button();
            btnDelete = new Button();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            button2 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(58, 53);
            label1.Name = "label1";
            label1.Size = new Size(185, 21);
            label1.TabIndex = 0;
            label1.Text = "STUDENT MASTER LIST";
            label1.Click += label1_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.Location = new Point(418, 49);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(91, 30);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "REFRESH";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // txtSearchName
            // 
            txtSearchName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearchName.Location = new Point(58, 90);
            txtSearchName.Name = "txtSearchName";
            txtSearchName.Size = new Size(229, 29);
            txtSearchName.TabIndex = 2;
            // 
            // btnSearch
            // 
            btnSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(293, 90);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(84, 29);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "SEARCH";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = SystemColors.ControlDarkDark;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Location = new Point(58, 130);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(451, 271);
            tableLayoutPanel1.TabIndex = 4;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(572, 58);
            label2.Name = "label2";
            label2.Size = new Size(265, 21);
            label2.TabIndex = 5;
            label2.Text = "UPDATE STUDENT INFORMATION";
            // 
            // txtID
            // 
            txtID.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtID.Location = new Point(655, 100);
            txtID.Name = "txtID";
            txtID.Size = new Size(206, 29);
            txtID.TabIndex = 6;
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFirstName.Location = new Point(655, 141);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(206, 29);
            txtFirstName.TabIndex = 7;
            txtFirstName.TextChanged += textBox3_TextChanged;
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLastName.Location = new Point(655, 180);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(206, 29);
            txtLastName.TabIndex = 8;
            txtLastName.TextChanged += textBox4_TextChanged;
            // 
            // cmbCourse
            // 
            cmbCourse.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Location = new Point(655, 225);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(206, 29);
            cmbCourse.TabIndex = 9;
            // 
            // cmbSection
            // 
            cmbSection.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbSection.FormattingEnabled = true;
            cmbSection.Location = new Point(655, 267);
            cmbSection.Name = "cmbSection";
            cmbSection.Size = new Size(206, 29);
            cmbSection.TabIndex = 10;
            // 
            // txtAge
            // 
            txtAge.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAge.Location = new Point(655, 308);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(206, 29);
            txtAge.TabIndex = 11;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(655, 346);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(206, 33);
            btnSave.TabIndex = 12;
            btnSave.Text = "SAVE RECORD";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(655, 385);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(206, 33);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "DELETE RECORD";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(607, 109);
            label3.Name = "label3";
            label3.Size = new Size(29, 20);
            label3.TabIndex = 14;
            label3.Text = "ID:";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(548, 149);
            label4.Name = "label4";
            label4.Size = new Size(90, 20);
            label4.TabIndex = 15;
            label4.Text = "First Name:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(548, 188);
            label5.Name = "label5";
            label5.Size = new Size(88, 20);
            label5.TabIndex = 16;
            label5.Text = "Last Name:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(575, 234);
            label6.Name = "label6";
            label6.Size = new Size(61, 20);
            label6.TabIndex = 17;
            label6.Text = "Course:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(572, 276);
            label7.Name = "label7";
            label7.Size = new Size(64, 20);
            label7.TabIndex = 18;
            label7.Text = "Section:";
            label7.Click += label7_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(595, 317);
            label8.Name = "label8";
            label8.Size = new Size(41, 20);
            label8.TabIndex = 19;
            label8.Text = "Age:";
            // 
            // button2
            // 
            button2.BackColor = Color.Transparent;
            button2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(12, 12);
            button2.Name = "button2";
            button2.Size = new Size(28, 25);
            button2.TabIndex = 20;
            button2.Text = "◀";
            button2.TextAlign = ContentAlignment.MiddleRight;
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // StudentList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(905, 450);
            Controls.Add(button2);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(btnDelete);
            Controls.Add(btnSave);
            Controls.Add(txtAge);
            Controls.Add(cmbSection);
            Controls.Add(cmbCourse);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(txtID);
            Controls.Add(label2);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(btnSearch);
            Controls.Add(txtSearchName);
            Controls.Add(btnRefresh);
            Controls.Add(label1);
            Name = "StudentList";
            Text = "StudentList";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnRefresh;
        private TextBox txtSearchName;
        private Button btnSearch;
        private TableLayoutPanel tableLayoutPanel1;
        private Label label2;
        private TextBox txtID;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private ComboBox cmbCourse;
        private ComboBox cmbSection;
        private TextBox txtAge;
        private Button btnSave;
        private Button btnDelete;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Button button2;
    }
}