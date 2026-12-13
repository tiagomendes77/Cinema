using CinemaApp.Base;
using CinemaApp.Models;
using CinemaDomain;
using CinemaService.Base;
using CinemaService.Validators;

namespace CinemaApp.Cadastros
{
    public partial class CadastroFilme : CadastroBase
    {
        private readonly IBaseService<Filme> _filmeService;
        private readonly IBaseService<Genero> _generoService;
        private List<FilmeViewModel> _filmes = new();
        private List<GeneroViewModel> _generos = new();

        public CadastroFilme(IBaseService<Filme> filmeService, IBaseService<Genero> generoService)
        {
            _filmeService = filmeService;
            _generoService = generoService;
            InitializeComponent();
            Text = "Cadastro de Filme";
            CarregaComboGeneros();
        }

        private void CarregaComboGeneros()
        {
            _generos = _generoService.ReadAll<GeneroViewModel>().ToList();
            cboGenero.DataSource = null;
            cboGenero.DisplayMember = nameof(GeneroViewModel.Nome);
            cboGenero.ValueMember = nameof(GeneroViewModel.Id);
            cboGenero.DataSource = _generos;
            cboGenero.SelectedIndex = -1;
        }

        private void PreencheObjeto(Filme filme)
        {
            filme.Nome = txtNome.Text.Trim();
            filme.Classificacao = cboClassificacao.SelectedItem?.ToString() ?? string.Empty;
            filme.Genero = cboGenero.SelectedValue is int generoId
                ? _generoService.ReadById<Genero>(generoId)!
                : null!;
            filme.Duracao = Convert.ToInt32(numDuracao.Value);
        }

        private void PreencheTela(Filme filme)
        {
            txtId.Text = filme.Id.ToString();
            txtNome.Text = filme.Nome;
            cboClassificacao.SelectedItem = filme.Classificacao;
            cboGenero.SelectedItem = _generos.FirstOrDefault(g => g.Id == filme.Genero?.Id);
            numDuracao.Value = Math.Clamp(filme.Duracao, numDuracao.Minimum, numDuracao.Maximum);
        }

        protected override void Novo()
        {
            CarregaComboGeneros();
            base.Novo();
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var filme = _filmeService.ReadById<Filme>(id, new[] { "Genero" })
                        ?? throw new Exception("Filme não encontrado!");
                    PreencheObjeto(filme);
                    _filmeService.Update<Filme, Filme, FilmeValidator>(filme);
                }
                else
                {
                    var filme = new Filme();
                    PreencheObjeto(filme);
                    _filmeService.Create<Filme, Filme, FilmeValidator>(filme);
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
                _filmeService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _filmes = _filmeService.ReadAll<FilmeViewModel>(new[] { "Genero" }).ToList();
            dataGridViewConsulta.DataSource = _filmes;

            if (dataGridViewConsulta.Columns["Nome"] is not null)
                dataGridViewConsulta.Columns["Nome"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            if (dataGridViewConsulta.Columns["GeneroId"] is not null)
                dataGridViewConsulta.Columns["GeneroId"].Visible = false;
            if (dataGridViewConsulta.Columns["GeneroNome"] is not null)
                dataGridViewConsulta.Columns["GeneroNome"].HeaderText = "Gênero";
            if (dataGridViewConsulta.Columns["Classificacao"] is not null)
                dataGridViewConsulta.Columns["Classificacao"].HeaderText = "Classificação";
            if (dataGridViewConsulta.Columns["Duracao"] is not null)
                dataGridViewConsulta.Columns["Duracao"].HeaderText = "Duração (min)";
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            CarregaComboGeneros();
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var filme = _filmeService.ReadById<Filme>(id, new[] { "Genero" });
            if (filme is not null)
                PreencheTela(filme);
        }
    }
}
