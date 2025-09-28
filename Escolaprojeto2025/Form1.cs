using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Escolaprojeto2025
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void cadastrarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CadastroAluno cadastroAluno = new CadastroAluno();
            cadastroAluno.Show();
        }

        private void consultarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ConsultarAluno consultarAluno = new ConsultarAluno();
            consultarAluno.Show();
        }

        private void alterarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AlterarALuno alterarALuno = new AlterarALuno();
            alterarALuno.Show();
        }

        private void excluirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExcluirAluno excluirAluno = new ExcluirAluno();
            excluirAluno.Show();
        }

        private void cadastrarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            CadastroProfessor cadastroProfessor = new CadastroProfessor();
            cadastroProfessor.Show();
        }

        private void consultarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ConsultarProfessor consultarProfessor = new ConsultarProfessor();
            consultarProfessor.Show();
        }

        private void alterarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AlterarProfessor alterarProfessor=new AlterarProfessor();
            alterarProfessor.Show();
        }

        private void excluirToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ExcluirProfessor excluirProfessor = new ExcluirProfessor();
            excluirProfessor.Show();
        }

        private void cadastrarToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            CadastroFunc cadastroFunc = new CadastroFunc();
            cadastroFunc.Show();
        }

        private void consultarToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            ConsultarFunc consultarFunc = new ConsultarFunc();
            consultarFunc.Show();
        }

        private void alterarToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            AlterarFunc alterarFunc = new AlterarFunc();   
            alterarFunc.Show();
        }

        private void excluirToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            ExcluirFunc excluirFunc = new ExcluirFunc();
            excluirFunc.Show();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void cToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ConsulTurmaAluno ConsulturmaAluno = new ConsulTurmaAluno();
            ConsulturmaAluno.Show();
        }

        private void cadastrarToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            CadTurmaAluno CadturmaAluno = new CadTurmaAluno();
            CadturmaAluno.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void alterarToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            AltTurmaAluno AltturmaALuno = new AltTurmaAluno();
            AltturmaALuno.Show();
        }

        private void excluirToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            excluirTurmaAluno excluirturmaAluno = new excluirTurmaAluno();
            excluirturmaAluno.Show();
        }

        private void cadastrarToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            CadTurmaProfessor cadTurmaProfessor = new CadTurmaProfessor();
            cadTurmaProfessor.Show();
        }

        private void consultarToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            ConsulTurmaProfessor consulTurmaProfessor = new ConsulTurmaProfessor();
            consulTurmaProfessor.Show();
        }

        private void alterarToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            AltTurmaProfessor altTurmaProfessor = new AltTurmaProfessor();
            altTurmaProfessor.Show();
        }

        private void excluirToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            ExcluirTurmaProfessor excluirTurmaProfessor = new ExcluirTurmaProfessor();
            excluirTurmaProfessor.Show();
        }

        private void cadastrarToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            CadTurma cadTurma = new CadTurma();
            cadTurma.Show();
        }

        private void consultarToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            ConsulTurma consulTurma = new ConsulTurma();
            consulTurma.Show();
        }

        private void alterarToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            AltTurma altTurma = new AltTurma();
            altTurma.Show();
        }

        private void excluirToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            ExcluirTurma excluirTurma = new ExcluirTurma();
            excluirTurma.Show();
        }

        private void cadastrarToolStripMenuItem3_Click_1(object sender, EventArgs e)
        {
            CadTurmaAluno cadastrarTurmaAluno = new CadTurmaAluno();
            cadastrarTurmaAluno.Show();
        }

        private void cadastrarToolStripMenuItem4_Click_1(object sender, EventArgs e)
        {
            CadTurmaProfessor cadturmaprofessor = new CadTurmaProfessor();
            cadturmaprofessor.Show();
        }
    }
}
