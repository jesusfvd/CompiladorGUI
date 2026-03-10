using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Compilador.UI.Forms
{
    public partial class FrmCompilador : Form
    {
        private RichTextBox txtEditor;
        private Panel pnlLineNumbers;
        private bool isDarkTheme = false;

        public FrmCompilador()
        {
            InitializeComponent();
            InicializarEditor();
            AplicarTemaClaro();

            btnTema.Click += BtnTema_Click;
        }

        private void InicializarEditor()
        {
            pnlLineNumbers = new Panel
            {
                Dock = DockStyle.Left,
                Width = 50
            };
            pnlLineNumbers.Paint += PnlLineNumbers_Paint;

            txtEditor = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 11F),
                WordWrap = false,
                BorderStyle = BorderStyle.None,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };

            txtEditor.VScroll += (s, e) => pnlLineNumbers.Invalidate();
            txtEditor.TextChanged += (s, e) => pnlLineNumbers.Invalidate();
            txtEditor.Resize += (s, e) => pnlLineNumbers.Invalidate();

            splitEditor.Panel1.Controls.Add(txtEditor);
            splitEditor.Panel1.Controls.Add(pnlLineNumbers);
        }

        private void PnlLineNumbers_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(pnlLineNumbers.BackColor);
            int firstLine = txtEditor.GetLineFromCharIndex(txtEditor.GetCharIndexFromPosition(new Point(0, 0)));
            int lastLine = txtEditor.GetLineFromCharIndex(txtEditor.GetCharIndexFromPosition(new Point(0, txtEditor.Height)));
            int lineHeight = txtEditor.Font.Height;
            int y = 2;

            for (int i = firstLine; i <= lastLine + 1; i++)
            {
                string line = (i + 1).ToString();
                SizeF size = e.Graphics.MeasureString(line, txtEditor.Font);
                e.Graphics.DrawString(line, txtEditor.Font, Brushes.Gray, pnlLineNumbers.Width - size.Width - 5, y);
                y += lineHeight;
            }
        }

        private void BtnTema_Click(object sender, EventArgs e)
        {
            isDarkTheme = !isDarkTheme;
            if (isDarkTheme) AplicarTemaOscuro();
            else AplicarTemaClaro();
        }

        private void AplicarTemaClaro()
        {
            txtEditor.BackColor = Color.White;
            txtEditor.ForeColor = Color.Black;
            txtTokens.BackColor = Color.White;
            txtTokens.ForeColor = Color.Black;
            txtEstatus.BackColor = Color.White;
            txtEstatus.ForeColor = Color.Black;
            gridSimbolos.BackgroundColor = Color.White;
            gridSimbolos.DefaultCellStyle.BackColor = Color.White;
            gridSimbolos.DefaultCellStyle.ForeColor = Color.Black;
            pnlLineNumbers.BackColor = Color.FromArgb(245, 245, 245);
        }

        private void AplicarTemaOscuro()
        {
            txtEditor.BackColor = Color.FromArgb(30, 30, 30);
            txtEditor.ForeColor = Color.Gainsboro;
            txtTokens.BackColor = Color.FromArgb(30, 30, 30);
            txtTokens.ForeColor = Color.Gainsboro;
            txtEstatus.BackColor = Color.FromArgb(30, 30, 30);
            txtEstatus.ForeColor = Color.Gainsboro;
            gridSimbolos.BackgroundColor = Color.FromArgb(30, 30, 30);
            gridSimbolos.DefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            gridSimbolos.DefaultCellStyle.ForeColor = Color.Gainsboro;
            pnlLineNumbers.BackColor = Color.FromArgb(45, 45, 48);
        }

        private void btnNuevo_Click(object sender, EventArgs e) => limpiar();

        private void limpiar()
        {
            txtEditor.Clear();
            txtTokens.Clear();
            txtEstatus.Clear();
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialog1.Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    limpiar();
                    txtEditor.Text = File.ReadAllText(openFileDialog1.FileName);
                    txtEstatus.AppendText("Archivo abierto." + Environment.NewLine);
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                saveFileDialog1.Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(saveFileDialog1.FileName, txtEditor.Text);
                    txtEstatus.AppendText("Archivo guardado." + Environment.NewLine);
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnCompilar_Click(object sender, EventArgs e)
        {
            // 1. Limpiar los campos de salida
            txtTokens.Clear();
            txtEstatus.Clear();

            // 2. Validar que el cuadro no esté vacío
            if (string.IsNullOrWhiteSpace(txtFuente.Text))
            {
                MessageBox.Show("El cuadro de texto está vacío. Escribe algo para procesar.", "Aviso");
                return;
            }

            // 3. Mensaje de arranque
            txtEstatus.AppendText("Ha iniciado el léxico" + Environment.NewLine);

            try
            {
                // 4. Tomar el texto
                var fuente = CodigoFuente.DesdeTexto(txtFuente.Text);

                // 5. Arrancar el analizador
                AnalizadorLexico lexico = new AnalizadorLexico();
                ResultadoLexico resultado = lexico.Analizar(fuente);

                // 6. Mostrar los tokens (AQUÍ CORREGIMOS token.Valor por token.Lexema)
                foreach (var token in resultado.Tokens)
                {
                    txtTokens.AppendText($"Token: {token.Tipo} | Lexema: {token.Lexema} | Línea: {token.Linea}" + Environment.NewLine);
                }

                // 7. Mostrar los avisos
                foreach (var aviso in resultado.Avisos)
                {
                    txtEstatus.AppendText(aviso + Environment.NewLine);
                }

                // Mensaje final
                txtEstatus.AppendText($"Se procesaron {fuente.NumeroLineas} líneas correctamente." + Environment.NewLine);
            }
            catch (Exception ex)
            {
                txtEstatus.AppendText("Error: " + ex.Message + Environment.NewLine);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}