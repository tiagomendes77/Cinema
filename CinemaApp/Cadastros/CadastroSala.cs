using CinemaApp.Base;
using CinemaApp.Models;
using CinemaDomain;
using CinemaService.Base;
using CinemaService.Validators;

namespace CinemaApp.Cadastros
{
    public partial class CadastroSala : CadastroBase
    {
        private readonly IBaseService<Sala> _salaService;
        private List<SalaViewModel> _salas = new();

        public CadastroSala(IBaseService<Sala> salaService)
        {
            _salaService = salaService;
            InitializeComponent();
            Text = "Cadastro de Sala";

            nudCapacidade.Maximum = 1000000;
            nudCapacidade.ReadOnly = true;
            nudFileiras.ValueChanged += AtualizarCapacidade;
            nudAssentos.ValueChanged += AtualizarCapacidade;
            AtualizarCapacidade(this, EventArgs.Empty);
        }

        private void AtualizarCapacidade(object? sender, EventArgs e)
        {
            nudCapacidade.Value = nudFileiras.Value * nudAssentos.Value;
        }

        private void PreencheObjeto(Sala sala)
        {
            sala.Numero = (int)nudNumero.Value;
            sala.Fileiras = (int)nudFileiras.Value;
            sala.Assentos = (int)nudAssentos.Value;
            sala.Capacidade = sala.Fileiras * sala.Assentos;
        }

        private void PreencheTela(Sala sala)
        {
            txtId.Text = sala.Id.ToString();
            nudNumero.Value = Math.Clamp(sala.Numero, nudNumero.Minimum, nudNumero.Maximum);
            nudFileiras.Value = Math.Clamp(sala.Fileiras, nudFileiras.Minimum, nudFileiras.Maximum);
            nudAssentos.Value = Math.Clamp(sala.Assentos, nudAssentos.Minimum, nudAssentos.Maximum);
            nudCapacidade.Value = Math.Clamp(sala.Capacidade, nudCapacidade.Minimum, nudCapacidade.Maximum);
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var sala = _salaService.ReadById<Sala>(id)
                        ?? throw new Exception("Sala não encontrada!");
                    PreencheObjeto(sala);
                    _salaService.Update<Sala, Sala, SalaValidator>(sala);
                }
                else
                {
                    var sala = new Sala();
                    PreencheObjeto(sala);
                    _salaService.Create<Sala, Sala, SalaValidator>(sala);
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
                _salaService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _salas = _salaService.ReadAll<SalaViewModel>().ToList();
            dataGridViewConsulta.DataSource = _salas;

            if (dataGridViewConsulta.Columns["Numero"] is not null)
                dataGridViewConsulta.Columns["Numero"].HeaderText = "Número";
            if (dataGridViewConsulta.Columns["Capacidade"] is not null)
                dataGridViewConsulta.Columns["Capacidade"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var sala = _salaService.ReadById<Sala>(id);
            if (sala is not null)
                PreencheTela(sala);
        }
    }
}
