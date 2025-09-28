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
    public partial class AlterarProfessor : Form
    {
        public AlterarProfessor()
        {
            InitializeComponent();
        }

        private void AlterarALuno_Load(object sender, EventArgs e)
        {

        }

       
        

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(textBox8.Text))
                {
                    MessageBox.Show("Por favor, insira o código do professor!");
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
                            MessageBox.Show("Nenhum professor encontrado com este código!");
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

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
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
                            "UPDATE professor SET nome = @nome, rg = @rg, cpf = @cpf, endereco = @endereco, cidade = @cidade, email = @email, telefone = @telefone WHERE codProfessor = @codProfessor",
                            conectar);

                        comando.Parameters.AddWithValue("@codProfessor", textBox8.Text);
                        comando.Parameters.AddWithValue("@nome", textBox1.Text);
                        comando.Parameters.AddWithValue("@rg", textBox2.Text);
                        comando.Parameters.AddWithValue("@cpf", textBox3.Text);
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
        }
    }
}