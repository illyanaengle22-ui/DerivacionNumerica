using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using NCalc;

namespace DerivacionNumerica
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            txtResultado.Enabled = false;
            txth.TextChanged += ValidarNumero;
            txtXo.TextChanged += ValidarNumero;
        }

        private bool NumeroValido(string texto)
        {
            return Regex.IsMatch(texto, @"^[0-9A-Za-z\.\-\+\*/\^\(\)\s]*$", RegexOptions.IgnoreCase);
        }
        private void ValidarNumero (object sender, EventArgs e)
        {
            TextBox txtbox = (TextBox)sender;
            if (!NumeroValido(txtbox.Text))
            {
                MessageBox.Show("Ingrese un valor valido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
               
            }
        }
        private string LeerFuncion(string fx)
        {
            if (string.IsNullOrWhiteSpace(fx)) return "";

            fx = fx.Replace(" ", "");

            fx = fx
           .Replace("sen", "Sin")
           .Replace("sin", "Sin")
           .Replace("cos", "Cos")
           .Replace("tan", "Tan")
           .Replace("ln", "ln")
           .Replace("sqrt", "Sqrt")
           .Replace("raiz", "Sqrt") 
           .Replace("√", "Sqrt")
           .Replace("exp", "Exp")
           .Replace("pi", Math.PI.ToString(System.Globalization.CultureInfo.InvariantCulture))
           .Replace("e", Math.E.ToString(System.Globalization.CultureInfo.InvariantCulture));

            fx = Regex.Replace(fx, @"\bln\s*\(\s*(?<arg>[^)]+)\s*\)", "Ln(${arg})");
            string piStr = Math.PI.ToString(System.Globalization.CultureInfo.InvariantCulture);
            // "pi" como palabra
            fx = Regex.Replace(fx, @"\bpi\b", piStr, RegexOptions.IgnoreCase);
            // "e" como palabra 

            fx = Regex.Replace(fx,
            @"(?<base>(?:\([^()]*\)|[0-9]*\.?[0-9]+|x))\s*\^\s*(?<exp>(?:\([^()]*\)|[0-9]*\.?[0-9]+|x))",
            "Pow(${base},${exp})");


            fx = Regex.Replace(fx, @"(?<left>(?:\d|x|\)))\s*(?=(Sin|Cos|Tan|Log|Exp|Sqrt)\b)", "${left}*");

            fx = Regex.Replace(fx, @"\b(Sin|Cos|Tan|Log|Exp|Sqrt)\s*(?=\w)", m =>
            {
                // esto deja las cosas que ya están con paréntesis; si viene Sinx -> Sin(x)
                return m.Value;
            }, RegexOptions.IgnoreCase);


                                                                                                      // (la línea anterior es opcional, sólo para claridad)


            fx = Regex.Replace(fx, @"(^|(?<=[+\-*/(]))-(x|\()", "$1(-1)*$2");
            fx = Regex.Replace(fx, @"(\d)(x)", "$1*$2");
            fx = Regex.Replace(fx, @"(x)\(", "$1*(");
            fx = Regex.Replace(fx, @"\)(\d|x)", ")*$1");



            fx = Regex.Replace(fx, @"x\^(\d+(\.\d+)?)", "Pow(x,$1)");
            fx = Regex.Replace(fx, @"\(([^)]+)\)\^(\d+(\.\d+)?)", "Pow(($1),$2)");

            return fx;
        }
        private double EvaluarExpresion(string expr)
        {
            expr = LeerFuncion(expr);
            Expression e = new Expression(expr);
            return Convert.ToDouble(e.Evaluate());
        }
        private double Evaluar(string fx, double x)
        {
            Expression e = new Expression(fx);
            e.Parameters["x"] = x;
            object result = e.Evaluate();
            return Convert.ToDouble(result);
        }

        private double Progresiva(string fx, double xo, double h)
        {
            double SumaXoH = Evaluar(fx,(xo + h));
            double Fxo = Evaluar(fx,xo);
            double FDxo = (SumaXoH-Fxo)/h;
            return FDxo;
        }
        private double Central(string fx, double xo, double h)
        {
            double SumaXoH = Evaluar(fx, (xo + h));
            double RestaXoH = Evaluar(fx, (xo - h));
            double FDxo = (SumaXoH - RestaXoH) / (2*h);
            return FDxo;
        }

        private double Richardson(string fx, double xo, double h)
        {
            double Dh = (Evaluar(fx, (xo + h)) - Evaluar(fx, (xo - h))) / (2 * h);

            double Dh2 = (Evaluar(fx, (xo + h / 2)) - Evaluar(fx, (xo - h / 2))) / (h);

            double DR = (4 * Dh2 - Dh) / 3;
            return DR;
        }
     

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtFuncion.Clear();
            txth.Clear();
            txtXo.Clear();
            txtResultado.Clear();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (!(rdProgresiva.Checked || rdCentral.Checked || rdRichardson.Checked))
            {
                MessageBox.Show("Por favor, seleccione un método de derivación numérica.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
                {
                    if (string.IsNullOrWhiteSpace(txtFuncion.Text) ||
                        string.IsNullOrWhiteSpace(txtXo.Text) ||
                        string.IsNullOrWhiteSpace(txth.Text))
                    {
                        MessageBox.Show("Por favor, completa todos los campos antes de calcular.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    double xo;
                    if (!double.TryParse(txtXo.Text, out xo))
                    {
                        // Si no es numérico, intenta evaluar expresiones tipo "pi/2"
                        try
                        {
                            xo = EvaluarExpresion(txtXo.Text);
                        }
                        catch
                        {
                            MessageBox.Show("El valor de Xo no es válido. Ejemplo: 4, pi/2, sqrt(2).",
                                            "Error en Xo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    double h;
                    try
                    {
                        h = EvaluarExpresion(txth.Text);
                    }
                    catch
                    {
                        MessageBox.Show("El valor de h no es válido. Ejemplo: 0.1/pi, sqrt(2)/10.",
                                        "Error en h", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }


                
                    string fxog = txtFuncion.Text;

                    string fx = LeerFuncion(fxog);
                if (MessageBox.Show($"¿Los datos son correctos?"+$"\nf(x): {fxog}"+$"\nxo: {xo}"+$"\nh: {h}", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes)
                        return;

                    if (string.IsNullOrEmpty(fx))
                    {
                        MessageBox.Show("La función ingresada no es válida. Verifica la ecuación.", "Error en función", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    else
                    {
                        double R = 0;
                        if(rdProgresiva.Checked)
                        {
                            R = Progresiva(fx, xo, h);
                        }
                        else if (rdCentral.Checked)
                        {
                            R = Central(fx, xo, h);
                        }
                        else if (rdRichardson.Checked)
                        {

                             R = Richardson(fx, xo, h);
                        }
                        txtResultado.Text = R.ToString("G6");
                        MessageBox.Show($"Resultado: {R:G6}", "Derivada numérica", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error general", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            
        }
        
    }
}
