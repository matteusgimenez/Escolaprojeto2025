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
    public partial class AltTurma : Form
    {
        public AltTurma()
        {
            InitializeComponent();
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
                            MessageBox.Show("Nenhuma turma encontrada com este código!");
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

        private void textBox8_TextChanged(object sender, EventArgs e)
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
                        "UPDATE turma SET nome = @nome  WHERE codTurma = @codTurma",
                        conectar);

                    comando.Parameters.AddWithValue("@codTurma", textBox8.Text);
                    comando.Parameters.AddWithValue("@nome", textBox1.Text);
                    
                    int rowsAffected = comando.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Dados da turma atualizados com sucesso!");
                        ClearFields();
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

        private void ClearFields()
        {
            textBox8.Text = "";
            textBox1.Text = "";
            
        }
    }
}
