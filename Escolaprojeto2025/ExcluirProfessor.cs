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
    public partial class ExcluirProfessor : Form
    {
        public ExcluirProfessor()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(textBox8.Text))
                {
                    MessageBox.Show("Por favor, insira o código do aluno!");
                    ClearFields();
                    return;
                }

                using (MySqlConnection conectar = new MySqlConnection("SERVER=127.0.0.1;port=3306;DATABASE=escola;UID=root;PASSWORD="))
                {
                    conectar.Open();
                    MySqlCommand consulta = new MySqlCommand("SELECT * FROM professor WHERE codProfessor = @codProfessor", conectar);
                    consulta.Parameters.AddWithValue("@codProfessor", textBox8.Text);

                    using (MySqlDataReader resultado = consulta.ExecuteReader())
                    {
                        if (resultado.Read())
                        {
                            textBox1.Text = resultado["nome"].ToString();
                            textBox2.Text = resultado["rg"].ToString();
                            textBox3.Text = resultado["cpf"].ToString();
                            textBox4.Text = resultado["endereco"].ToString();
                            textBox5.Text = resultado["cidade"].ToString();
                            textBox6.Text = resultado["email"].ToString();
                            textBox7.Text = resultado["telefone"].ToString();
                        }
                        else
                        {
                            MessageBox.Show("Nenhum aluno encontrado com este código!");
                            ClearFields();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao buscar dados: {ex.Message}");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string selectedId = textBox8.Text.Trim();

            if (string.IsNullOrEmpty(selectedId))
            {
                MessageBox.Show("Por favor, insira um ID para excluir!");
                return;
            }

            try
            {
                DialogResult result = MessageBox.Show(
                    $"Deseja realmente excluir o aluno com ID {selectedId}?",
                    "Confirmação de Exclusão",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    MySqlConnection conectar = new MySqlConnection("SERVER=127.0.0.1;port=3306;DATABASE=escola;UID=root;PASSWORD=");
                    conectar.Open();

                    MySqlCommand comando = new MySqlCommand();
                    comando.Connection = conectar;
                    comando.CommandText = "DELETE FROM professor WHERE codProfessor = @codProfessor";
                    comando.Parameters.AddWithValue("@codProfessor", selectedId);

                    int rowsAffected = comando.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Professor excluído com sucesso!");
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Nenhum aluno encontrado com o ID especificado!");
                    }

                    conectar.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao excluir aluno: " + ex.Message);
            }
        }
             private void ClearFields()
        {
            textBox8.Text = "";
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            textBox6.Text = "";
            textBox7.Text = "";
        }
    }
}

