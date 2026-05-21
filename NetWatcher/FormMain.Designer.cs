namespace NetWatcher
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            dgvTabela = new DataGridView();
            Hostname = new DataGridViewTextBoxColumn();
            IP = new DataGridViewTextBoxColumn();
            MAC = new DataGridViewTextBoxColumn();
            Interface = new DataGridViewTextBoxColumn();
            Sinal = new DataGridViewTextBoxColumn();
            Distância = new DataGridViewTextBoxColumn();
            stsLog = new StatusStrip();
            stsStatus = new ToolStripStatusLabel();
            tmrAuto = new System.Windows.Forms.Timer(components);
            btnToggle = new Button();
            pnlTabela = new Panel();
            btnConfigs = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)dgvTabela).BeginInit();
            stsLog.SuspendLayout();
            pnlTabela.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvTabela
            // 
            dgvTabela.AllowUserToAddRows = false;
            dgvTabela.AllowUserToDeleteRows = false;
            dgvTabela.AllowUserToOrderColumns = true;
            dgvTabela.AllowUserToResizeRows = false;
            dgvTabela.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTabela.BackgroundColor = Color.FromArgb(50, 50, 50);
            dgvTabela.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(70, 70, 70);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvTabela.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvTabela.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTabela.Columns.AddRange(new DataGridViewColumn[] { Hostname, IP, MAC, Interface, Sinal, Distância });
            dgvTabela.Dock = DockStyle.Fill;
            dgvTabela.EnableHeadersVisualStyles = false;
            dgvTabela.Location = new Point(0, 0);
            dgvTabela.Margin = new Padding(0);
            dgvTabela.MultiSelect = false;
            dgvTabela.Name = "dgvTabela";
            dgvTabela.ReadOnly = true;
            dgvTabela.RowHeadersVisible = false;
            dgvTabela.RowHeadersWidth = 51;
            dgvTabela.Size = new Size(542, 273);
            dgvTabela.TabIndex = 0;
            // 
            // Hostname
            // 
            Hostname.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(60, 60, 60);
            Hostname.DefaultCellStyle = dataGridViewCellStyle2;
            Hostname.FillWeight = 120F;
            Hostname.HeaderText = "Hostname";
            Hostname.MinimumWidth = 6;
            Hostname.Name = "Hostname";
            Hostname.ReadOnly = true;
            Hostname.SortMode = DataGridViewColumnSortMode.Programmatic;
            Hostname.Width = 105;
            // 
            // IP
            // 
            IP.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(60, 60, 60);
            IP.DefaultCellStyle = dataGridViewCellStyle3;
            IP.HeaderText = "IP";
            IP.MinimumWidth = 6;
            IP.Name = "IP";
            IP.ReadOnly = true;
            IP.SortMode = DataGridViewColumnSortMode.Programmatic;
            IP.Width = 49;
            // 
            // MAC
            // 
            MAC.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle4.ForeColor = Color.White;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(60, 60, 60);
            MAC.DefaultCellStyle = dataGridViewCellStyle4;
            MAC.FillWeight = 130F;
            MAC.HeaderText = "MAC";
            MAC.MinimumWidth = 6;
            MAC.Name = "MAC";
            MAC.ReadOnly = true;
            MAC.SortMode = DataGridViewColumnSortMode.Programmatic;
            // 
            // Interface
            // 
            Interface.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(60, 60, 60);
            Interface.DefaultCellStyle = dataGridViewCellStyle5;
            Interface.HeaderText = "Interface";
            Interface.MinimumWidth = 6;
            Interface.Name = "Interface";
            Interface.ReadOnly = true;
            Interface.SortMode = DataGridViewColumnSortMode.NotSortable;
            Interface.Width = 72;
            // 
            // Sinal
            // 
            Sinal.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle6.ForeColor = Color.White;
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(60, 60, 60);
            Sinal.DefaultCellStyle = dataGridViewCellStyle6;
            Sinal.HeaderText = "Sinal";
            Sinal.MinimumWidth = 6;
            Sinal.Name = "Sinal";
            Sinal.ReadOnly = true;
            Sinal.Width = 69;
            // 
            // Distância
            // 
            Distância.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle7.ForeColor = Color.White;
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(60, 60, 60);
            Distância.DefaultCellStyle = dataGridViewCellStyle7;
            Distância.FillWeight = 80F;
            Distância.HeaderText = "Distância";
            Distância.MinimumWidth = 6;
            Distância.Name = "Distância";
            Distância.ReadOnly = true;
            Distância.SortMode = DataGridViewColumnSortMode.NotSortable;
            Distância.Width = 75;
            // 
            // stsLog
            // 
            stsLog.BackColor = Color.FromArgb(55, 55, 55);
            stsLog.ImageScalingSize = new Size(20, 20);
            stsLog.Items.AddRange(new ToolStripItem[] { stsStatus });
            stsLog.Location = new Point(0, 334);
            stsLog.Name = "stsLog";
            stsLog.Size = new Size(564, 26);
            stsLog.SizingGrip = false;
            stsLog.TabIndex = 1;
            stsLog.Text = "statusStrip1";
            // 
            // stsStatus
            // 
            stsStatus.ForeColor = Color.White;
            stsStatus.Name = "stsStatus";
            stsStatus.Size = new Size(53, 20);
            stsStatus.Text = "Pronto";
            // 
            // tmrAuto
            // 
            tmrAuto.Interval = 5000;
            tmrAuto.Tick += tmrAuto_Tick;
            // 
            // btnToggle
            // 
            btnToggle.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnToggle.BackColor = Color.FromArgb(50, 50, 50);
            btnToggle.FlatAppearance.BorderColor = Color.Gray;
            btnToggle.FlatStyle = FlatStyle.Flat;
            btnToggle.ForeColor = Color.White;
            btnToggle.Location = new Point(374, 0);
            btnToggle.Margin = new Padding(0, 0, 5, 0);
            btnToggle.Name = "btnToggle";
            btnToggle.Size = new Size(81, 29);
            btnToggle.TabIndex = 1;
            btnToggle.Text = "Iniciar";
            btnToggle.UseVisualStyleBackColor = false;
            btnToggle.Click += btnToggle_Click;
            // 
            // pnlTabela
            // 
            pnlTabela.BorderStyle = BorderStyle.FixedSingle;
            pnlTabela.Controls.Add(dgvTabela);
            pnlTabela.Dock = DockStyle.Fill;
            pnlTabela.Location = new Point(10, 10);
            pnlTabela.Margin = new Padding(0);
            pnlTabela.Name = "pnlTabela";
            pnlTabela.Size = new Size(544, 275);
            pnlTabela.TabIndex = 4;
            // 
            // btnConfigs
            // 
            btnConfigs.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnConfigs.BackColor = Color.FromArgb(50, 50, 50);
            btnConfigs.FlatAppearance.BorderColor = Color.Gray;
            btnConfigs.FlatStyle = FlatStyle.Flat;
            btnConfigs.ForeColor = Color.White;
            btnConfigs.Location = new Point(465, 0);
            btnConfigs.Margin = new Padding(5, 0, 0, 0);
            btnConfigs.Name = "btnConfigs";
            btnConfigs.Size = new Size(79, 29);
            btnConfigs.TabIndex = 7;
            btnConfigs.Text = "Config.";
            btnConfigs.UseVisualStyleBackColor = false;
            btnConfigs.Click += btnConfigs_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(flowLayoutPanel1, 0, 1);
            tableLayoutPanel1.Controls.Add(pnlTabela, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(10);
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 39F));
            tableLayoutPanel1.Size = new Size(564, 334);
            tableLayoutPanel1.TabIndex = 8;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(btnConfigs);
            flowLayoutPanel1.Controls.Add(btnToggle);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutPanel1.Location = new Point(10, 295);
            flowLayoutPanel1.Margin = new Padding(0, 10, 0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(544, 29);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(25, 25, 25);
            ClientSize = new Size(564, 360);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(stsLog);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(582, 407);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NetWatcher";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTabela).EndInit();
            stsLog.ResumeLayout(false);
            stsLog.PerformLayout();
            pnlTabela.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dgvTabela;
        private StatusStrip stsLog;
        private ToolStripStatusLabel stsStatus;
        private System.Windows.Forms.Timer tmrAuto;
        private Button btnToggle;
        private Panel pnlTabela;
        private Button btnConfigs;
        private DataGridViewTextBoxColumn Hostname;
        private DataGridViewTextBoxColumn IP;
        private DataGridViewTextBoxColumn MAC;
        private DataGridViewTextBoxColumn Interface;
        private DataGridViewTextBoxColumn Sinal;
        private DataGridViewTextBoxColumn Distância;
        private TableLayoutPanel tableLayoutPanel1;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}
