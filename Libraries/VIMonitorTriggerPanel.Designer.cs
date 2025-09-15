namespace Aemulus.WSH5600.TestConditionValidator.OVT.CP
{
    partial class VIMonitorTriggerPanel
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VIMonitorTriggerPanel));
            this.dgvViMonitor = new System.Windows.Forms.DataGridView();
            this.TestType = new System.Windows.Forms.DataGridViewImageColumn();
            this.SubItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StartTriggering = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.StopTriggering = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblTestItemName = new System.Windows.Forms.Label();
            this.dataGridViewImageColumn1 = new System.Windows.Forms.DataGridViewImageColumn();
            this.lblTestItemNameIcon = new System.Windows.Forms.Label();
            this.gb_patterntriggersetup = new System.Windows.Forms.GroupBox();
            this.cbStopVectorInPattern = new System.Windows.Forms.CheckBox();
            this.cbStartVectorInPattern = new System.Windows.Forms.CheckBox();
            this.dgvpinmap = new System.Windows.Forms.DataGridView();
            this.PinMap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Resource = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Selection = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.lblStart = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.numUpDown_Start = new System.Windows.Forms.NumericUpDown();
            this.numUpDown_End = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.dgvViMonitor)).BeginInit();
            this.gb_patterntriggersetup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvpinmap)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUpDown_Start)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUpDown_End)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvViMonitor
            // 
            this.dgvViMonitor.AllowUserToAddRows = false;
            this.dgvViMonitor.AllowUserToDeleteRows = false;
            this.dgvViMonitor.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvViMonitor.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvViMonitor.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvViMonitor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvViMonitor.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.TestType,
            this.SubItem,
            this.StartTriggering,
            this.StopTriggering});
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvViMonitor.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgvViMonitor.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke;
            this.dgvViMonitor.Location = new System.Drawing.Point(12, 41);
            this.dgvViMonitor.Name = "dgvViMonitor";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvViMonitor.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvViMonitor.Size = new System.Drawing.Size(555, 321);
            this.dgvViMonitor.TabIndex = 0;
            this.dgvViMonitor.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvViMonitor_CellContentClick);
            this.dgvViMonitor.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvViMonitor_CellEditEnd);
            // 
            // TestType
            // 
            this.TestType.HeaderText = "";
            this.TestType.Image = global::Aemulus.WSH5600.TestConditionValidator.OVT.CP.Properties.Resources.TestItem;
            this.TestType.Name = "TestType";
            this.TestType.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.TestType.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.TestType.Width = 25;
            // 
            // SubItem
            // 
            this.SubItem.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.SubItem.DefaultCellStyle = dataGridViewCellStyle2;
            this.SubItem.HeaderText = "Sub Items";
            this.SubItem.Name = "SubItem";
            this.SubItem.ReadOnly = true;
            this.SubItem.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // StartTriggering
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.NullValue = false;
            this.StartTriggering.DefaultCellStyle = dataGridViewCellStyle3;
            this.StartTriggering.HeaderText = "Trigger START Measure";
            this.StartTriggering.Name = "StartTriggering";
            this.StartTriggering.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.StartTriggering.Width = 120;
            // 
            // StopTriggering
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.NullValue = false;
            this.StopTriggering.DefaultCellStyle = dataGridViewCellStyle4;
            this.StopTriggering.HeaderText = "Trigger STOP Measure";
            this.StopTriggering.Name = "StopTriggering";
            this.StopTriggering.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.StopTriggering.Width = 120;
            // 
            // btnOK
            // 
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOK.Location = new System.Drawing.Point(411, 743);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 1;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.Location = new System.Drawing.Point(492, 743);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lblTestItemName
            // 
            this.lblTestItemName.AutoSize = true;
            this.lblTestItemName.Location = new System.Drawing.Point(35, 12);
            this.lblTestItemName.Name = "lblTestItemName";
            this.lblTestItemName.Size = new System.Drawing.Size(82, 13);
            this.lblTestItemName.TabIndex = 4;
            this.lblTestItemName.Text = "Test Item Name";
            // 
            // dataGridViewImageColumn1
            // 
            this.dataGridViewImageColumn1.HeaderText = "";
            this.dataGridViewImageColumn1.Image = global::Aemulus.WSH5600.TestConditionValidator.OVT.CP.Properties.Resources.TestItem;
            this.dataGridViewImageColumn1.Name = "dataGridViewImageColumn1";
            this.dataGridViewImageColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewImageColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // lblTestItemNameIcon
            // 
            this.lblTestItemNameIcon.AutoSize = true;
            this.lblTestItemNameIcon.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lblTestItemNameIcon.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTestItemNameIcon.Image = global::Aemulus.WSH5600.TestConditionValidator.OVT.CP.Properties.Resources.TestItem;
            this.lblTestItemNameIcon.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTestItemNameIcon.Location = new System.Drawing.Point(12, 9);
            this.lblTestItemNameIcon.Name = "lblTestItemNameIcon";
            this.lblTestItemNameIcon.Size = new System.Drawing.Size(44, 18);
            this.lblTestItemNameIcon.TabIndex = 3;
            this.lblTestItemNameIcon.Text = "         ";
            this.lblTestItemNameIcon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gb_patterntriggersetup
            // 
            this.gb_patterntriggersetup.Controls.Add(this.label1);
            this.gb_patterntriggersetup.Controls.Add(this.cbStopVectorInPattern);
            this.gb_patterntriggersetup.Controls.Add(this.lblStart);
            this.gb_patterntriggersetup.Controls.Add(this.numUpDown_End);
            this.gb_patterntriggersetup.Controls.Add(this.cbStartVectorInPattern);
            this.gb_patterntriggersetup.Controls.Add(this.dgvpinmap);
            this.gb_patterntriggersetup.Controls.Add(this.numUpDown_Start);
            this.gb_patterntriggersetup.Location = new System.Drawing.Point(12, 370);
            this.gb_patterntriggersetup.Name = "gb_patterntriggersetup";
            this.gb_patterntriggersetup.Size = new System.Drawing.Size(555, 367);
            this.gb_patterntriggersetup.TabIndex = 5;
            this.gb_patterntriggersetup.TabStop = false;
            this.gb_patterntriggersetup.Text = "Pattern Scope Trigger Setup";
            // 
            // cbStopVectorInPattern
            // 
            this.cbStopVectorInPattern.AutoSize = true;
            this.cbStopVectorInPattern.Location = new System.Drawing.Point(342, 320);
            this.cbStopVectorInPattern.Name = "cbStopVectorInPattern";
            this.cbStopVectorInPattern.Size = new System.Drawing.Size(146, 17);
            this.cbStopVectorInPattern.TabIndex = 8;
            this.cbStopVectorInPattern.Text = "Stop Triggering in Pattern";
            this.cbStopVectorInPattern.UseVisualStyleBackColor = true;
            this.cbStopVectorInPattern.CheckedChanged += new System.EventHandler(this.cbStopVectorInPattern_CheckedChanged);
            // 
            // cbStartVectorInPattern
            // 
            this.cbStartVectorInPattern.AutoSize = true;
            this.cbStartVectorInPattern.Location = new System.Drawing.Point(7, 320);
            this.cbStartVectorInPattern.Name = "cbStartVectorInPattern";
            this.cbStartVectorInPattern.Size = new System.Drawing.Size(146, 17);
            this.cbStartVectorInPattern.TabIndex = 7;
            this.cbStartVectorInPattern.Text = "Start Triggering in Pattern";
            this.cbStartVectorInPattern.UseVisualStyleBackColor = true;
            this.cbStartVectorInPattern.CheckedChanged += new System.EventHandler(this.cbStartVectorInPattern_CheckedChanged);
            // 
            // dgvpinmap
            // 
            this.dgvpinmap.AllowUserToAddRows = false;
            this.dgvpinmap.AllowUserToDeleteRows = false;
            this.dgvpinmap.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvpinmap.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvpinmap.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.PinMap,
            this.Resource,
            this.Selection});
            this.dgvpinmap.Location = new System.Drawing.Point(6, 21);
            this.dgvpinmap.Name = "dgvpinmap";
            this.dgvpinmap.Size = new System.Drawing.Size(543, 293);
            this.dgvpinmap.TabIndex = 0;
            this.dgvpinmap.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvpinmap_CellEditEnd);
            // 
            // PinMap
            // 
            this.PinMap.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.PinMap.DefaultCellStyle = dataGridViewCellStyle7;
            this.PinMap.HeaderText = "Pin Maps";
            this.PinMap.Name = "PinMap";
            this.PinMap.ReadOnly = true;
            // 
            // Resource
            // 
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.Resource.DefaultCellStyle = dataGridViewCellStyle8;
            this.Resource.HeaderText = "Resource";
            this.Resource.Name = "Resource";
            this.Resource.ReadOnly = true;
            // 
            // Selection
            // 
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle9.NullValue = false;
            this.Selection.DefaultCellStyle = dataGridViewCellStyle9;
            this.Selection.HeaderText = "";
            this.Selection.Name = "Selection";
            // 
            // lblStart
            // 
            this.lblStart.AutoSize = true;
            this.lblStart.Location = new System.Drawing.Point(154, 345);
            this.lblStart.Name = "lblStart";
            this.lblStart.Size = new System.Drawing.Size(61, 13);
            this.lblStart.TabIndex = 1;
            this.lblStart.Text = "Vector Line";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(489, 346);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Vector Line";
            // 
            // numUpDown_Start
            // 
            this.numUpDown_Start.Location = new System.Drawing.Point(5, 341);
            this.numUpDown_Start.Maximum = new decimal(new int[] {
            -2147483648,
            0,
            0,
            0});
            this.numUpDown_Start.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            -2147483648});
            this.numUpDown_Start.Name = "numUpDown_Start";
            this.numUpDown_Start.Size = new System.Drawing.Size(147, 20);
            this.numUpDown_Start.TabIndex = 2;
            // 
            // numUpDown_End
            // 
            this.numUpDown_End.Location = new System.Drawing.Point(342, 343);
            this.numUpDown_End.Maximum = new decimal(new int[] {
            -2147483648,
            0,
            0,
            0});
            this.numUpDown_End.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            -2147483648});
            this.numUpDown_End.Name = "numUpDown_End";
            this.numUpDown_End.Size = new System.Drawing.Size(146, 20);
            this.numUpDown_End.TabIndex = 4;
            this.numUpDown_End.Value = new decimal(new int[] {
            1,
            0,
            0,
            -2147483648});
            // 
            // VIMonitorTriggerPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(579, 774);
            this.Controls.Add(this.gb_patterntriggersetup);
            this.Controls.Add(this.lblTestItemName);
            this.Controls.Add(this.lblTestItemNameIcon);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.dgvViMonitor);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "VIMonitorTriggerPanel";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "VI Monitor Trigger Setup";
            ((System.ComponentModel.ISupportInitialize)(this.dgvViMonitor)).EndInit();
            this.gb_patterntriggersetup.ResumeLayout(false);
            this.gb_patterntriggersetup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvpinmap)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUpDown_Start)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUpDown_End)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvViMonitor;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblTestItemNameIcon;
        private System.Windows.Forms.Label lblTestItemName;
        private System.Windows.Forms.DataGridViewImageColumn dataGridViewImageColumn1;
        private System.Windows.Forms.DataGridViewImageColumn TestType;
        private System.Windows.Forms.DataGridViewTextBoxColumn SubItem;
        private System.Windows.Forms.DataGridViewCheckBoxColumn StartTriggering;
        private System.Windows.Forms.DataGridViewCheckBoxColumn StopTriggering;
        private System.Windows.Forms.GroupBox gb_patterntriggersetup;
        private System.Windows.Forms.DataGridView dgvpinmap;
        private System.Windows.Forms.NumericUpDown numUpDown_End;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numUpDown_Start;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.DataGridViewTextBoxColumn PinMap;
        private System.Windows.Forms.DataGridViewTextBoxColumn Resource;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Selection;
        private System.Windows.Forms.CheckBox cbStopVectorInPattern;
        private System.Windows.Forms.CheckBox cbStartVectorInPattern;
    }
}