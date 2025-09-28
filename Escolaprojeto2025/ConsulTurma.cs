using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Escolaprojeto2025
{
    public partial class ConsulTurma : Form
    {
        public ConsulTurma()
        {
            InitializeComponent();
            MySqlConnection conectar = new MySqlConnection("SERVER=localhost;DATABASE=escola;UID=root;PASSWORD=");
            try
            {
                conectar.Open();
                MySqlCommand consulta = new MySqlCommand();
                consulta.Connection = conectar;
                consulta.CommandText = "SELECT * FROM turma";
                dataGridView1.Rows.Clear();
                MySqlDataReader resultado = consulta.ExecuteReader();
                if (resultado.HasRows)
                {
                    while (resultado.Read())
                    {
                        dataGridView1.Rows.Add(
                            resultado["codTurma"].ToString(),
                            resultado["nome"].ToString()
                            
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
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
                consulta.CommandText = "SELECT * FROM turma WHERE " + comboBox1.Text + " LIKE @searchTerm";
                consulta.Parameters.AddWithValue("@searchTerm", "%" + textBox1.Text + "%");
                dataGridView1.Rows.Clear();
                MySqlDataReader resultado = consulta.ExecuteReader();
                if (resultado.HasRows)
                {
                    while (resultado.Read())
                    {
                        dataGridView1.Rows.Add(
                            resultado["codTurma"].ToString(),
                            resultado["nome"].ToString()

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
    }
}
