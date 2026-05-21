using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using Windows.ApplicationModel.VoiceCommands;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace NetWatcher
{
    public partial class FormConfig : Form
    {
        bool configuracoesAlteradas;

        public FormConfig()
        {
            InitializeComponent();

            LoadConfigs();

            configuracoesAlteradas = false;
        }

        private void txbPassword_LostFocus(object sender, EventArgs e)
        {
            txbPassword.PasswordChar = '*';
        }

        private bool CheckValues()
        {
            // Validação do Endereço IP
            if (!string.IsNullOrEmpty(txbModemIP.Text))
            {
                IPAddress ipAddress;
                bool isValidIP = IPAddress.TryParse(txbModemIP.Text, out ipAddress);

                if (!isValidIP)
                {
                    MessageBox.Show("O endereço IP inserido não é válido.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txbModemIP.Focus();
                    return false;
                }
            }
            else
            {
                MessageBox.Show("O campo de endereço IP não pode estar vazio.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txbModemIP.Focus();
                return false;
            }

            // Validação do campo de Usuário
            if (string.IsNullOrEmpty(txbUsername.Text))
            {
                MessageBox.Show("O campo de usuário não pode estar vazio.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txbUsername.Focus();
                return false;
            }

            // Validação do campo de Senha
            if (string.IsNullOrEmpty(txbPassword.Text))
            {
                MessageBox.Show("O campo de senha não pode estar vazio.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txbPassword.Focus();
                return false;
            }

            return true; // Retorna true se todas as validações passarem
        }

        private void LoadConfigs()
        {
            txbModemIP.Text = Config.Instance.ModemIP;
            txbUsername.Text = Config.Instance.Username;
            txbPassword.Text = Config.Instance.Password;
            txtLoginPage.Text = Config.Instance.LoginPage;
            txtLoginEndpoint.Text = Config.Instance.LoginEndpoint;
            txtHostsEndpoint.Text = Config.Instance.HostsEndpoint;
            txtWifiAssocEndp.Text = Config.Instance.WifiAssociationEndpoint;
            nudIntervalo.Value = Config.Instance.DataInterval;
        }

        private void SaveConfigs()
        {
            Config.Instance.ModemIP = txbModemIP.Text;
            Config.Instance.Username = txbUsername.Text;
            Config.Instance.Password = txbPassword.Text;
            Config.Instance.LoginPage = txtLoginPage.Text;
            Config.Instance.LoginEndpoint = txtLoginEndpoint.Text;
            Config.Instance.HostsEndpoint = txtHostsEndpoint.Text;
            Config.Instance.WifiAssociationEndpoint = txtWifiAssocEndp.Text;
            Config.Instance.DataInterval = (int)nudIntervalo.Value;

            Config.Instance.Save();

            configuracoesAlteradas = false;
            this.DialogResult = DialogResult.OK;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (configuracoesAlteradas)
            {
                if (CheckValues())
                {
                    SaveConfigs();
                    this.Close();
                }
            }
            else
            {
                this.Close();
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormConfig_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (configuracoesAlteradas)
            {
                var resultado = MessageBox.Show("Você tem alterações não salvas. Deseja sair sem salvar?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (resultado == DialogResult.No)
                {
                    e.Cancel = true;
                }
                else
                {
                    this.DialogResult = DialogResult.Cancel;
                }
            }
        }

        private void OnConfigChanged(object sender, EventArgs e)
        {
            configuracoesAlteradas = true;
        }

        private void btnResetURLS_Click(object sender, EventArgs e)
        {
            var resultado = MessageBox.Show(
                "Restaurar as urls para o padrão?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (resultado == DialogResult.Yes)
            {
                Config.ResetUrls();
                txtLoginPage.Text = Config.Instance.LoginPage;
                txtLoginEndpoint.Text = Config.Instance.LoginEndpoint;
                txtHostsEndpoint.Text = Config.Instance.HostsEndpoint;
                txtWifiAssocEndp.Text = Config.Instance.WifiAssociationEndpoint;
                configuracoesAlteradas = true;
            }
        }
    }
}
