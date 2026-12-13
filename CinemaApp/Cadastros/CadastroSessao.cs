using System.Globalization;
using CinemaApp.Base;
using CinemaApp.Models;
using CinemaDomain;
using CinemaService.Base;
using CinemaService.Validators;

namespace CinemaApp.Cadastros
{
    public partial class CadastroSessao : CadastroBase
    {
        private readonly IBaseService<Sessao> _sessaoService;
        private readonly IBaseService<Filme> _filmeService;
        private readonly IBaseService<Sala> _salaService;
        private List<SessaoViewModel> _sessoes = new();
        private List<FilmeViewModel> _filmes = new();
        private List<SalaViewModel> _salas = new();

        public CadastroSessao(
            IBaseService<Sessao> sessaoService,
            IBaseService<Filme> filmeService,
            IBaseService<Sala> salaService)
        {
            _sessaoService = sessaoService;
            _filmeService = filmeService;
            _salaService = salaService;
            InitializeComponent();
            Text = "Cadastro de Sessão";
            CarregaCombos();
            dtpData.Value = DateTime.Today.AddDays(1);
        }

        private void CarregaCombos()
        {
            _filmes = _filmeService.ReadAll<FilmeViewModel>(new[] { "Genero" }).ToList();
            cboFilme.DataSource = null;
            cboFilme.DisplayMember = nameof(FilmeViewModel.Nome);
            cboFilme.ValueMember = nameof(FilmeViewModel.Id);
            cboFilme.DataSource = _filmes;
            cboFilme.SelectedIndex = -1;

            _salas = _salaService.ReadAll<SalaViewModel>().ToList();
            cboSala.DataSource = null;
            cboSala.DisplayMember = nameof(SalaViewModel.Numero);
            cboSala.ValueMember = nameof(SalaViewModel.Id);
            cboSala.DataSource = _salas;
            cboSala.SelectedIndex = -1;
        }

        private static decimal ParsePreco(string texto)
        {
            var limpo = texto.Replace("R$", "", StringComparison.OrdinalIgnoreCase)
                             .Replace("$", "")
                             .Trim();

            if (decimal.TryParse(limpo, NumberStyles.Number, CultureInfo.CurrentCulture, out var valorLocal))
                return valorLocal;

            if (decimal.TryParse(limpo.Replace(",", "."), NumberStyles.Number, CultureInfo.InvariantCulture, out var valorInv))
                return valorInv;

            return 0m;
        }

        private void PreencheObjeto(Sessao sessao)
        {
            sessao.Filme = cboFilme.SelectedValue is int filmeId
                ? _filmeService.ReadById<Filme>(filmeId, new[] { "Genero" })!
                : null!;
            sessao.Sala = cboSala.SelectedValue is int salaId
                ? _salaService.ReadById<Sala>(salaId)!
                : null!;
            sessao.Data = dtpData.Value.Date.Add(new TimeSpan(dtpHora.Value.Hour, dtpHora.Value.Minute, 0));
            sessao.Preco = ParsePreco(txtPreco.Text);
        }

        private void PreencheTela(Sessao sessao)
        {
            txtId.Text = sessao.Id.ToString();
            cboFilme.SelectedItem = _filmes.FirstOrDefault(f => f.Id == sessao.Filme?.Id);
            cboSala.SelectedItem = _salas.FirstOrDefault(s => s.Id == sessao.Sala?.Id);
            dtpData.Value = sessao.Data.Date;
            dtpHora.Value = DateTime.Today.Add(sessao.Data.TimeOfDay);
            txtPreco.Text = sessao.Preco.ToString("F2");
        }

        protected override void Novo()
        {
            CarregaCombos();
            base.Novo();
            dtpData.Value = DateTime.Today.AddDays(1);
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var sessao = _sessaoService.ReadById<Sessao>(id, new[] { "Filme", "Sala" })
                        ?? throw new Exception("Sessão não encontrada!");
                    PreencheObjeto(sessao);
                    _sessaoService.Update<Sessao, Sessao, SessaoValidator>(sessao);
                }
                else
                {
                    var sessao = new Sessao();
                    PreencheObjeto(sessao);
                    _sessaoService.Create<Sessao, Sessao, SessaoValidator>(sessao);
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
                _sessaoService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _sessoes = _sessaoService.ReadAll<SessaoViewModel>(new[] { "Filme", "Sala" }).ToList();
            dataGridViewConsulta.DataSource = _sessoes;

            if (dataGridViewConsulta.Columns["FilmeId"] is not null)
                dataGridViewConsulta.Columns["FilmeId"].Visible = false;
            if (dataGridViewConsulta.Columns["SalaId"] is not null)
                dataGridViewConsulta.Columns["SalaId"].Visible = false;
            if (dataGridViewConsulta.Columns["FilmeNome"] is not null)
            {
                dataGridViewConsulta.Columns["FilmeNome"].HeaderText = "Filme";
                dataGridViewConsulta.Columns["FilmeNome"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            if (dataGridViewConsulta.Columns["SalaNumero"] is not null)
                dataGridViewConsulta.Columns["SalaNumero"].HeaderText = "Sala";
            if (dataGridViewConsulta.Columns["Data"] is not null)
                dataGridViewConsulta.Columns["Data"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            if (dataGridViewConsulta.Columns["Preco"] is not null)
            {
                dataGridViewConsulta.Columns["Preco"].HeaderText = "Preço";
                dataGridViewConsulta.Columns["Preco"].DefaultCellStyle.Format = "C2";
            }
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            CarregaCombos();
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var sessao = _sessaoService.ReadById<Sessao>(id, new[] { "Filme", "Sala" });
            if (sessao is not null)
                PreencheTela(sessao);
        }
    }
}
