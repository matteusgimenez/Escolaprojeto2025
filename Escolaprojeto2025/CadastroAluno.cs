using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient; //Adiconar esse using
using System.Windows.Forms;

namespace Escolaprojeto2025
{
    public partial class CadastroAluno : Form
    {
        public CadastroAluno()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nome = textBox1.Text;
            string rg = textBox2.Text;
            string ra = textBox3.Text;
            string endereco = textBox4.Text;
            string cidade = textBox5.Text;
            string email = textBox6.Text;
            string telefone = textBox7.Text;

            MySqlConnection conexao = new MySqlConnection(); // E o objeto que cria a ligação entre as aplicações e o banco 

            conexao.ConnectionString = ("SERVER = localhost; DATABASE = escola;UID = root; PASSWORD = ;");
              //Ele mostra para a aplicação o endereço do banco de dados, indicar o caminho para o banco de dados     //se der errado o 127.0.0.1 coloque localhost
              conexao.Open();   //abrindo as porta entre a aplicações e o banco de dados
              

            string inserir = "INSERT INTO `aluno`( `nome`, `rg`, `ra`, `endereco`, `cidade`, `email`, `telefone`) VALUES ('"+nome+"','"+rg+"','"+ra+"','"+endereco+"','"+cidade+"','"+email+"','"+telefone+"')";
            //Criação da variavel string que excuta o banco de dados  e insere no banco, e adiconamos nela a criação de um texto

            MySqlCommand comandos = new MySqlCommand(inserir, conexao); //E responsavel por executar a string inserir no banco de dados, guardando a resposta
                 
            comandos.ExecuteNonQuery(); //Ele armazena o resulado apos a execução da conexão e retorna da consulta o resultado 

            conexao.Close(); //Fechando  

            MessageBox.Show("Aluno Cadastrado com Sucesso");

            textBox1.Clear();
            textBox2.Clear();   //Limpa os campos apos o envio
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();

        }
    }
}
