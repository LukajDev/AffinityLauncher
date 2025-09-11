using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics; // Manipula os processos
using Microsoft.Win32; // Manipular o Registro do Windows

namespace AffinityLauncher
{
    public partial class Form1 : Form
    {
        // Variável para guardar o caminho do aplicativo
        private string targetAppPath;

        // Nomes das chaves do Registro
        private const string MenuName = "AbrirComAfinidadeCPU";
        private const string MenuText = "Abrir com Afinidade de CPU";

        public Form1(string[] args)
        {
            InitializeComponent();

            // LÓGICA PRINCIPAL: Decide qual painel mostrar
            if (args.Length == 0)
            {
                // MODO GERENCIAMENTO: Nenhum argumento, o app foi aberto diretamente.
                this.Text = "Affinity Launcher - Gerenciamento";
                pnlAfinidade.Visible = false;
                pnlAfinidade.Visible = true;
                pnlAfinidade.Dock = DockStyle.Fill; // Faz o painel ocupar todo o espaço
            }
            else
            {
                // MODO AFINIDADE: Recebemos um caminho de arquivo.
                this.Text = "Definir Afinidade";
                targetAppPath = args[0];
                pnlAfinidade.Visible = false;
                pnlAfinidade.Visible = true;
                pnlAfinidade.Dock = DockStyle.Fill;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(targetAppPath))
            {
                // Pega a contagem de processadores lógicos (núcleos/threads) do computador
                int coreCount = Environment.ProcessorCount;

                // Cria um CheckBox para cada núcleo
                for (int i = 0; i < coreCount; i++)
                {
                    CheckBox chk = new CheckBox();
                    chk.Text = "CPU " + i;
                    chk.Checked = true; // Deixa todos marcados por padrão
                    flpCores.Controls.Add(chk); // Adiciona o CheckBox ao nosso painel
                }
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            // Simplesmente fecha a nossa janela
            this.Close();
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            try 
            { 
                // Calcula a "máscara de afinidade". É um número que representa a combinação de CPUs.
                long affinityMask = 0;
                for (int i = 0; i < flpCores.Controls.Count; i++)
                {  
                    CheckBox chk = flpCores.Controls[i] as CheckBox;
                    if (chk.Checked)
                    {
                        // Este cálculo (deslocamento de bits) é como a afinidade funciona.
                        // CPU 0 -> 1, CPU 1 -> 2, CPU 2 -> 4, CPU 3 -> 8, etc.
                        // Somando eles, criamos a máscara. Ex: CPU 0 + CPU 2 = 1 + 4 = 5.
                       affinityMask += 1L << i;
                    }
                }

                if (affinityMask == 0)
                {
                MessageBox.Show("Selecione pelo menos um núcleo de CPU.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
                }

                // Cria um novo processo para o aplicativo de destino
                Process process = new Process();
                process.StartInfo.FileName = targetAppPath;

                // Inicia o processo
                process.Start();

                //Define a afinidade logo após iniciar o processo
                process.ProcessorAffinity = (IntPtr)affinityMask;

                // Fecha o launcher
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocorreu um erro ao tentar iniciar o aplicativo:\n" + ex.Message, "Erro Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void btnInstalar_Click(object sender, EventArgs e)
        {
            try
            {
                // Instala para arquivos .exe e .lnk (atalhos)
                InstallContextMenu("exefile");
                InstallContextMenu("lnkfile");
                MessageBox.Show("Menu de contexto instalado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocorreu um erro ao tentar instalar o menu de contexto:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            try
            {
                // Remove de arquivos .exe e .lnk
                RemoveContextMenu("exefile");
                RemoveContextMenu("lnkfile");
                MessageBox.Show("Menu de contexto removido com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Falha ao remover o menu de contexto.\n\nErro: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InstallContextMenu(string fileType)
        {
            // O caminho completo para o .exe
            string exePath = Application.ExecutablePath;

            // Chave principal: HKEY_CLASSES_ROOT\exefile\shell
            RegistryKey key = Registry.ClassesRoot.CreateSubKey($"{fileType}\\shell\\{MenuName}");
            key.SetValue(null, MenuText); // Define o texto do menu
            key.Close();

            // Chave do comando: HKEY_CLASSES_ROOT\exefile\shell\AbrirComAfinidadeCPU\command
            RegistryKey commandKey = Registry.ClassesRoot.CreateSubKey($"{fileType}\\shell\\{MenuName}\\command");
            // Define o comando a ser executado
            commandKey.SetValue(null, $"\"{exePath}\" \"%1\"");
            commandKey.Close();
        }

        private void RemoveContextMenu(string fileType)
        {
            // Simplesmente apaga a chave que criou
            Registry.ClassesRoot.DeleteSubKeyTree($"{fileType}\\shell\\{MenuName}", false); 
        }
    }
}
