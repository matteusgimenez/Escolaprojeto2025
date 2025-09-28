using iTextSharp.text;
using iTextSharp.text.pdf;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Escolaprojeto2025
{
    public partial class ConsulTurmaAluno : Form
    {
        public ConsulTurmaAluno()
        {
            InitializeComponent();
            MySqlConnection conectar = new MySqlConnection("SERVER=localhost;DATABASE=escola;UID=root;PASSWORD=");
            try
            {
                conectar.Open();
                MySqlCommand consulta = new MySqlCommand();
                consulta.Connection = conectar;
                consulta.CommandText = "SELECT * FROM turmaaluno";
                dataGridView1.Rows.Clear();
                MySqlDataReader resultado = consulta.ExecuteReader();
                if (resultado.HasRows)
                {
                    while (resultado.Read())
                    {
                        dataGridView1.Rows.Add(
                            resultado["codigo"].ToString(),
                            resultado["codAluno"].ToString(),
                            resultado["codTurma"].ToString()
                            
                            );
                          
                    }
                }
                else
                {
                    MessageBox.Show("Dados não encontrados na Tabela!!!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao conectar ao banco de dados: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conectar.Close();
            }
        }

        private void ConsulTurmaAluno_Load(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            MySqlConnection conectar = new MySqlConnection("SERVER=localhost;DATABASE=escola;UID=root;PASSWORD=");
            try
            {
                conectar.Open();
                MySqlCommand consulta = new MySqlCommand();
                consulta.Connection = conectar;
                consulta.CommandText = "SELECT * FROM turmaaluno WHERE " + comboBox1.Text + " LIKE @searchTerm";
                consulta.Parameters.AddWithValue("@searchTerm", "%" + textBox1.Text + "%");
                dataGridView1.Rows.Clear();
                MySqlDataReader resultado = consulta.ExecuteReader();
                if (resultado.HasRows)
                {
                    while (resultado.Read())
                    {
                        dataGridView1.Rows.Add(
                            resultado["codAluno"].ToString(),
                            resultado["codTurma"].ToString(),
                            resultado["codigo"].ToString()

                        );
                    }
                }
                else
                {
                    MessageBox.Show("Dados não encontrados na Tabela!!!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao realizar a consulta: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conectar.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "CSV files (*.csv)|*.csv";
            saveFileDialog.Title = "Salvar dados da turmaalunos";
            saveFileDialog.DefaultExt = "csv";
            saveFileDialog.FileName = "turmaaluno_exportados.csv";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(saveFileDialog.FileName, false, Encoding.UTF8))
                    {
                        // Escrever cabeçalho
                        string header = "codigo;codAluno;codTurma";
                        sw.WriteLine(header);
                        // Escrever linhas de dados
                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                string[] cells = new string[row.Cells.Count];
                                for (int i = 0; i < row.Cells.Count; i++)
                                {
                                    cells[i] = row.Cells[i].Value?.ToString().Replace(",", ";") ?? "";
                                }
                                sw.WriteLine(string.Join(";", cells));
                            }
                        }
                    }
                    MessageBox.Show("Dados exportados com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao exportar dados: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "PDF files (*.pdf)|*.pdf",
                Title = "Salvar dados da turmaaluno",
                DefaultExt = "pdf",
                FileName = "turmaaluno_exportados.pdf"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    Document document = new Document(PageSize.A4, 30, 30, 30, 30);
                    PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(saveFileDialog.FileName, FileMode.Create));
                    document.Open();

                    PdfPTable table = new PdfPTable(dataGridView1.Columns.Count);
                    table.WidthPercentage = 100;

                    foreach (DataGridViewColumn column in dataGridView1.Columns)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText));
                        cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                        table.AddCell(cell);
                    }

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                string cellValue = cell.Value?.ToString() ?? "";
                                table.AddCell(new PdfPCell(new Phrase(cellValue)));
                            }
                        }
                    }

                    document.Add(table);
                    document.Close();

                    MessageBox.Show("Arquivo PDF salvo com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao exportar dados para PDF: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }
}
