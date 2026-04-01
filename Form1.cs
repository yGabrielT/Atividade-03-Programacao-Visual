using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Atividade_03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnVerifica_Click(object sender, EventArgs e)
        {
            // Adquirir o dia digitado
            if (Int32.TryParse(txtDia.Text, out int diaInput))
            {
                switch (diaInput)
                {
                    case 1:
                        lblDiaSemana.Text = "Segunda-feira";
                        lblDiaUtil.Text = "Dia útil";
                        break;
                    case 2:
                        lblDiaSemana.Text = "Terça-feira";
                        lblDiaUtil.Text = "Dia útil";
                        break;
                    case 3:
                        lblDiaSemana.Text = "Quarta-feira";
                        lblDiaUtil.Text = "Dia útil";
                        break;
                    case 4:
                        lblDiaSemana.Text = "Quinta-feira";
                        lblDiaUtil.Text = "Dia útil";
                        break;
                    case 5:
                        lblDiaSemana.Text = "Sexta-feira";
                        lblDiaUtil.Text = "Dia útil";
                        break;
                    case 6:
                        lblDiaSemana.Text = "Sábado";
                        lblDiaUtil.Text = "Fim de semana";
                        break;
                    case 7:
                        lblDiaSemana.Text = "Domingo";
                        lblDiaUtil.Text = "Fim de semana";
                        break;
                    default:
                        lblDiaSemana.Text = "Dia inválido";
                        lblDiaUtil.Text = "";
                        break;
                }
            }
            else
            {
                lblDiaSemana.Text = "Valor inválido";
                lblDiaUtil.Text = "";
            }
            txtDia.Clear();
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
