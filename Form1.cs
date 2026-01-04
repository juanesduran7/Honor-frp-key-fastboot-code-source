using System;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiPrograma
{
    public partial class FormPrincipal : Form
    {
        private bool procesoEnEjecucion = false;
        private Process proceso;

        public FormPrincipal()
        {
            InitializeComponent();
        }

        private async void btnEjecutarComando_Click(object sender, EventArgs e)
        {
            if (procesoEnEjecucion)
            {
                MessageBox.Show("Ya hay un proceso en ejecución. Por favor espera a que termine.", "Proceso en curso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Obtener la ruta de la carpeta raíz de tu programa
            string rutaRaiz = Application.StartupPath;

            // Obtener la clave única ingresada por el usuario desde el TextBox
            string claveUnica = txtClaveUnica.Text.Trim(); // Asumiendo que el usuario ingresa la clave en txtClaveUnica

            // Verificar que se haya ingresado una clave única
            if (string.IsNullOrEmpty(claveUnica))
            {
                MessageBox.Show("Por favor ingresa una clave única.", "Clave Honor Key", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Construir el comando completo con la ruta del fastboot.exe y la clave única ingresada por el usuario
            string comando = $"\"{rutaRaiz}\\fastboot.exe\" oem frp-unlock {claveUnica}";

            try
            {
                // Configurar el proceso para ejecutar el comando
                ProcessStartInfo psi = new ProcessStartInfo("cmd", $"/c {comando}")
                {
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WindowStyle = ProcessWindowStyle.Hidden // Oculta la ventana de la consola
                };

                // StringBuilder para almacenar la salida del comando
                StringBuilder sbResultado = new StringBuilder();

                // Configurar el proceso y sus eventos
                proceso = new Process();
                proceso.StartInfo = psi;
                proceso.EnableRaisingEvents = true;
                proceso.OutputDataReceived += (s, args) =>
                {
                    if (!string.IsNullOrEmpty(args.Data))
                    {
                        // Mostrar la salida en tiempo real en el TextBox
                        txtResultado.Invoke((MethodInvoker)delegate
                        {
                            txtResultado.AppendText(args.Data + Environment.NewLine);
                        });
                    }
                };
                proceso.ErrorDataReceived += (s, args) =>
                {
                    if (!string.IsNullOrEmpty(args.Data))
                    {
                        // Mostrar los errores en tiempo real en el TextBox
                        txtResultado.Invoke((MethodInvoker)delegate
                        {
                            txtResultado.AppendText(args.Data + Environment.NewLine);
                        });
                    }
                };

                // Mostrar mensaje de inicio de proceso
                txtResultado.Invoke((MethodInvoker)delegate
                {
                    txtResultado.AppendText($"Iniciando proceso:" + Environment.NewLine);
                });

                // Marcar que el proceso está en ejecución
                procesoEnEjecucion = true;

                // Iniciar el proceso
                proceso.Start();
                proceso.BeginOutputReadLine();
                proceso.BeginErrorReadLine();

                // Esperar a que el proceso termine
                await proceso.WaitForExitAsync();

                // Mostrar mensaje de fin de proceso
                txtResultado.Invoke((MethodInvoker)delegate
                {
                    txtResultado.AppendText($"Proceso finalizado." + Environment.NewLine);
                });

                // Marcar que el proceso ha terminado
                procesoEnEjecucion = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al ejecutar el comando: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Marcar que el proceso ha terminado con error
                procesoEnEjecucion = false;
            }
        }

        // Clase de extensión para WaitForExit asincrónico
        public static class ProcessExtensions
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (procesoEnEjecucion)
            {
                MessageBox.Show("Ya hay un proceso en ejecución. Por favor espera a que termine.", "Proceso en curso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Obtener la ruta de la carpeta raíz de tu programa
            string rutaRaiz = Application.StartupPath;

            // Obtener la clave única ingresada por el usuario desde el TextBox
      
        

            // Construir el comando completo con la ruta del fastboot.exe y la clave única ingresada por el usuario
            string comando = $"\"{rutaRaiz}\\fastboot.exe\" reboot";

            try
            {
                // Configurar el proceso para ejecutar el comando
                ProcessStartInfo psi = new ProcessStartInfo("cmd", $"/c {comando}")
                {
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WindowStyle = ProcessWindowStyle.Hidden // Oculta la ventana de la consola
                };

                // StringBuilder para almacenar la salida del comando
                StringBuilder sbResultado = new StringBuilder();

                // Configurar el proceso y sus eventos
                proceso = new Process();
                proceso.StartInfo = psi;
                proceso.EnableRaisingEvents = true;
                proceso.OutputDataReceived += (s, args) =>
                {
                    if (!string.IsNullOrEmpty(args.Data))
                    {
                        // Mostrar la salida en tiempo real en el TextBox
                        txtResultado.Invoke((MethodInvoker)delegate
                        {
                            txtResultado.AppendText(args.Data + Environment.NewLine);
                        });
                    }
                };
                proceso.ErrorDataReceived += (s, args) =>
                {
                    if (!string.IsNullOrEmpty(args.Data))
                    {
                        // Mostrar los errores en tiempo real en el TextBox
                        txtResultado.Invoke((MethodInvoker)delegate
                        {
                            txtResultado.AppendText(args.Data + Environment.NewLine);
                        });
                    }
                };

                // Mostrar mensaje de inicio de proceso
                txtResultado.Invoke((MethodInvoker)delegate
                {
                    txtResultado.AppendText($"Iniciando proceso:" + Environment.NewLine);
                });

                // Marcar que el proceso está en ejecución
                procesoEnEjecucion = true;

                // Iniciar el proceso
                proceso.Start();
                proceso.BeginOutputReadLine();
                proceso.BeginErrorReadLine();

                // Esperar a que el proceso termine
           

                // Mostrar mensaje de fin de proceso
                txtResultado.Invoke((MethodInvoker)delegate
                {
                    txtResultado.AppendText($"Proceso finalizado." + Environment.NewLine);
                });

                // Marcar que el proceso ha terminado
                procesoEnEjecucion = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al ejecutar el comando: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Marcar que el proceso ha terminado con error
                procesoEnEjecucion = false;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // URL que quieres abrir
            string url = "https://api.whatsapp.com/send?phone=573169441188";

            try
            {
                // Abrir la URL en el navegador predeterminado
                Process.Start(url);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir la URL: {ex.Message}");
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // URL que quieres abrir
            string url = "https://api.whatsapp.com/send?phone=573169441188";

            try
            {
                // Abrir la URL en el navegador predeterminado
                Process.Start(url);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir la URL: {ex.Message}");
            }
        }
    }
    }

