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
    public partial class excluirTurmaAluno : Form
    {
        public excluirTurmaAluno()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(textBox3.Text))
                {
                    MessageBox.Show("Por favor, insira o código da turma!");
                    LimparCampos();
                    return;
                }

                using (MySqlConnection conectar = new MySqlConnection("SERVER=127.0.0.1;port=3306;DATABASE=escola;UID=root;PASSWORD="))
                {
                    conectar.Open();
                    MySqlCommand consulta = new MySqlCommand("SELECT * FROM turmaaluno WHERE codigo = @codigo", conectar);
                    consulta.Parameters.AddWithValue("@codigo", textBox3.Text);

                    using (MySqlDataReader resultado = consulta.ExecuteReader())
                    {
                        if (resultado.Read())
                        {
                            textBox1.Text = resultado["codAluno"].ToString();
                            textBox2.Text = resultado["codTurma"].ToString();


                        }
                        else
                        {
                            MessageBox.Show("Nenhuma turma encontrada com este código!");
                            LimparCampos();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao buscar dados: {ex.Message}");
            }
        }
        private void LimparCampos()
        {

            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string selectedId = textBox3.Text.Trim();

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
                    comando.CommandText = "DELETE FROM turmaaluno WHERE codigo = @codigo";
                    comando.Parameters.AddWithValue("@codigo", selectedId);

                    int rowsAffected = comando.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Turmaaluno excluída com sucesso!");
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Nenhum turmaaluno encontrado com o ID especificado!");
                    }

                    conectar.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao excluir turmaaluno: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();

        }
    }
}
    
