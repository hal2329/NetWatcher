namespace NetWatcher
{
    partial class FormConfig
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
            gbModem = new GroupBox();
            txbModemIP = new TextBox();
            lbIP = new Label();
            lbPassword = new Label();
            lbUsername = new Label();
            txbUsername = new TextBox();
            txbPassword = new TextBox();
            btnSalvar = new Button();
            btnCancelar = new Button();
            gbIntervalo = new GroupBox();
            lblIntervalo = new Label();
            nudIntervalo = new NumericUpDown();
            groupBox1 = new GroupBox();
            btnResetURLS = new Button();
            label4 = new Label();
            txtWifiAssocEndp = new TextBox();
            txtLoginPage = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtLoginEndpoint = new TextBox();
            txtHostsEndpoint = new TextBox();
            gbModem.SuspendLayout();
            gbIntervalo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudIntervalo).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // gbModem
            // 
            gbModem.BackColor = Color.Transparent;
            gbModem.Controls.Add(txbModemIP);
            gbModem.Controls.Add(lbIP);
            gbModem.Controls.Add(lbPassword);
            gbModem.Controls.Add(lbUsername);
            gbModem.Controls.Add(txbUsername);
            gbModem.Controls.Add(txbPassword);
            gbModem.ForeColor = Color.White;
            gbModem.Location = new Point(11, 12);
            gbModem.Name = "gbModem";
            gbModem.Size = new Size(149, 216);
            gbModem.TabIndex = 9;
            gbModem.TabStop = false;
            gbModem.Text = "Modem";
            // 
            // txbModemIP
            // 
            txbModemIP.BackColor = Color.FromArgb(50, 50, 50);
            txbModemIP.BorderStyle = BorderStyle.FixedSingle;
            txbModemIP.ForeColor = Color.White;
            txbModemIP.Location = new Point(6, 49);
            txbModemIP.Name = "txbModemIP";
            txbModemIP.Size = new Size(137, 27);
            txbModemIP.TabIndex = 0;
            txbModemIP.TextChanged += OnConfigChanged;
            // 
            // lbIP
            // 
            lbIP.AutoSize = true;
            lbIP.Location = new Point(5, 26);
            lbIP.Name = "lbIP";
            lbIP.RightToLeft = RightToLeft.No;
            lbIP.Size = new Size(87, 20);
            lbIP.TabIndex = 6;
            lbIP.Text = "Endereço IP";
            // 
            // lbPassword
            // 
            lbPassword.AutoSize = true;
            lbPassword.Location = new Point(5, 142);
            lbPassword.Name = "lbPassword";
            lbPassword.RightToLeft = RightToLeft.No;
            lbPassword.Size = new Size(49, 20);
            lbPassword.TabIndex = 8;
            lbPassword.Text = "Senha";
            // 
            // lbUsername
            // 
            lbUsername.AutoSize = true;
            lbUsername.Location = new Point(5, 84);
            lbUsername.Name = "lbUsername";
            lbUsername.RightToLeft = RightToLeft.No;
            lbUsername.Size = new Size(59, 20);
            lbUsername.TabIndex = 7;
            lbUsername.Text = "Usuário";
            // 
            // txbUsername
            // 
            txbUsername.BackColor = Color.FromArgb(50, 50, 50);
            txbUsername.BorderStyle = BorderStyle.FixedSingle;
            txbUsername.ForeColor = Color.White;
            txbUsername.Location = new Point(6, 107);
            txbUsername.Name = "txbUsername";
            txbUsername.RightToLeft = RightToLeft.No;
            txbUsername.Size = new Size(137, 27);
            txbUsername.TabIndex = 1;
            txbUsername.TextChanged += OnConfigChanged;
            // 
            // txbPassword
            // 
            txbPassword.BackColor = Color.FromArgb(50, 50, 50);
            txbPassword.BorderStyle = BorderStyle.FixedSingle;
            txbPassword.ForeColor = Color.White;
            txbPassword.Location = new Point(6, 165);
            txbPassword.Name = "txbPassword";
            txbPassword.RightToLeft = RightToLeft.No;
            txbPassword.Size = new Size(137, 27);
            txbPassword.TabIndex = 2;
            txbPassword.TextChanged += OnConfigChanged;
            txbPassword.LostFocus += txbPassword_LostFocus;
            // 
            // btnSalvar
            // 
            btnSalvar.BackColor = Color.FromArgb(50, 50, 50);
            btnSalvar.FlatAppearance.BorderColor = Color.Gray;
            btnSalvar.FlatStyle = FlatStyle.Flat;
            btnSalvar.ForeColor = Color.White;
            btnSalvar.Location = new Point(379, 332);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(81, 34);
            btnSalvar.TabIndex = 9;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = false;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(50, 50, 50);
            btnCancelar.FlatAppearance.BorderColor = Color.Gray;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(288, 332);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(81, 34);
            btnCancelar.TabIndex = 10;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // gbIntervalo
            // 
            gbIntervalo.Controls.Add(lblIntervalo);
            gbIntervalo.Controls.Add(nudIntervalo);
            gbIntervalo.ForeColor = Color.White;
            gbIntervalo.Location = new Point(11, 234);
            gbIntervalo.Name = "gbIntervalo";
            gbIntervalo.Size = new Size(149, 87);
            gbIntervalo.TabIndex = 20;
            gbIntervalo.TabStop = false;
            gbIntervalo.Text = "Atualização";
            // 
            // lblIntervalo
            // 
            lblIntervalo.AutoSize = true;
            lblIntervalo.Location = new Point(70, 39);
            lblIntervalo.Name = "lblIntervalo";
            lblIntervalo.RightToLeft = RightToLeft.No;
            lblIntervalo.Size = new Size(72, 20);
            lblIntervalo.TabIndex = 13;
            lblIntervalo.Text = "segundos";
            // 
            // nudIntervalo
            // 
            nudIntervalo.BackColor = Color.FromArgb(50, 50, 50);
            nudIntervalo.ForeColor = Color.White;
            nudIntervalo.Location = new Point(7, 32);
            nudIntervalo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudIntervalo.Name = "nudIntervalo";
            nudIntervalo.Size = new Size(59, 27);
            nudIntervalo.TabIndex = 3;
            nudIntervalo.TextAlign = HorizontalAlignment.Center;
            nudIntervalo.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudIntervalo.ValueChanged += OnConfigChanged;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(btnResetURLS);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtWifiAssocEndp);
            groupBox1.Controls.Add(txtLoginPage);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtLoginEndpoint);
            groupBox1.Controls.Add(txtHostsEndpoint);
            groupBox1.ForeColor = Color.White;
            groupBox1.Location = new Point(172, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(288, 309);
            groupBox1.TabIndex = 21;
            groupBox1.TabStop = false;
            groupBox1.Text = "URLS (Avançado)";
            // 
            // btnResetURLS
            // 
            btnResetURLS.BackColor = Color.FromArgb(50, 50, 50);
            btnResetURLS.FlatAppearance.BorderColor = Color.Gray;
            btnResetURLS.FlatStyle = FlatStyle.Flat;
            btnResetURLS.ForeColor = Color.White;
            btnResetURLS.Location = new Point(70, 261);
            btnResetURLS.Name = "btnResetURLS";
            btnResetURLS.Size = new Size(146, 34);
            btnResetURLS.TabIndex = 8;
            btnResetURLS.Text = "Restaurar Padrão";
            btnResetURLS.UseVisualStyleBackColor = false;
            btnResetURLS.Click += btnResetURLS_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(5, 199);
            label4.Name = "label4";
            label4.RightToLeft = RightToLeft.No;
            label4.Size = new Size(219, 20);
            label4.TabIndex = 10;
            label4.Text = "WIFI_ASSOCIATION_ENDPOINT ";
            // 
            // txtWifiAssocEndp
            // 
            txtWifiAssocEndp.BackColor = Color.FromArgb(50, 50, 50);
            txtWifiAssocEndp.BorderStyle = BorderStyle.FixedSingle;
            txtWifiAssocEndp.ForeColor = Color.White;
            txtWifiAssocEndp.Location = new Point(7, 222);
            txtWifiAssocEndp.Name = "txtWifiAssocEndp";
            txtWifiAssocEndp.RightToLeft = RightToLeft.No;
            txtWifiAssocEndp.Size = new Size(275, 27);
            txtWifiAssocEndp.TabIndex = 7;
            txtWifiAssocEndp.TextChanged += OnConfigChanged;
            // 
            // txtLoginPage
            // 
            txtLoginPage.BackColor = Color.FromArgb(50, 50, 50);
            txtLoginPage.BorderStyle = BorderStyle.FixedSingle;
            txtLoginPage.ForeColor = Color.White;
            txtLoginPage.Location = new Point(6, 48);
            txtLoginPage.Name = "txtLoginPage";
            txtLoginPage.Size = new Size(276, 27);
            txtLoginPage.TabIndex = 4;
            txtLoginPage.TextChanged += OnConfigChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(5, 25);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.No;
            label1.Size = new Size(92, 20);
            label1.TabIndex = 6;
            label1.Text = "LOGIN_PAGE";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(5, 141);
            label2.Name = "label2";
            label2.RightToLeft = RightToLeft.No;
            label2.Size = new Size(137, 20);
            label2.TabIndex = 8;
            label2.Text = "HOSTS_ENDPOINT ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(5, 83);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.No;
            label3.Size = new Size(129, 20);
            label3.TabIndex = 7;
            label3.Text = "LOGIN_ENDPOINT";
            // 
            // txtLoginEndpoint
            // 
            txtLoginEndpoint.BackColor = Color.FromArgb(50, 50, 50);
            txtLoginEndpoint.BorderStyle = BorderStyle.FixedSingle;
            txtLoginEndpoint.ForeColor = Color.White;
            txtLoginEndpoint.Location = new Point(6, 106);
            txtLoginEndpoint.Name = "txtLoginEndpoint";
            txtLoginEndpoint.RightToLeft = RightToLeft.No;
            txtLoginEndpoint.Size = new Size(276, 27);
            txtLoginEndpoint.TabIndex = 5;
            txtLoginEndpoint.TextChanged += OnConfigChanged;
            // 
            // txtHostsEndpoint
            // 
            txtHostsEndpoint.BackColor = Color.FromArgb(50, 50, 50);
            txtHostsEndpoint.BorderStyle = BorderStyle.FixedSingle;
            txtHostsEndpoint.ForeColor = Color.White;
            txtHostsEndpoint.Location = new Point(6, 164);
            txtHostsEndpoint.Name = "txtHostsEndpoint";
            txtHostsEndpoint.RightToLeft = RightToLeft.No;
            txtHostsEndpoint.Size = new Size(276, 27);
            txtHostsEndpoint.TabIndex = 6;
            txtHostsEndpoint.TextChanged += OnConfigChanged;
            // 
            // FormConfig
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.FromArgb(25, 25, 25);
            ClientSize = new Size(470, 378);
            Controls.Add(groupBox1);
            Controls.Add(gbIntervalo);
            Controls.Add(btnCancelar);
            Controls.Add(btnSalvar);
            Controls.Add(gbModem);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormConfig";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Configurações";
            FormClosing += FormConfig_FormClosing;
            gbModem.ResumeLayout(false);
            gbModem.PerformLayout();
            gbIntervalo.ResumeLayout(false);
            gbIntervalo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudIntervalo).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbModem;
        private TextBox txbModemIP;
        private Label lbIP;
        private Label lbPassword;
        private Label lbUsername;
        private TextBox txbUsername;
        private TextBox txbPassword;
        private Button btnSalvar;
        private Button btnCancelar;
        private GroupBox gbIntervalo;
        private Label lblIntervalo;
        private NumericUpDown nudIntervalo;
        private GroupBox groupBox1;
        private TextBox txtLoginPage;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtLoginEndpoint;
        private TextBox txtHostsEndpoint;
        private Label label4;
        private TextBox txtWifiAssocEndp;
        private Button btnResetURLS;
    }
}