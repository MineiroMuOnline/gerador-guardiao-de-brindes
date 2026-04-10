using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace GeneratorCode
{
    public partial class MainWindow : Window
    {
        private SqlConnection connection;
        private DataTable codigosDisponiveisTable;
        private string currentCodigo;

        public MainWindow()
        {
            InitializeComponent();
            LoadConfiguration();
            CheckEmulador();
            InitializeComboBoxes();
            LoadAccounts();
            btnAttLista.IsEnabled = false;
            CodigosDisponiveis.IsReadOnly = true;
            CodigosDisponiveis.CanUserAddRows = false;
            btnAttLista_Click(null, null);
            LockFields(true);
        }

        private void LoadConfiguration()
        {
            string filePath = "Data\\Conexao\\Conexao.ini";
            if (!File.Exists(filePath))
            {
                MessageBox.Show("Arquivo de configuração não localizado ou mal configurado, configure-o na janela de Conexão.");
                this.Close();
                return;
            }

            string[] lines = File.ReadAllLines(filePath);
            string ip = GetValue(lines, "IP");
            string port = GetValue(lines, "PortaSQL");
            string user = GetValue(lines, "UserSQL");
            string pass = GetValue(lines, "PassSQL");
            string db = GetValue(lines, "DB");
            string emulador = GetValue(lines, "Emulador");

            string connectionString = $"Server={ip},{port};Database={db};User Id={user};Password={pass};";
            connection = new SqlConnection(connectionString);

            try
            {
                connection.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao conectar ao banco de dados: {ex.Message}");
                this.Close();
            }

            if (emulador != "Rox/Ogocx")
            {
                MessageBox.Show("Esta função não está disponível para o seu emulador!");
                this.Loaded += (s, e) => this.Close();
            }
        }

        private void LoadAccounts()
        {
            try
            {
                using (SqlCommand command = new SqlCommand("SELECT memb___id FROM MEMB_INFO", connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        ContasComboBox.Items.Clear();
                        while (reader.Read())
                        {
                            ContasComboBox.Items.Add(reader["memb___id"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar contas: {ex.Message}");
            }
        }

        private string GetValue(string[] lines, string key)
        {
            foreach (string line in lines)
            {
                if (line.StartsWith(key))
                {
                    return line.Substring(key.Length + 1).Trim();
                }
            }
            return string.Empty;
        }

        private void CheckEmulador()
        {
        }

        private void InitializeComboBoxes()
        {
            // Mapeamento das categorias
            string[] categorias = new string[]
            {
                "Swords",
                "Axes",
                "Scepters",
                "Spears",
                "Bow/Crossbow",
                "Staffs",
                "Shields",
                "Helms",
                "Armors",
                "Pants",
                "Gloves",
                "Boots",
                "Wings",
                "Rings/Pets",
                "Jewels",
                "Skills"
            };

            // Adiciona as categorias ao ComboBox
            foreach (string categoria in categorias)
            {
                CategoriaComboBox.Items.Add(categoria);
            }

            // Preenche ItemLevelComboBox com valores de 0 a 15
            for (int i = 0; i <= 15; i++)
            {
                ItemLevelComboBox.Items.Add(i);
            }

            // Preenche IttemOptComboBox com valores de 0 a 7
            for (int i = 0; i <= 7; i++)
            {
                IttemOptComboBox.Items.Add(i);
            }

            // Preenche ItemExcComboBox com valores de 0 a 63
            for (int i = 0; i <= 63; i++)
            {
                ItemExcComboBox.Items.Add(i);
            }
        }

        private void LockFields(bool lockInitialFields)
        {
            if (lockInitialFields)
            {
                CategoriaComboBox.IsEnabled = false;
                ItemIdComboBox.IsEnabled = false;
                ItemLevelComboBox.IsEnabled = false;
                ItemDurComboBox.IsEnabled = false;
                SkillCheckBox.IsEnabled = false;
                LuckyCheckBox.IsEnabled = false;
                IttemOptComboBox.IsEnabled = false;
                ItemExcComboBox.IsEnabled = false;
                TimeTextBox.IsEnabled = false;
                NomeItemTextBox.IsEnabled = false;
                qtdeItemTextBox.IsEnabled = false;
                btnAdicionarItem.IsEnabled = false;
                btnFinalizarCodigo.IsEnabled = false;
            }
            else
            {
                ContasComboBox.IsEnabled = false;
                CodNomeTextBox.IsEnabled = false;
                CodigoValidTextBox.IsEnabled = false;
                btnGerarCodigo.IsEnabled = false;
                CategoriaComboBox.IsEnabled = true;
                ItemIdComboBox.IsEnabled = true;
                ItemLevelComboBox.IsEnabled = true;
                ItemDurComboBox.IsEnabled = true;
                SkillCheckBox.IsEnabled = true;
                LuckyCheckBox.IsEnabled = true;
                IttemOptComboBox.IsEnabled = true;
                ItemExcComboBox.IsEnabled = true;
                TimeTextBox.IsEnabled = true;
                NomeItemTextBox.IsEnabled = true;
                qtdeItemTextBox.IsEnabled = true;
                btnAdicionarItem.IsEnabled = true;
                btnFinalizarCodigo.IsEnabled = true;
            }
        }

        private void btnGerarCodigo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string nome = CodNomeTextBox.Text;
                if (!int.TryParse(CodigoValidTextBox.Text, out int validade) || validade < 1)
                {
                    MessageBox.Show("Validade deve ser um número válido.");
                    return;
                }

                currentCodigo = GenerateCode();
                DateTime dataInicio = DateTime.Now;
                DateTime dataFim = dataInicio.AddDays(validade);

                using (SqlCommand command = new SqlCommand("INSERT INTO NPCPremio_Codigos (AccountID, Codigo, NomePremio, DataInicio, DataFim) VALUES (@AccountID, @Codigo, @NomePremio, @DataInicio, @DataFim)", connection))
                {
                    command.Parameters.AddWithValue("@AccountID", ContasComboBox.SelectedItem ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Codigo", currentCodigo);
                    command.Parameters.AddWithValue("@NomePremio", nome);
                    command.Parameters.AddWithValue("@DataInicio", dataInicio);
                    command.Parameters.AddWithValue("@DataFim", dataFim);
                    command.ExecuteNonQuery();
                }

                MessageBox.Show("Código gerado com sucesso! Adicione os itens.");
                LockFields(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao gerar código: {ex.Message}");
            }
        }

        private void btnAdicionarItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string item = ItemIdComboBox.Text;
                string categoriaSelecionada = CategoriaComboBox.SelectedItem?.ToString();

                // Mapeamento das categorias para índices
                Dictionary<string, int> categoriaMap = new Dictionary<string, int>
                {
                    { "Swords", 0 },
                    { "Axes", 1 },
                    { "Scepters", 2 },
                    { "Spears", 3 },
                    { "Bow/Crossbow", 4 },
                    { "Staffs", 5 },
                    { "Shields", 6 },
                    { "Helms", 7 },
                    { "Armors", 8 },
                    { "Pants", 9 },
                    { "Gloves", 10 },
                    { "Boots", 11 },
                    { "Wings", 12 },
                    { "Rings/Pets", 13 },
                    { "Jewels", 14 },
                    { "Skills", 15 }
                };

                if (categoriaSelecionada == null || !categoriaMap.ContainsKey(categoriaSelecionada))
                {
                    MessageBox.Show("Selecione uma categoria válida.");
                    return;
                }

                int categoria = categoriaMap[categoriaSelecionada];
                int level = (int)ItemLevelComboBox.SelectedItem;
                string durabilidade = ItemDurComboBox.Text;
                bool skill = SkillCheckBox.IsChecked == true;
                bool luck = LuckyCheckBox.IsChecked == true;
                int opt = (int)IttemOptComboBox.SelectedItem;
                int excelente = (int)ItemExcComboBox.SelectedItem;
                string nomeItem = NomeItemTextBox.Text;
                if (!int.TryParse(qtdeItemTextBox.Text, out int quantidade) || quantidade < 1)
                {
                    MessageBox.Show("Quantidade deve ser um número válido.");
                    return;
                }

                for (int i = 0; i < quantidade; i++)
                {
                    using (SqlCommand command = new SqlCommand("INSERT INTO NPCPremio (IdPremio, Codigo, Section, Id, Level, Durabilidade, Skill, Luck, Opt, Excelente, Dias, Nome) VALUES (1, @Codigo, @Section, @Id, @Level, @Durabilidade, @Skill, @Luck, @Opt, @Excelente, @Dias, @Nome)", connection))
                    {
                        command.Parameters.AddWithValue("@Codigo", currentCodigo);
                        command.Parameters.AddWithValue("@Section", categoria);
                        command.Parameters.AddWithValue("@Id", item);
                        command.Parameters.AddWithValue("@Level", level);
                        command.Parameters.AddWithValue("@Durabilidade", durabilidade);
                        command.Parameters.AddWithValue("@Skill", skill ? 1 : 0);
                        command.Parameters.AddWithValue("@Luck", luck ? 1 : 0);
                        command.Parameters.AddWithValue("@Opt", opt);
                        command.Parameters.AddWithValue("@Excelente", excelente);
                        command.Parameters.AddWithValue("@Dias", TimeTextBox.Text);
                        command.Parameters.AddWithValue("@Nome", nomeItem);
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Item adicionado com sucesso!");
                btnAttLista_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao adicionar item: {ex.Message}");
            }
        }

        private void btnFinalizarCodigo_Click(object sender, RoutedEventArgs e)
        {
            LockFields(true);
            btnAttLista.IsEnabled = true;
            currentCodigo = null;
            MessageBox.Show("Código finalizado com sucesso!");
            btnAttLista_Click(sender, e);
        }

        private void btnVerItens_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string codigo)
            {
                CodeItems codeItemsWindow = new CodeItems(codigo);
                codeItemsWindow.ShowDialog();
            }
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
        }

        private string GenerateCode()
        {
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var stringChars = new char[16];
            var random = new Random();

            for (int i = 0; i < stringChars.Length; i++)
            {
                stringChars[i] = chars[random.Next(chars.Length)];
            }

            return new String(stringChars);
        }

        private void btnAttLista_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                codigosDisponiveisTable = new DataTable();
                codigosDisponiveisTable.Columns.Add("Conta");
                codigosDisponiveisTable.Columns.Add("Codigo");
                codigosDisponiveisTable.Columns.Add("Nome");
                codigosDisponiveisTable.Columns.Add("Validade");
                codigosDisponiveisTable.Columns.Add("QuantidadeItens");

                string query = @"
            SELECT 
                c.AccountID, 
                c.Codigo, 
                c.NomePremio AS Nome, 
                c.DataFim AS Validade,
                COUNT(p.Id) AS QuantidadeItens
            FROM 
                NPCPremio_Codigos c
            LEFT JOIN 
                NPCPremio p ON c.Codigo = p.Codigo
            GROUP BY 
                c.AccountID, c.Codigo, c.NomePremio, c.DataFim";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DataRow row = codigosDisponiveisTable.NewRow();
                        row["Conta"] = reader["AccountID"];
                        row["Codigo"] = reader["Codigo"];
                        row["Nome"] = reader["Nome"];
                        row["Validade"] = reader["Validade"];
                        row["QuantidadeItens"] = reader["QuantidadeItens"];
                        codigosDisponiveisTable.Rows.Add(row);
                    }
                }

                CodigosDisponiveis.ItemsSource = codigosDisponiveisTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao atualizar lista: {ex.Message}");
            }
        }

        private void btnDeleteCodigo_Click(object sender, RoutedEventArgs e)
        {
            if (CodigosDisponiveis.SelectedItem is DataRowView selectedRow)
            {
                try
                {
                    string codigo = selectedRow["Codigo"].ToString();
                    using (SqlCommand command = new SqlCommand("DELETE FROM NPCPremio_Codigos WHERE Codigo = @Codigo", connection))
                    {
                        command.Parameters.AddWithValue("@Codigo", codigo);
                        command.ExecuteNonQuery();
                    }

                    using (SqlCommand command = new SqlCommand("DELETE FROM NPCPremio WHERE Codigo = @Codigo", connection))
                    {
                        command.Parameters.AddWithValue("@Codigo", codigo);
                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("Código deletado com sucesso!");
                    btnAttLista_Click(null, null);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao deletar código: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Selecione um código para deletar.");
            }
        }
    }
}