using CinemaApp.Base;
using CinemaApp.Models;
using CinemaDomain;
using CinemaService.Base;
using CinemaService.Validators;

namespace CinemaApp.Cadastros
{
    public partial class CadastroIngresso : CadastroBase
    {
        private readonly IBaseService<Ingresso> _ingressoService;
        private readonly IBaseService<Sessao> _sessaoService;
        private List<IngressoViewModel> _ingressos = new();
        private List<Sessao> _sessoes = new();
        private List<IngressoItemViewModel> _itens = new();

        private sealed class SessaoComboItem
        {
            public int Id { get; set; }
            public string Descricao { get; set; } = string.Empty;
        }

        public CadastroIngresso(
            IBaseService<Ingresso> ingressoService,
            IBaseService<Sessao> sessaoService)
        {
            _ingressoService = ingressoService;
            _sessaoService = sessaoService;
            InitializeComponent();
            Text = "Venda de Ingresso";

            dtpDataCompra.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpDataCompra.Format = DateTimePickerFormat.Custom;
            dtpDataCompra.Value = DateTime.Now;

            CarregaComboSessoes();
            AtualizaGridItens();
        }

        private void CarregaComboSessoes()
        {
            _sessoes = _sessaoService.ReadAll<Sessao>(new[] { "Filme", "Filme.Genero", "Sala" }).ToList();
            var comboItens = _sessoes.Select(s => new SessaoComboItem
            {
                Id = s.Id,
                Descricao = $"{s.Filme?.Nome} - Sala {s.Sala?.Numero} ({s.Data:dd/MM/yyyy HH:mm}) - {s.Preco:C2}"
            }).ToList();

            cboSessao.DataSource = null;
            cboSessao.DisplayMember = nameof(SessaoComboItem.Descricao);
            cboSessao.ValueMember = nameof(SessaoComboItem.Id);
            cboSessao.DataSource = comboItens;
            cboSessao.SelectedIndex = -1;
            lblInfoSala.Text = "Selecione uma sessão para visualizar os limites da sala.";
        }

        private Sessao? ObterSessaoSelecionada()
        {
            if (cboSessao.SelectedValue is int sessaoId)
                return _sessoes.FirstOrDefault(s => s.Id == sessaoId);

            return null;
        }

        private void cboSessao_SelectedIndexChanged(object? sender, EventArgs e)
        {
            var sessao = ObterSessaoSelecionada();
            if (sessao?.Sala is null)
            {
                lblInfoSala.Text = "Selecione uma sessão para visualizar os limites da sala.";
                AtualizaGridItens();
                return;
            }

            nudFileira.Maximum = Math.Max(1, sessao.Sala.Fileiras);
            nudAssento.Maximum = Math.Max(1, sessao.Sala.Assentos);
            lblInfoSala.Text = $"Sala {sessao.Sala.Numero} | Fileiras: 1 a {sessao.Sala.Fileiras} | Assentos: 1 a {sessao.Sala.Assentos} | Preço: {sessao.Preco:C2}";

            foreach (var item in _itens)
            {
                item.Valor = item.MeiaEntrada ? sessao.Preco / 2m : sessao.Preco;
            }

            AtualizaGridItens();
        }

        private bool AssentoOcupadoNaSessao(int sessaoId, int fileira, int assento)
        {
            int? ingressoAtualId = IsEditMode && int.TryParse(txtId.Text, out var idAtual) ? idAtual : null;

            var ingressosSessao = _ingressoService.ReadAll<Ingresso>(new[] { "Sessao", "IngressoItens" })
                .Where(i => i.Sessao != null && i.Sessao.Id == sessaoId && (!ingressoAtualId.HasValue || i.Id != ingressoAtualId.Value));

            return ingressosSessao.Any(i => i.IngressoItens != null &&
                i.IngressoItens.Any(it => it.Fileira == fileira && it.Assento == assento));
        }

        private void btnAdicionarItem_Click(object? sender, EventArgs e)
        {
            var sessao = ObterSessaoSelecionada();
            if (sessao is null)
            {
                MessageBox.Show("Selecione uma sessão antes de adicionar assentos.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var fileira = (int)nudFileira.Value;
            var assento = (int)nudAssento.Value;
            var meiaEntrada = chkMeiaEntrada.Checked;

            if (_itens.Any(i => i.Fileira == fileira && i.Assento == assento))
            {
                MessageBox.Show($"O assento {assento} da fileira {fileira} já foi adicionado!", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (AssentoOcupadoNaSessao(sessao.Id, fileira, assento))
            {
                MessageBox.Show($"O assento {assento} da fileira {fileira} já está ocupado nesta sessão!", "Assento Ocupado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _itens.Add(new IngressoItemViewModel
            {
                Fileira = fileira,
                Assento = assento,
                MeiaEntrada = meiaEntrada,
                Valor = meiaEntrada ? sessao.Preco / 2m : sessao.Preco
            });

            AtualizaGridItens();
            chkMeiaEntrada.Checked = false;

            if (nudAssento.Value < nudAssento.Maximum)
                nudAssento.Value++;
        }

        private void btnRemoverItem_Click(object? sender, EventArgs e)
        {
            if (dgvItens.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um item para remover!", "Remover Item",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var index = dgvItens.SelectedRows[0].Index;
            if (index >= 0 && index < _itens.Count)
            {
                _itens.RemoveAt(index);
                AtualizaGridItens();
            }
        }

        private void AtualizaGridItens()
        {
            dgvItens.DataSource = null;
            dgvItens.DataSource = _itens.ToList();

            if (dgvItens.Columns["Id"] is not null)
                dgvItens.Columns["Id"].Visible = false;
            if (dgvItens.Columns["IngressoId"] is not null)
                dgvItens.Columns["IngressoId"].Visible = false;
            if (dgvItens.Columns["Fileira"] is not null)
                dgvItens.Columns["Fileira"].HeaderText = "Fileira";
            if (dgvItens.Columns["Assento"] is not null)
                dgvItens.Columns["Assento"].HeaderText = "Assento";
            if (dgvItens.Columns["MeiaEntrada"] is not null)
                dgvItens.Columns["MeiaEntrada"].HeaderText = "Meia-entrada";
            if (dgvItens.Columns["Valor"] is not null)
            {
                dgvItens.Columns["Valor"].HeaderText = "Valor";
                dgvItens.Columns["Valor"].DefaultCellStyle.Format = "C2";
                dgvItens.Columns["Valor"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

            txtValorTotal.Text = _itens.Sum(x => x.Valor).ToString("C2");
        }

        private void PreencheObjeto(Ingresso ingresso)
        {
            var sessao = cboSessao.SelectedValue is int sessaoId
                ? _sessaoService.ReadById<Sessao>(sessaoId, new[] { "Filme", "Sala" })
                : null;

            if (sessao is not null)
            {
                foreach (var item in _itens)
                {
                    if (AssentoOcupadoNaSessao(sessao.Id, item.Fileira, item.Assento))
                        throw new Exception($"O assento {item.Assento} da fileira {item.Fileira} já está ocupado nesta sessão!");
                }
            }

            ingresso.Documento = txtDocumento.Text.Trim();
            ingresso.DataCompra = dtpDataCompra.Value;
            ingresso.FormaPagamento = cboFormaPagamento.SelectedItem?.ToString() ?? string.Empty;
            ingresso.Sessao = sessao!;

            ingresso.IngressoItens ??= new List<IngressoItem>();
            ingresso.IngressoItens.Clear();

            decimal valorTotal = 0m;
            foreach (var item in _itens)
            {
                ingresso.IngressoItens.Add(new IngressoItem
                {
                    Ingresso = ingresso,
                    Fileira = item.Fileira,
                    Assento = item.Assento,
                    MeiaEntrada = item.MeiaEntrada
                });

                if (sessao is not null)
                    valorTotal += item.MeiaEntrada ? sessao.Preco / 2m : sessao.Preco;
            }

            ingresso.ValorTotal = valorTotal;
        }

        private void PreencheTela(Ingresso ingresso)
        {
            txtId.Text = ingresso.Id.ToString();
            txtDocumento.Text = ingresso.Documento;
            dtpDataCompra.Value = ingresso.DataCompra;
            cboFormaPagamento.SelectedItem = ingresso.FormaPagamento;

            if (ingresso.Sessao is not null)
                cboSessao.SelectedValue = ingresso.Sessao.Id;
            else
                cboSessao.SelectedIndex = -1;

            var precoSessao = ingresso.Sessao?.Preco ?? 0m;
            _itens = (ingresso.IngressoItens ?? new List<IngressoItem>())
                .Select(item => new IngressoItemViewModel
                {
                    Id = item.Id,
                    IngressoId = ingresso.Id,
                    Fileira = item.Fileira,
                    Assento = item.Assento,
                    MeiaEntrada = item.MeiaEntrada,
                    Valor = item.MeiaEntrada ? precoSessao / 2m : precoSessao
                }).ToList();

            AtualizaGridItens();
        }

        protected override void LimpaCampos()
        {
            base.LimpaCampos();
            _itens.Clear();
            AtualizaGridItens();
            dtpDataCompra.Value = DateTime.Now;
            nudFileira.Value = nudFileira.Minimum;
            nudAssento.Value = nudAssento.Minimum;
            lblInfoSala.Text = "Selecione uma sessão para visualizar os limites da sala.";
        }

        protected override void Novo()
        {
            CarregaComboSessoes();
            base.Novo();
        }

        protected override void Salvar()
        {
            try
            {
                if (IsEditMode)
                {
                    var id = Convert.ToInt32(txtId.Text);
                    var ingresso = _ingressoService.ReadById<Ingresso>(id, new[] { "Sessao", "Sessao.Filme", "Sessao.Sala", "IngressoItens" })
                        ?? throw new Exception("Ingresso não encontrado!");
                    PreencheObjeto(ingresso);
                    _ingressoService.Update<Ingresso, Ingresso, IngressoValidator>(ingresso);
                }
                else
                {
                    var ingresso = new Ingresso();
                    PreencheObjeto(ingresso);
                    _ingressoService.Create<Ingresso, Ingresso, IngressoValidator>(ingresso);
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
                _ingressoService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void CarregaGrid()
        {
            _ingressos = _ingressoService.ReadAll<IngressoViewModel>(
                new[] { "Sessao", "Sessao.Filme", "Sessao.Sala", "IngressoItens" }).ToList();
            dataGridViewConsulta.DataSource = _ingressos;

            if (dataGridViewConsulta.Columns["SessaoId"] is not null)
                dataGridViewConsulta.Columns["SessaoId"].Visible = false;
            if (dataGridViewConsulta.Columns["DataCompra"] is not null)
            {
                dataGridViewConsulta.Columns["DataCompra"].HeaderText = "Data Compra";
                dataGridViewConsulta.Columns["DataCompra"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dataGridViewConsulta.Columns["SessaoDescricao"] is not null)
            {
                dataGridViewConsulta.Columns["SessaoDescricao"].HeaderText = "Sessão";
                dataGridViewConsulta.Columns["SessaoDescricao"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            if (dataGridViewConsulta.Columns["QuantidadeItens"] is not null)
                dataGridViewConsulta.Columns["QuantidadeItens"].HeaderText = "Qtd. Assentos";
            if (dataGridViewConsulta.Columns["ValorTotal"] is not null)
            {
                dataGridViewConsulta.Columns["ValorTotal"].HeaderText = "Valor Total";
                dataGridViewConsulta.Columns["ValorTotal"].DefaultCellStyle.Format = "C2";
            }
            if (dataGridViewConsulta.Columns["FormaPagamento"] is not null)
                dataGridViewConsulta.Columns["FormaPagamento"].HeaderText = "Pagamento";
        }

        protected override void CarregarRegistro(DataGridViewRow row)
        {
            CarregaComboSessoes();
            var id = Convert.ToInt32(row.Cells["Id"].Value);
            var ingresso = _ingressoService.ReadById<Ingresso>(id, new[] { "Sessao", "Sessao.Filme", "Sessao.Sala", "IngressoItens" });
            if (ingresso is not null)
                PreencheTela(ingresso);
        }
    }
}
