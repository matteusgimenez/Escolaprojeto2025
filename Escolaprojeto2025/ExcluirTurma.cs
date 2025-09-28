using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Escolaprojeto2025
{
    public partial class ExcluirTurma : Form
    {
        public ExcluirTurma()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string selectedId = textBox8.Text.Trim();

            if (string.IsNullOrEmpty(selectedId))
            {
                MessageBox.Show("Por favor, insira um codigo para excluir!");
                return;
            }

            try
            {
                DialogResult result = MessageBox.Show(
                    $"Deseja realmente excluir a turma com codigo {selectedId}?",
                    "Confirmação de Exclusão",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    MySqlConnection conectar = new MySqlConnection("SERVER=127.0.0.1;port=3306;DATABASE=escola;UID=root;PASSWORD=");
                    conectar.Open();

                    MySqlCommand comando = new MySqlCommand();
                    comando.Connection = conectar;
                    comando.CommandText = "DELETE FROM turma WHERE codTurma = @codTurma";
                    comando.Parameters.AddWithValue("@codTurma", selectedId);

                    int rowsAffected = comando.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Turma excluída com sucesso!");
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
                MessageBox.Show("Erro ao excluir turma: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(textBox8.Text))
                {
                    MessageBox.Show("Por favor, insira o código da turma!");
                    ClearFields();
                    return;
                }

                using (MySqlConnection conectar = new MySqlConnection("SERVER=127.0.0.1;port=3306;DATABASE=escola;UID=root;PASSWORD="))
                {
                    conectar.Open();
                    MySqlCommand consulta = new MySqlCommand("SELECT * FROM turma WHERE codTurma = @codTurma", conectar);
                    consulta.Parameters.AddWithValue("@codTurma", textBox8.Text);

                    using (MySqlDataReader resultado = consulta.ExecuteReader())
                    {
                        if (resultado.Read())
                        {
                            textBox1.Text = resultado["nome"].ToString();

                        }
                        else
                        {
                            MessageBox.Show("Nenhuma turma foi encontrada com este código!");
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

        private void ClearFields()
        {
            textBox8.Text = "";
            textBox1.Text = "";

        }

    } 
    
}
