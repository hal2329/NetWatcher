using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Media;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Text.Json;
using System.Collections.Generic;
using static System.Windows.Forms.AxHost;
using NetWatcher.Core;

namespace NetWatcher
{
    public partial class FormMain : Form
    {
        private bool _isLoggedIn = false;
        private bool _isUpdating = false;

        private ModemAPIClient _modemClient;

        public FormMain()
        {
            InitializeComponent();

            _modemClient = new ModemAPIClient();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SetStatus("Programa iniciado. Clique em 'Iniciar' para começar.");
            btnToggle.Text = "Iniciar";
        }

        private void SetStatus(string text)
        {
            if (this.IsHandleCreated)
            {
                this.BeginInvoke((MethodInvoker)delegate
                {
                    stsStatus.Text = text;
                });
            }
        }

        private async void btnToggle_Click(object sender, EventArgs e)
        {
            if (btnToggle.Text == "Parar")
            {
                tmrAuto.Stop();
                SetStatus("Monitoramento parado. Clique em 'Iniciar' para reiniciar.");
                btnToggle.Text = "Iniciar";
                return;
            }

            if (_isLoggedIn)
            {
                tmrAuto.Start();
                SetStatus("Sessão existente! Reiniciando monitoramento...");
                btnToggle.Text = "Parar";
                return;
            }

            btnToggle.Enabled = false;
            SetStatus("Iniciando a sessão de login...");

            try
            {
                bool loginSuccess = await _modemClient.PerformLoginAsync();
                if (loginSuccess)
                {
                    SetStatus("Login realizado!");
                    _isLoggedIn = true;

                    await GetAndDisplayHostDataAsync();

                    tmrAuto.Interval = Config.Instance.DataInterval * 1000;
                    tmrAuto.Start();
                    btnToggle.Text = "Parar";
                }
            }
            catch (Exception ex)
            {
                SetStatus($"Erro durante o login: {ex.Message}");
                MessageBox.Show($"Ocorreu um erro fatal durante o login: {ex.Message}", "Erro de Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnToggle.Enabled = true;
            }
        }

        private async void tmrAuto_Tick(object sender, EventArgs e)
        {
            if (_isUpdating) return;
            _isUpdating = true;

            try
            {
                await GetAndDisplayHostDataAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"OCORREU UM ERRO FATAL: {ex.Message}");
                _isLoggedIn = false;
                tmrAuto.Stop();
                btnToggle.Text = "Iniciar";
            }
            finally
            {
                _isUpdating = false;
            }
        }

        private async Task GetAndDisplayHostDataAsync()
        {
            try
            {
                SetStatus("Buscando dados no modem...");

                var hostInfos = await _modemClient.FetchDeviceListAsync();

                SetStatus($"Requisição bem-sucedida! Processando {hostInfos.Count} hosts...");

                dgvTabela.Invoke(new Action(() => dgvTabela.Rows.Clear()));

                if (hostInfos != null)
                {
                    foreach (var host in hostInfos)
                    {
                        var hostname = host.Hostname;
                        var ip = host.Ip;
                        var macString = host.Mac;

                        string hostInterfaceName = InterfaceName(Convert.ToInt32(host.InterfaceType));

                        if (!hostInterfaceName.Equals("None", StringComparison.OrdinalIgnoreCase))
                        {
                            DataGridViewRow newRow = new DataGridViewRow();

                            string bandaCurta = host.Banda?.Replace("GHz", "").Trim() ?? "";

                            string textoInterface = !string.IsNullOrEmpty(bandaCurta)
                                ? $"{hostInterfaceName} {bandaCurta}"
                                : hostInterfaceName;

                            newRow.CreateCells(dgvTabela,
                                hostname,
                                ip,
                                macString,
                                textoInterface.Trim(),
                                host.Rssi != 0 ? $"{host.Rssi} dBm" : "N/A",
                                host.DistanciaEstimada > 0 ? $"{host.DistanciaEstimada:F2} m" : "N/A"
                            );

                            dgvTabela.Invoke(new Action(() => dgvTabela.Rows.Add(newRow)));
                        }
                    }
                }

                SetStatus($"Atualizado em {DateTime.Now:HH:mm:ss}");
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is HttpRequestException)
            {
                // Se a sessão expirou, tente refazer o login
                SetStatus("Sessão expirada ou falha na comunicação. Tentando novo login...");
                if (await _modemClient.PerformLoginAsync())
                {
                    SetStatus("Login bem-sucedido. Tente novamente.");
                    // O timer fará a próxima tentativa na próxima iteração
                }
                else
                {
                    // Se falhar o relogin, lançamos para interromper o timer
                    throw new Exception("Falha ao restabelecer a sessão.");
                }
            }
            catch (Exception ex)
            {
                SetStatus($"OCORREU UM ERRO na atualização: {ex.GetType().Name} - {ex.Message}");
                throw;
            }
        }

        private string InterfaceName(int intfType)
        {
            switch (intfType)
            {
                case 0:
                    return "None";
                case 1:
                    return "Ethernet";
                case 3:
                    return "WiFi";
                default:
                    return "None";
            }
        }

        private void tsmiSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnConfigs_Click(object sender, EventArgs e)
        {
            using (var formConfig = new FormConfig())
            {
                var resultado = formConfig.ShowDialog();
                if (resultado == DialogResult.OK && tmrAuto.Enabled)
                {
                    tmrAuto.Interval = Config.Instance.DataInterval * 1000;
                }
            }
        }
    }
}