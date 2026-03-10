namespace WinFormsApp29
{
    partial class DashBoard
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
            btnRegStud = new Button();
            btnList = new Button();
            btnOut = new Button();
            SuspendLayout();
            // 
            // btnRegStud
            // 
            btnRegStud.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegStud.Location = new Point(98, 181);
            btnRegStud.Name = "btnRegStud";
            btnRegStud.Size = new Size(250, 60);
            btnRegStud.TabIndex = 0;
            btnRegStud.Text = "REGISTER STUDENT";
            btnRegStud.UseVisualStyleBackColor = true;
            btnRegStud.Click += btnRegStud_Click;
            // 
            // btnList
            // 
            btnList.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnList.Location = new Point(418, 181);
            btnList.Name = "btnList";
            btnList.Size = new Size(250, 60);
            btnList.TabIndex = 1;
            btnList.Text = "STUDENT LIST";
            btnList.UseVisualStyleBackColor = true;
            btnList.Click += btnList_Click;
            // 
            // btnOut
            // 
            btnOut.Location = new Point(12, 12);
            btnOut.Name = "btnOut";
            btnOut.Size = new Size(39, 23);
            btnOut.TabIndex = 2;
            btnOut.Text = "\u23fb";
            btnOut.UseVisualStyleBackColor = true;
            btnOut.Click += btnOut_Click;
            // 
            // DashBoard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(741, 446);
            Controls.Add(btnOut);
            Controls.Add(btnList);
            Controls.Add(btnRegStud);
            Name = "DashBoard";
            Text = "DashBoard";
            ResumeLayout(false);
        }

        #endregion

        private Button btnRegStud;
        private Button btnList;
        private Button btnOut;
    }
}