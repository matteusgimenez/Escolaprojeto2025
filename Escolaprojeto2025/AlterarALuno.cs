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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Escolaprojeto2025
{
    public partial class AlterarALuno : Form
    {
        public AlterarALuno()
        {
            InitializeComponent();
        }

        private void AlterarALuno_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(textBox8.Text))
                {
                    MessageBox.Show("Por favor, insira o código do aluno!");
                    return;
                }

                using (MySqlConnection conectar = new MySqlConnection("SERVER=127.0.0.1;port=3306;DATABASE=escola;UID=root;PASSWORD="))
                {
                    conectar.Open();
                    MySqlCommand comando = new MySqlCommand(
                        "UPDATE aluno SET nome = @nome, rgAluno = @rgAluno, raAluno = @raAluno, endereco = @endereco, cidade = @cidade, email = @email, telefone = @telefone WHERE codAluno = @codAluno",
                        conectar);

                    comando.Parameters.AddWithValue("@codAluno", textBox8.Text);
                    comando.Parameters.AddWithValue("@nome", textBox1.Text);
                    comando.Parameters.AddWithValue("@rgAluno", textBox2.Text);
                    comando.Parameters.AddWithValue("@raAluno", textBox3.Text);
                    comando.Parameters.AddWithValue("@endereco", textBox4.Text);
                    comando.Parameters.AddWithValue("@cidade", textBox5.Text);
                    comando.Parameters.AddWithValue("@email", textBox6.Text);
                    comando.Parameters.AddWithValue("@telefone", textBox7.Text);

                    int rowsAffected = comando.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Dados do aluno atualizados com sucesso!");
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Nenhum aluno encontrado com este código para atualizar!");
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
                if (string.IsNullOrEmpty(textBox8.Text))
                {
                    MessageBox.Show("Por favor, insira o código do aluno!");
                    ClearFields();
                    return;
                }

                using (MySqlConnection conectar = new MySqlConnection("SERVER=127.0.0.1;port=3306;DATABASE=escola;UID=root;PASSWORD="))
                {
                    conectar.Open();
                    MySqlCommand consulta = new MySqlCommand("SELECT * FROM aluno WHERE codAluno = @codAluno", conectar);
                    consulta.Parameters.AddWithValue("@codAluno", textBox8.Text);

                    using (MySqlDataReader resultado = consulta.ExecuteReader())
                    {
                        if (resultado.Read())
                        {
                            textBox1.Text = resultado["nome"].ToString();
                            textBox2.Text = resultado["rgAluno"].ToString();
                            textBox3.Text = resultado["raAluno"].ToString();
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

