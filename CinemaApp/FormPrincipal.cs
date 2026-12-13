using CinemaApp.Cadastros;
using CinemaApp.Infra;
using Microsoft.Extensions.DependencyInjection;
using ReaLTaiizor.Forms;

namespace CinemaApp
{
    public partial class FormPrincipal : MaterialForm
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void FormPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                var result = MessageBox.Show("Deseja realmente sair do sistema?", "Sair",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }

        private void ExibeFormulario<TFormulario>() where TFormulario : Form
        {
            var aberto = MdiChildren.OfType<TFormulario>().FirstOrDefault(f => !f.IsDisposed);
            if (aberto is not null)
            {
                aberto.WindowState = FormWindowState.Normal;
                aberto.Activate();
                return;
            }

            var cad = ConfigureDI.ServiceProvider.GetService<TFormulario>();
            if (cad != null && !cad.IsDisposed)
            {
                cad.MdiParent = this;
                cad.Show();
            }
            else
            {
                MessageBox.Show($"Não foi possível abrir o formulário {typeof(TFormulario).Name}.",
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void filmeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroFilme>();
        }

        private void gêneroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroGenero>();
        }

        private void salaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroSala>();
        }

        private void sessãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroSessao>();
        }

        private void ingressoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExibeFormulario<CadastroIngresso>();
        }
    }
}
