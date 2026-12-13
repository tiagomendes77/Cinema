using CinemaApp.Base;
using CinemaApp.Models;
using CinemaDomain;
using CinemaService.Base;
using CinemaService.Validators;

namespace CinemaApp.Cadastros
{
    public partial class CadastroGenero : CadastroBase
    {
        private readonly IBaseService<Genero> _generoService;
        private List<GeneroViewModel> _generos = new();

        public CadastroGenero(IBaseService<Genero> generoService)
        {
            _generoService = generoService;
            InitializeComponent();
            Text = "Cadastro de Gênero";
        }

        private void PreencheObjeto(Genero genero)
        {
            genero.Nome = txtNome.Text.Trim();
        }

        private void PreencheTela(Genero genero)
        {
            txtId.Text = genero.Id.ToString();
            txtNome.Text = genero.Nome;
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var genero = _generoService.ReadById<Genero>(id)
                        ?? throw new Exception("Gênero não encontrado!");
                    PreencheObjeto(genero);
                    _generoService.Update<Genero, Genero, GeneroValidator>(genero);
                }
                else
                {
                    var genero = new Genero();
                    PreencheObjeto(genero);
                    _generoService.Create<Genero, Genero, GeneroValidator>(genero);
                }

                LimpaCampos();
                tabControlCadastro.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void Deletar(int id)
        {
            try
            {
                _generoService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _generos = _generoService.ReadAll<GeneroViewModel>().ToList();
            dataGridViewConsulta.DataSource = _generos;

            if (dataGridViewConsulta.Columns["Nome"] is not null)
                dataGridViewConsulta.Columns["Nome"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var genero = _generoService.ReadById<Genero>(id);
            if (genero is not null)
                PreencheTela(genero);
        }
    }
}
