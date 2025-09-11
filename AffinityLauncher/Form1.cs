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

namespace AffinityLauncher
{
    public partial class Form1 : Form
    {
        // Variável para guardar o caminho do aplicativo que queremos abrir
        private string targetAppPath;
        public Form1(string[] args)
        {
            InitializeComponent();

            // Verifica se recebemos o caminho de um aplicativo ao iniciar
            if (args.Length == 0 || string.IsNullOrWhiteSpace(args[0]))
            {
                MessageBox.Show("Este programa deve ser usado através do menu de contexto (botão direito).\nNenhum aplicativo de destino foi fornecido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Fecha o programa se ele for aberto diretamente
                Environment.Exit(1);
            }
            targetAppPath = args[0];
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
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
                return; // Para a execução se nenhum núcleo foi selecionado
                }

                // Cria um novo processo para o aplicativo de destino
                Process process = new Process();
                process.StartInfo.FileName = targetAppPath;

                // Inicia o processo
                process.Start();

                //Define a afinidade logo após iniciar o processo
                process.ProcessorAffinity = (IntPtr)affinityMask;

                // Fecha o nosso launcher, pois o trabalho está feito
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocorreu um erro ao tentar iniciar o aplicativo:\n" + ex.Message, "Erro Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }
    }
}
