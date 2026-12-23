namespace StudentImporterBonus
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnLoad = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblStudentsTitle = new System.Windows.Forms.Label();
            this.dgvStudents = new System.Windows.Forms.DataGridView();
            this.lblErrorsTitle = new System.Windows.Forms.Label();
            this.lstErrors = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            this.SuspendLayout();

            // btnLoad
            this.btnLoad.BackColor = System.Drawing.Color.FromArgb(13, 148, 136);
            this.btnLoad.FlatAppearance.BorderSize = 0;
            this.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoad.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnLoad.ForeColor = System.Drawing.Color.White;
            this.btnLoad.Location = new System.Drawing.Point(20, 18);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(140, 36);
            this.btnLoad.Text = "Faylı yüklə";
            this.btnLoad.UseVisualStyleBackColor = false;

            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblStatus.Location = new System.Drawing.Point(176, 27);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "Status: Hazır";

            // lblStudentsTitle
            this.lblStudentsTitle.AutoSize = true;
            this.lblStudentsTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblStudentsTitle.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblStudentsTitle.Location = new System.Drawing.Point(20, 68);
            this.lblStudentsTitle.Name = "lblStudentsTitle";
            this.lblStudentsTitle.Text = "Düzgün tələbələr";

            // dgvStudents
            this.dgvStudents.AllowUserToAddRows = false;
            this.dgvStudents.AllowUserToDeleteRows = false;
            this.dgvStudents.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvStudents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStudents.BackgroundColor = System.Drawing.Color.White;
            this.dgvStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudents.Location = new System.Drawing.Point(20, 92);
            this.dgvStudents.Name = "dgvStudents";
            this.dgvStudents.ReadOnly = true;
            this.dgvStudents.RowHeadersVisible = false;
            this.dgvStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudents.Size = new System.Drawing.Size(720, 210);

            // lblErrorsTitle
            this.lblErrorsTitle.AutoSize = true;
            this.lblErrorsTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblErrorsTitle.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.lblErrorsTitle.Location = new System.Drawing.Point(20, 314);
            this.lblErrorsTitle.Name = "lblErrorsTitle";
            this.lblErrorsTitle.Text = "Xətalı elementlər";

            // lstErrors
            this.lstErrors.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom
                | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lstErrors.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lstErrors.ForeColor = System.Drawing.Color.FromArgb(153, 27, 27);
            this.lstErrors.HorizontalScrollbar = true;
            this.lstErrors.ItemHeight = 17;
            this.lstErrors.Location = new System.Drawing.Point(20, 338);
            this.lstErrors.Name = "lstErrors";
            this.lstErrors.Size = new System.Drawing.Size(720, 122);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(760, 480);
            this.Controls.Add(this.lstErrors);
            this.Controls.Add(this.lblErrorsTitle);
            this.Controls.Add(this.dgvStudents);
            this.Controls.Add(this.lblStudentsTitle);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnLoad);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(776, 519);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tələbə Siyahısı İdxalçısı (JSON)";
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblStudentsTitle;
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.Label lblErrorsTitle;
        private System.Windows.Forms.ListBox lstErrors;
    }
}