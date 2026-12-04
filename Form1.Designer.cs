namespace EventParticipantSystem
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlName = new System.Windows.Forms.Panel();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.pnlDept = new System.Windows.Forms.Panel();
            this.lblDept = new System.Windows.Forms.Label();
            this.txtDept = new System.Windows.Forms.TextBox();
            this.pnlEvent = new System.Windows.Forms.Panel();
            this.lblEvent = new System.Windows.Forms.Label();
            this.txtEvent = new System.Windows.Forms.TextBox();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.btnInsert = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            this.pnlListArea = new System.Windows.Forms.Panel();
            this.lblListTitle = new System.Windows.Forms.Label();
            this.IvEvent = new System.Windows.Forms.ListView();
            this.colName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colDept = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colEventName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.pnlName.SuspendLayout();
            this.pnlDept.SuspendLayout();
            this.pnlEvent.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.pnlListArea.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(24, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(652, 34);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "행사 참가자 관리";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlName
            // 
            this.pnlName.BackColor = System.Drawing.Color.White;
            this.pnlName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlName.Controls.Add(this.txtName);
            this.pnlName.Controls.Add(this.lblName);
            this.pnlName.Location = new System.Drawing.Point(24, 64);
            this.pnlName.Name = "pnlName";
            this.pnlName.Size = new System.Drawing.Size(316, 74);
            this.pnlName.TabIndex = 1;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("맑은 고딕", 9.5F);
            this.lblName.ForeColor = System.Drawing.Color.DimGray;
            this.lblName.Location = new System.Drawing.Point(14, 10);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(68, 17);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "참가자명";
            // 
            // txtName
            // 
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtName.Font = new System.Drawing.Font("맑은 고딕", 11F);
            this.txtName.Location = new System.Drawing.Point(16, 36);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(284, 24);
            this.txtName.TabIndex = 1;
            // 
            // pnlDept
            // 
            this.pnlDept.BackColor = System.Drawing.Color.White;
            this.pnlDept.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDept.Controls.Add(this.txtDept);
            this.pnlDept.Controls.Add(this.lblDept);
            this.pnlDept.Location = new System.Drawing.Point(360, 64);
            this.pnlDept.Name = "pnlDept";
            this.pnlDept.Size = new System.Drawing.Size(316, 74);
            this.pnlDept.TabIndex = 2;
            // 
            // lblDept
            // 
            this.lblDept.AutoSize = true;
            this.lblDept.Font = new System.Drawing.Font("맑은 고딕", 9.5F);
            this.lblDept.ForeColor = System.Drawing.Color.DimGray;
            this.lblDept.Location = new System.Drawing.Point(14, 10);
            this.lblDept.Name = "lblDept";
            this.lblDept.Size = new System.Drawing.Size(40, 17);
            this.lblDept.TabIndex = 0;
            this.lblDept.Text = "학과";
            // 
            // txtDept
            // 
            this.txtDept.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDept.Font = new System.Drawing.Font("맑은 고딕", 11F);
            this.txtDept.Location = new System.Drawing.Point(16, 36);
            this.txtDept.Name = "txtDept";
            this.txtDept.Size = new System.Drawing.Size(284, 24);
            this.txtDept.TabIndex = 1;
            // 
            // pnlEvent
            // 
            this.pnlEvent.BackColor = System.Drawing.Color.White;
            this.pnlEvent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEvent.Controls.Add(this.txtEvent);
            this.pnlEvent.Controls.Add(this.lblEvent);
            this.pnlEvent.Location = new System.Drawing.Point(24, 150);
            this.pnlEvent.Name = "pnlEvent";
            this.pnlEvent.Size = new System.Drawing.Size(316, 74);
            this.pnlEvent.TabIndex = 3;
            // 
            // lblEvent
            // 
            this.lblEvent.AutoSize = true;
            this.lblEvent.Font = new System.Drawing.Font("맑은 고딕", 9.5F);
            this.lblEvent.ForeColor = System.Drawing.Color.DimGray;
            this.lblEvent.Location = new System.Drawing.Point(14, 10);
            this.lblEvent.Name = "lblEvent";
            this.lblEvent.Size = new System.Drawing.Size(54, 17);
            this.lblEvent.TabIndex = 0;
            this.lblEvent.Text = "행사명";
            // 
            // txtEvent
            // 
            this.txtEvent.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEvent.Font = new System.Drawing.Font("맑은 고딕", 11F);
            this.txtEvent.Location = new System.Drawing.Point(16, 36);
            this.txtEvent.Name = "txtEvent";
            this.txtEvent.Size = new System.Drawing.Size(284, 24);
            this.txtEvent.TabIndex = 1;
            // 
            // pnlStatus
            // 
            this.pnlStatus.BackColor = System.Drawing.Color.White;
            this.pnlStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStatus.Controls.Add(this.cboStatus);
            this.pnlStatus.Controls.Add(this.lblStatus);
            this.pnlStatus.Location = new System.Drawing.Point(360, 150);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new System.Drawing.Size(316, 74);
            this.pnlStatus.TabIndex = 4;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("맑은 고딕", 9.5F);
            this.lblStatus.ForeColor = System.Drawing.Color.DimGray;
            this.lblStatus.Location = new System.Drawing.Point(14, 10);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(68, 17);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "참가 상태";
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboStatus.Font = new System.Drawing.Font("맑은 고딕", 10.5F);
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Items.AddRange(new object[] {
            "참가",
            "불참"});
            this.cboStatus.Location = new System.Drawing.Point(16, 35);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(284, 27);
            this.cboStatus.TabIndex = 1;
            // 
            // btnInsert
            // 
            this.btnInsert.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(242)))), ((int)(((byte)(226)))));
            this.btnInsert.FlatAppearance.BorderSize = 0;
            this.btnInsert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsert.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnInsert.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(120)))), ((int)(((byte)(64)))));
            this.btnInsert.Location = new System.Drawing.Point(180, 240);
            this.btnInsert.Name = "btnInsert";
            this.btnInsert.Size = new System.Drawing.Size(72, 38);
            this.btnInsert.TabIndex = 5;
            this.btnInsert.Text = "등록";
            this.btnInsert.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(242)))), ((int)(((byte)(226)))));
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(120)))), ((int)(((byte)(64)))));
            this.btnUpdate.Location = new System.Drawing.Point(260, 240);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(72, 38);
            this.btnUpdate.TabIndex = 6;
            this.btnUpdate.Text = "수정";
            this.btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(52)))), ((int)(((byte)(52)))));
            this.btnDelete.Location = new System.Drawing.Point(340, 240);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(72, 38);
            this.btnDelete.TabIndex = 7;
            this.btnDelete.Text = "삭제";
            this.btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnLoad
            // 
            this.btnLoad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.btnLoad.FlatAppearance.BorderSize = 0;
            this.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoad.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnLoad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnLoad.Location = new System.Drawing.Point(420, 240);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(96, 38);
            this.btnLoad.TabIndex = 8;
            this.btnLoad.Text = "전체조회";
            this.btnLoad.UseVisualStyleBackColor = false;
            // 
            // pnlListArea
            // 
            this.pnlListArea.BackColor = System.Drawing.Color.White;
            this.pnlListArea.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlListArea.Controls.Add(this.IvEvent);
            this.pnlListArea.Controls.Add(this.lblListTitle);
            this.pnlListArea.Location = new System.Drawing.Point(24, 294);
            this.pnlListArea.Name = "pnlListArea";
            this.pnlListArea.Size = new System.Drawing.Size(652, 236);
            this.pnlListArea.TabIndex = 9;
            // 
            // lblListTitle
            // 
            this.lblListTitle.AutoSize = true;
            this.lblListTitle.Font = new System.Drawing.Font("맑은 고딕", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblListTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblListTitle.Location = new System.Drawing.Point(16, 14);
            this.lblListTitle.Name = "lblListTitle";
            this.lblListTitle.Size = new System.Drawing.Size(156, 19);
            this.lblListTitle.TabIndex = 0;
            this.lblListTitle.Text = "참가자 목록 (ListView)";
            // 
            // IvEvent
            // 
            this.IvEvent.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.IvEvent.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colName,
            this.colDept,
            this.colEventName,
            this.colStatus});
            this.IvEvent.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.IvEvent.FullRowSelect = true;
            this.IvEvent.GridLines = true;
            this.IvEvent.Location = new System.Drawing.Point(16, 44);
            this.IvEvent.MultiSelect = false;
            this.IvEvent.Name = "IvEvent";
            this.IvEvent.Size = new System.Drawing.Size(618, 176);
            this.IvEvent.TabIndex = 1;
            this.IvEvent.UseCompatibleStateImageBehavior = false;
            this.IvEvent.View = System.Windows.Forms.View.Details;
            // 
            // colName
            // 
            this.colName.Text = "참가자";
            this.colName.Width = 145;
            // 
            // colDept
            // 
            this.colDept.Text = "학과";
            this.colDept.Width = 155;
            // 
            // colEventName
            // 
            this.colEventName.Text = "행사명";
            this.colEventName.Width = 190;
            // 
            // colStatus
            // 
            this.colStatus.Text = "상태";
            this.colStatus.Width = 120;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(700, 550);
            this.Controls.Add(this.pnlListArea);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnInsert);
            this.Controls.Add(this.pnlStatus);
            this.Controls.Add(this.pnlEvent);
            this.Controls.Add(this.pnlDept);
            this.Controls.Add(this.pnlName);
            this.Controls.Add(this.lblTitle);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "행사 참가자 관리";
            this.pnlName.ResumeLayout(false);
            this.pnlName.PerformLayout();
            this.pnlDept.ResumeLayout(false);
            this.pnlDept.PerformLayout();
            this.pnlEvent.ResumeLayout(false);
            this.pnlEvent.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.pnlListArea.ResumeLayout(false);
            this.pnlListArea.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlName;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Panel pnlDept;
        private System.Windows.Forms.Label lblDept;
        private System.Windows.Forms.TextBox txtDept;
        private System.Windows.Forms.Panel pnlEvent;
        private System.Windows.Forms.Label lblEvent;
        private System.Windows.Forms.TextBox txtEvent;
        private System.Windows.Forms.Panel pnlStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Panel pnlListArea;
        private System.Windows.Forms.Label lblListTitle;
        private System.Windows.Forms.ListView IvEvent;
        private System.Windows.Forms.ColumnHeader colName;
        private System.Windows.Forms.ColumnHeader colDept;
        private System.Windows.Forms.ColumnHeader colEventName;
        private System.Windows.Forms.ColumnHeader colStatus;
    }
}