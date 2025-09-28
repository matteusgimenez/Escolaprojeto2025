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
    public partial class AltTurmaAluno : Form
    {
        public AltTurmaAluno()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(textBox3.Text))
                {
                    MessageBox.Show("Por favor, insira o código de turma aluno!");
                    return;
                }

                using (MySqlConnection conectar = new MySqlConnection("SERVER=127.0.0.1;port=3306;DATABASE=escola;UID=root;PASSWORD="))
                {
                    conectar.Open();
                    MySqlCommand comando = new MySqlCommand(
                        "UPDATE turmaaluno SET codAluno = @codAluno, codTurma = @codTurma WHERE codigo = @codigo",
                        conectar);

                    comando.Parameters.AddWithValue("@codigo", textBox3.Text);
                    comando.Parameters.AddWithValue("@codAluno", textBox1.Text);
                    comando.Parameters.AddWithValue("@codTurma", textBox2.Text);

                    int rowsAffected = comando.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Dados da turmaaluno atualizados com sucesso!");
                        LimparCampos();
                    }
                    else
                    {
                        MessageBox.Show("Nenhuma turma encontrado com este código para atualizar!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao atualizar dados: {ex.Message}");
            }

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
    }
}
