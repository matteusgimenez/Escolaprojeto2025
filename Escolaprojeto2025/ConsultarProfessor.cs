using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Windows.Forms;
using System.IO;
using iTextSharp.text.pdf;
using iTextSharp.text;

namespace Escolaprojeto2025
{
    public partial class ConsultarProfessor : Form
    {
        public ConsultarProfessor()
        {
            InitializeComponent();
            MySqlConnection conectar = new MySqlConnection("SERVER=localhost;DATABASE=escola;UID=root;PASSWORD=");
            conectar.Open();

            MySqlCommand consulta = new MySqlCommand();
            consulta.Connection = conectar;
            consulta.CommandText = "SELECT * FROM professor";
            


            dataGridView1.Rows.Clear();
            MySqlDataReader resultado = consulta.ExecuteReader();
            if (resultado.HasRows)
            {
                while (resultado.Read())
                {
                    dataGridView1.Rows.Add(
                        resultado["codProfessor"].ToString(), 
                        resultado["nome"].ToString(),
                        resultado["rg"].ToString(),
                        resultado["cpf"].ToString(),
                        resultado["endereco"].ToString(),
                        resultado["cidade"].ToString(),
                        resultado["email"].ToString(),
                        resultado["telefone"].ToString()
                    );
                }
            }
            else
            {
                MessageBox.Show("Dados não encontrados na Tabela!!!");
            }

            conectar.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MySqlConnection conectar = new MySqlConnection("SERVER=localhost;DATABASE=escola;UID=root;PASSWORD=");
            conectar.Open();



            MySqlCommand consulta = new MySqlCommand();
            consulta.Connection = conectar;
            consulta.CommandText = "SELECT * FROM professor WHERE " + comboBox1.Text + " LIKE '%" + textBox1.Text + "%';";
            dataGridView1.Rows.Clear();
            MySqlDataReader resultado = consulta.ExecuteReader();
            if (resultado.HasRows)
            {
                while (resultado.Read())
                {
                    dataGridView1.Rows.Add(
                        resultado["codProfessor"].ToString(),
                        resultado["nome"].ToString(),
                        resultado["rg"].ToString(),
                        resultado["cpf"].ToString(),
                        resultado["endereco"].ToString(),
                        resultado["cidade"].ToString(),
                        resultado["email"].ToString(),
                        resultado["telefone"].ToString()


                    );
                }
            }
            else
            {
                MessageBox.Show("Dados não encontrados na Tabela!!!");
            }

            conectar.Close();


        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ConsultarProfessor_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "CSV files (*.csv)|*.csv";
                saveFileDialog.Title = "Salvar dados dos professores";
                saveFileDialog.DefaultExt = "csv";
                saveFileDialog.FileName = "professor_exportados.csv";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (StreamWriter sw = new StreamWriter(saveFileDialog.FileName, false, Encoding.UTF8))
                        {
                            // Write header
                            string header = "codProfessor,nome,rg,cpf,endereço,cidade,email,telefone";
                            sw.WriteLine(header);

                            // Write data rows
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
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "PDF files (*.pdf)|*.pdf",
                Title = "Salvar dados dos professores",
                DefaultExt = "pdf",
                FileName = "professores_exportados.pdf"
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
