using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows;

namespace GeneratorCode
{
    public partial class CodeItems : Window
    {
        private string codigo;
        private SqlConnection connection;

        public CodeItems(string codigo)
        {
            InitializeComponent();
            this.codigo = codigo;
            LoadConfiguration();
            LoadItems();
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

        private void LoadItems()
        {
            try
            {
                DataTable itemsTable = new DataTable();
                itemsTable.Columns.Add("Nome");
                itemsTable.Columns.Add("Cat");
                itemsTable.Columns.Add("Id");
                itemsTable.Columns.Add("Level");
                itemsTable.Columns.Add("Dura");
                itemsTable.Columns.Add("Skill");
                itemsTable.Columns.Add("Luck");
                itemsTable.Columns.Add("Opt");
                itemsTable.Columns.Add("Ex");
                itemsTable.Columns.Add("Exp");

                string query = @"
                    SELECT 
                        Nome, 
                        Section AS Cat, 
                        Id, 
                        Level, 
                        Durabilidade AS Dura, 
                        Skill, 
                        Luck, 
                        Opt, 
                        Excelente AS Ex, 
                        Dias AS Exp
                    FROM 
                        NPCPremio 
                    WHERE 
                        Codigo = @Codigo";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Codigo", codigo);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DataRow row = itemsTable.NewRow();
                            row["Nome"] = reader["Nome"];
                            row["Cat"] = reader["Cat"];
                            row["Id"] = reader["Id"];
                            row["Level"] = reader["Level"];
                            row["Dura"] = reader["Dura"];
                            row["Skill"] = reader["Skill"];
                            row["Luck"] = reader["Luck"];
                            row["Opt"] = reader["Opt"];
                            row["Ex"] = reader["Ex"];
                            row["Exp"] = reader["Exp"];
                            itemsTable.Rows.Add(row);
                        }
                    }
                }

                ItensDataGrid.ItemsSource = itemsTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar itens: {ex.Message}");
            }
        }
    }
}