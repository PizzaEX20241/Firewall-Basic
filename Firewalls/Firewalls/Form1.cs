using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using System.Security.Principal;
using System.Runtime.InteropServices;
namespace Firewalls
{
    public partial class Firewall : Form
    {
        // Importaciones para diseño redondeado y movimiento
        [DllImport("Gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private static extern void ReleaseCapture();

        [DllImport("user32.DLL")]
        private static extern void SendMessage(IntPtr hwnd, int wMsg, int wParam, int lParam);


        // Variables para las alertas
        private System.Windows.Forms.Timer alertTimer;
        private Queue<string> alertQueue;
        private bool isShowingAlert = false;

        private string address;
        private List<string> defItems;
        private int maxLength = int.MaxValue;
        private IContainer componentss;
        private TextBox txtAdd;
        private Button btnStart;
        private Button btnUnblock;
        private TextBox txtOut;
        private Button btnOpen;
        private Label label1;
        private TabPage Information;
        private TabPage Block;
        private TabControl tabControl1;
        private ImageList imageList1;
        private RichTextBox richTextBox1;
        private Label label3;
        private Label label2;
        private LinkLabel linkLabel1;
        private ToolTip toolTip1;
        private CheckBox bxCheckSub;
        private CheckBox bxBlockExtra;
        private LinkLabel linkLabel2;
        private TabPage EFT_Selection;
        private PrintDialog printDialog1;
        private Button btnAddItem;
        private ContextMenuStrip cmItemSelect;
        private ToolStripMenuItem addNewFileTypeToolStripMenuItem;
        private ToolStripMenuItem removeToolStripMenuItem;
        private ContextMenuStrip cmMenuSelect;
        private ToolStripMenuItem addNewFileTypeToolStripMenuItem1;
        public CheckedListBox checkedListBox1;
        private Button btnReset;
        private Button btnToggleAll;
        private Button btnClear;
        private GroupBox groupBox1;
        private Label label4;
        private ToolStripMenuItem renameToolStripMenuItem;
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(base.Handle, 274, 61458, 0);
        }
        private void control_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(base.Handle, 274, 61458, 0);
        }
        // SISTEMA DE ALERTAS INTEGRADO
        // SISTEMA DE ALERTAS INTEGRADO
        private void AlertTimer_Tick(object sender, EventArgs e)
        {
            if (alertQueue.Count > 0 && !isShowingAlert)
            {
                string nextAlert = alertQueue.Dequeue();
                ShowAlertInternal(nextAlert);
            }
            else if (alertQueue.Count == 0)
            {
                alertTimer.Stop();
            }
        }

        private void ShowAlertInternal(string msg)
        {
            isShowingAlert = true;

            // Crear formulario de alerta personalizado
            Form alertForm = new Form()
            {
                FormBorderStyle = FormBorderStyle.None,
                Size = new Size(400, 100),
                StartPosition = FormStartPosition.Manual,
                Location = new Point(Screen.PrimaryScreen.WorkingArea.Right - 420,
                                   Screen.PrimaryScreen.WorkingArea.Bottom - (120 * (GetAlertCount() + 1))),
                TopMost = true,
                BackColor = Color.FromArgb(128, 255, 128),
                ShowInTaskbar = false
            };

            // Aplicar bordes redondeados a la alerta
            alertForm.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, alertForm.Width, alertForm.Height, 30, 30));

            Label messageLabel = new Label()
            {
                Text = msg,
                Font = new Font("Microsoft Sans Serif", 10, FontStyle.Bold),
                ForeColor = Color.Black,
                Location = new Point(10, 10),
                Size = new Size(350, 60),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Button closeButton = new Button()
            {
                Text = "X",
                Font = new Font("Microsoft Sans Serif", 8, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Red,
                Location = new Point(370, 5),
                Size = new Size(25, 25),
                FlatStyle = FlatStyle.Flat
            };
            closeButton.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, closeButton.Width, closeButton.Height, 12, 12));
            closeButton.Click += (s, e) => { alertForm.Close(); };

            alertForm.Controls.Add(messageLabel);
            alertForm.Controls.Add(closeButton);

            // Mostrar la alerta
            alertForm.Show();

            // Cerrar automáticamente después de 5 segundos
            System.Windows.Forms.Timer closeTimer = new System.Windows.Forms.Timer();
            closeTimer.Interval = 5000;
            closeTimer.Tick += (s, e) =>
            {
                alertForm.Close();
                closeTimer.Dispose();
                isShowingAlert = false;
            };
            closeTimer.Start();

            alertForm.FormClosed += (s, e) =>
            {
                isShowingAlert = false;
                closeTimer.Dispose();
            };
        }

        private int GetAlertCount()
        {
            return Application.OpenForms.Cast<Form>()
                .Count(f => f.FormBorderStyle == FormBorderStyle.None &&
                           f.BackColor == Color.FromArgb(128, 255, 128) &&
                           f.TopMost);
        }

        public void Alert(string msg)
        {
            alertQueue.Enqueue(msg);

            if (!alertTimer.Enabled)
            {
                alertTimer.Start();
            }
        }

        // Método para enviar alertas secuenciales de archivos EXE
        private void SendExeAlerts(string[] exeFiles, string actionType)
        {
            foreach (string exeFile in exeFiles)
            {
                string fileName = Path.GetFileName(exeFile);
                string alertMessage = $"Archivo {actionType}: {fileName}";
                Alert(alertMessage);
            }
        }
        public Firewall()
        {
            // Verificar permisos de administrador
            if (!IsAdministrator())
            {
                MessageBox.Show("Esta aplicación requiere permisos de administrador para funcionar correctamente.", "Permisos Requeridos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // Inicializar sistema de alertas
            alertQueue = new Queue<string>();
            alertTimer = new System.Windows.Forms.Timer();
            alertTimer.Interval = 15000; // 15 segundos
            alertTimer.Tick += AlertTimer_Tick;
            Initializecomponentss();
            defItems = checkedListBox1.Items.Cast<string>().ToList();
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                checkedListBox1.SetItemChecked(i, value: true);
            }
            this.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, this.Width, this.Height, 20, 20));
            this.btnStart.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, this.btnStart.Width, this.btnStart.Height, 20, 20));
        }

        // Método para verificar si la aplicación se ejecuta como administrador
        private bool IsAdministrator()
        {
            WindowsIdentity identity = WindowsIdentity.GetCurrent();
            WindowsPrincipal principal = new WindowsPrincipal(identity);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }

        private void checkForDuplicates()
        {
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                for (int j = 0; j < checkedListBox1.Items.Count; j++)
                {
                    if (checkedListBox1.GetItemText(checkedListBox1.Items[i]) == checkedListBox1.GetItemText(checkedListBox1.Items[j]) && i != j)
                    {
                        checkedListBox1.Items.RemoveAt(j);
                    }
                }
            }
        }

        public void ftDialogShow()
        {
            using (FileTypeDialog fileTypeDialog = new FileTypeDialog())
            {
                DialogResult num = fileTypeDialog.ShowDialog();
                fileTypeDialog.textBox1.Focus();
                if (num == DialogResult.OK)
                {
                    checkedListBox1.Items.Add(fileTypeDialog.textBox1.Text, isChecked: true);
                }
            }
            checkForDuplicates();
        }

        private void AppendText(string text)
        {
            if (!string.IsNullOrEmpty(text))
            {
                text = text.Replace("?", Environment.NewLine + Environment.NewLine);
                Thread.Sleep(100);
                txtOut.AppendText(text);
                if (txtOut.Text.Length > maxLength)
                {
                    txtOut.Text = txtOut.Text.Substring(txtOut.Text.Length - maxLength);
                }
            }
        }

        private void ExecuteCommand(string command)
        {
            Process process = Process.Start(new ProcessStartInfo("cmd.exe", "/c echo off & " + command)
            {
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardError = true,
                RedirectStandardOutput = true
            });
            while (!process.HasExited)
            {
                AppendText(process.StandardOutput.ReadLine());
            }
            string text = process.StandardError.ReadToEnd();
            int exitCode = process.ExitCode;
            if (!string.IsNullOrEmpty(text))
            {
                AppendText("error>>" + text);
                AppendText("ExitCode: " + exitCode + ":ExecuteCommand");
            }
        }

        private void ExecuteUnblockCommand(string command)
        {
            Process process = Process.Start(new ProcessStartInfo("cmd.exe", "/c echo off & " + command)
            {
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardError = true,
                RedirectStandardOutput = true
            });
            while (!process.HasExited)
            {
                AppendText(process.StandardOutput.ReadLine());
            }
            string text = process.StandardError.ReadToEnd();
            int exitCode = process.ExitCode;
            if (!string.IsNullOrEmpty(text))
            {
                AppendText("error>>" + text);
                AppendText("ExitCode: " + exitCode + ":ExecuteUnblockCommand");
            }
        }

        private bool validate()
        {
            if (Directory.Exists(txtAdd.Text))
            {
                return true;
            }
            MessageBox.Show("\"" + txtAdd.Text + "\"\n is not a valid directory.", "Invalid Directory", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            return false;
        }

        private string[] CheckSub()
        {
            try
            {
                List<string> list = Directory.GetDirectories(address, "*", SearchOption.AllDirectories).ToList();
                list.Add(address);
                return list.ToArray();
            }
            catch (Exception ex)
            {
                AppendText("\nException : " + ex.Message);
                AppendText("\tNo rules have been added...");
                return null;
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            address = txtAdd.Text;
            label1.Visible = false;
            txtOut.Clear();
            if (!validate() || MessageBox.Show("Are you sure you want to block all incoming and outgoing connections of every executable in:\n\n\"" + txtAdd.Text + "\" ?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) != DialogResult.Yes)
            {
                return;
            }
            btnStart.Enabled = false;
            if (bxCheckSub.Checked)
            {
                string[] array = CheckSub();
                if (array != null)
                {
                    if (bxBlockExtra.Checked)
                    {
                        List<string> list = new List<string>();
                        foreach (object checkedItem in checkedListBox1.CheckedItems)
                        {
                            list.Add(checkedItem.ToString());
                        }
                        string text = string.Empty;
                        foreach (string item in list)
                        {
                            text = text + item + ", ";
                        }
                        text = text.Substring(0, text.Length - 2);
                        string[] array2 = array;
                        foreach (string text2 in array2)
                        {
                            ExecuteCommand("for %T in (" + text + ") do (for %G in (\"" + text2 + "\\*.%T\") do ( >NUL netsh advfirewall firewall add rule name = \"Blocked %G\" dir =in action = block program = \"%G\" enable = yes profile = any & >NUL netsh advfirewall firewall add rule name = \"Blocked %G\" dir =out action = block program = \"%G\" enable = yes profile = any & echo Blocked \"%G\" successfully...? & echo.))");
                        }
                        label1.Text = "Success! Be sure to check the new rules made in Windows Firewall.";
                        label1.Visible = true;
                    }
                    else
                    {
                        string[] array2 = array;
                        foreach (string text3 in array2)
                        {
                            ExecuteCommand("for %G in (\"" + text3 + "\\*.exe\") do ( >NUL netsh advfirewall firewall add rule name = \"Blocked %G\" dir =in action = block program = \"%G\" enable = yes profile = any & >NUL netsh advfirewall firewall add rule name = \"Blocked %G\" dir =out action = block program = \"%G\" enable = yes profile = any & echo Blocked \"%G\" successfully...? & echo.)");
                        }
                        label1.Text = "Success! Be sure to check the new rules made in Windows Firewall.";
                        label1.Visible = true;
                    }
                }
            }
            else if (bxBlockExtra.Checked)
            {
                List<string> list2 = new List<string>();
                foreach (object checkedItem2 in checkedListBox1.CheckedItems)
                {
                    list2.Add(checkedItem2.ToString());
                }
                string text4 = string.Empty;
                foreach (string item2 in list2)
                {
                    text4 = text4 + item2 + ", ";
                }
                text4 = text4.Substring(0, text4.Length - 2);
                ExecuteCommand("for %T in (" + text4 + ") do (for %G in (\"" + address + "\\*.%T\") do ( >NUL netsh advfirewall firewall add rule name = \"Blocked %G\" dir =in action = block program = \"%G\" enable = yes profile = any & >NUL netsh advfirewall firewall add rule name = \"Blocked %G\" dir =out action = block program = \"%G\" enable = yes profile = any & echo Blocked \"%G\" successfully...? & echo. ))");
                label1.Text = "Success! Be sure to check the new rules made in Windows Firewall.";
                label1.Visible = true;
            }
            else
            {
                ExecuteCommand("for %G in (\"" + address + "\\*.exe\") do ( >NUL netsh advfirewall firewall add rule name = \"Blocked %G\" dir =in action = block program = \"%G\" enable = yes profile = any & >NUL netsh advfirewall firewall add rule name = \"Blocked %G\" dir =out action = block program = \"%G\" enable = yes profile = any & echo Blocked \"%G\" successfully...? & echo.)");
                label1.Text = "Success! Be sure to check the new rules made in Windows Firewall.";
                label1.Visible = true;
            }
            // Obtener archivos EXE para las alertas
            List<string> allExeFiles = new List<string>();
            // Enviar alertas para archivos EXE
            if (allExeFiles.Count > 0)
            {
                SendExeAlerts(allExeFiles.ToArray(), "BLOQUEADO");
            }
            btnStart.Enabled = true;
        }

        private void btnUnblock_Click(object sender, EventArgs e)
        {
            address = txtAdd.Text;
            label1.Visible = false;
            txtOut.Clear();

            if (!validate() || MessageBox.Show("Are you sure you want to UNBLOCK all previously blocked connections in:\n\n\"" + txtAdd.Text + "\" ?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) != DialogResult.Yes)
            {
                return;
            }

            btnUnblock.Enabled = false;

            if (bxCheckSub.Checked)
            {
                string[] array = CheckSub();
                if (array != null)
                {
                    if (bxBlockExtra.Checked)
                    {
                        List<string> list = new List<string>();
                        foreach (object checkedItem in checkedListBox1.CheckedItems)
                        {
                            list.Add(checkedItem.ToString());
                        }
                        string text = string.Empty;
                        foreach (string item in list)
                        {
                            text = text + item + ", ";
                        }
                        text = text.Substring(0, text.Length - 2);
                        string[] array2 = array;
                        foreach (string text2 in array2)
                        {
                            ExecuteUnblockCommand("for %T in (" + text + ") do (for %G in (\"" + text2 + "\\*.%T\") do ( >NUL netsh advfirewall firewall delete rule name = \"Blocked %G\" & echo Unblocked \"%G\" successfully...? & echo.))");
                        }
                        label1.Text = "Success! Rules have been removed from Windows Firewall.";
                        label1.Visible = true;
                    }
                    else
                    {
                        string[] array2 = array;
                        foreach (string text3 in array2)
                        {
                            ExecuteUnblockCommand("for %G in (\"" + text3 + "\\*.exe\") do ( >NUL netsh advfirewall firewall delete rule name = \"Blocked %G\" & echo Unblocked \"%G\" successfully...? & echo.)");
                        }
                        label1.Text = "Success! Rules have been removed from Windows Firewall.";
                        label1.Visible = true;
                    }
                }
            }
            else if (bxBlockExtra.Checked)
            {
                List<string> list2 = new List<string>();
                foreach (object checkedItem2 in checkedListBox1.CheckedItems)
                {
                    list2.Add(checkedItem2.ToString());
                }
                string text4 = string.Empty;
                foreach (string item2 in list2)
                {
                    text4 = text4 + item2 + ", ";
                }
                text4 = text4.Substring(0, text4.Length - 2);
                ExecuteUnblockCommand("for %T in (" + text4 + ") do (for %G in (\"" + address + "\\*.%T\") do ( >NUL netsh advfirewall firewall delete rule name = \"Blocked %G\" & echo Unblocked \"%G\" successfully...? & echo. ))");
                label1.Text = "Success! Rules have been removed from Windows Firewall.";
                label1.Visible = true;
            }
            else
            {
                ExecuteUnblockCommand("for %G in (\"" + address + "\\*.exe\") do ( >NUL netsh advfirewall firewall delete rule name = \"Blocked %G\" & echo Unblocked \"%G\" successfully...? & echo.)");
                label1.Text = "Success! Rules have been removed from Windows Firewall.";
                label1.Visible = true;
            }
            // Obtener archivos EXE para las alertas
            List<string> allExeFiles = new List<string>();
            if (allExeFiles.Count > 0)
            {
                SendExeAlerts(allExeFiles.ToArray(), "DESBLOQUEADO");
            }
            btnUnblock.Enabled = true;
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            label1.Visible = false;
            FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                txtAdd.Text = folderBrowserDialog.SelectedPath;
            }
        }

        private void txtAdd_TextChanged(object sender, EventArgs e)
        {
            label1.Visible = false;
        }

        private void richTextBox1_LinkClicked(object sender, LinkClickedEventArgs e)
        {
            Process.Start(e.LinkText);
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("mailto:yunnggoose@gmail.com");
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("WF.msc");
        }

        private void checkedListBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                int num = checkedListBox1.IndexFromPoint(e.Location);
                if (num != -1)
                {
                    checkedListBox1.SelectedIndex = num;
                    cmItemSelect.Show(Cursor.Position);
                    cmItemSelect.Visible = true;
                }
                else
                {
                    cmMenuSelect.Show(Cursor.Position);
                    cmMenuSelect.Visible = true;
                }
            }
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            ftDialogShow();
        }

        private void addNewFileTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ftDialogShow();
        }

        private void addNewFileTypeToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ftDialogShow();
        }

        private void removeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            checkedListBox1.Items.Remove(checkedListBox1.SelectedItem);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            checkedListBox1.Items.Clear();
            foreach (string defItem in defItems)
            {
                checkedListBox1.Items.Add(defItem);
            }
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                checkedListBox1.SetItemChecked(i, value: true);
            }
        }

        private void btnToggleAll_Click(object sender, EventArgs e)
        {
            bool flag = false;
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                if (checkedListBox1.GetItemChecked(i))
                {
                    flag = !flag;
                    break;
                }
            }
            if (flag)
            {
                for (int j = 0; j < checkedListBox1.Items.Count; j++)
                {
                    checkedListBox1.SetItemChecked(j, value: false);
                }
            }
            else
            {
                for (int k = 0; k < checkedListBox1.Items.Count; k++)
                {
                    checkedListBox1.SetItemChecked(k, value: true);
                }
            }
        }

        private void checkedListBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode != Keys.Delete && e.KeyCode != Keys.Back) || checkedListBox1.SelectedItem == null)
            {
                return;
            }
            int num = checkedListBox1.Items.IndexOf(checkedListBox1.SelectedItem);
            checkedListBox1.Items.Remove(checkedListBox1.SelectedItem);
            while (num >= 0)
            {
                try
                {
                    checkedListBox1.SelectedIndex = num;
                    break;
                }
                catch
                {
                    num--;
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            checkedListBox1.Items.Clear();
        }

        private void renameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int selectedIndex = checkedListBox1.SelectedIndex;
            using (FileTypeDialog fileTypeDialog = new FileTypeDialog())
            {
                fileTypeDialog.textBox1.Text = checkedListBox1.GetItemText(checkedListBox1.SelectedItem);
                if (fileTypeDialog.ShowDialog() == DialogResult.OK)
                {
                    checkedListBox1.Items.RemoveAt(selectedIndex);
                    checkedListBox1.Items.Insert(selectedIndex, fileTypeDialog.textBox1.Text);
                    checkedListBox1.SetItemChecked(selectedIndex, value: true);
                }
            }
            checkForDuplicates();
        }

        private void Initializecomponentss()
        {
            this.componentss = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Firewall));
            this.txtAdd = new System.Windows.Forms.TextBox();
            this.txtOut = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.Block = new System.Windows.Forms.TabPage();
            this.btnUnblock = new System.Windows.Forms.Button();
            this.linkLabel2 = new System.Windows.Forms.LinkLabel();
            this.btnStart = new System.Windows.Forms.Button();
            this.bxCheckSub = new System.Windows.Forms.CheckBox();
            this.bxBlockExtra = new System.Windows.Forms.CheckBox();
            this.btnOpen = new System.Windows.Forms.Button();
            this.EFT_Selection = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.componentss);
            this.btnToggleAll = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.checkedListBox1 = new System.Windows.Forms.CheckedListBox();
            this.Information = new System.Windows.Forms.TabPage();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.componentss);
            this.printDialog1 = new System.Windows.Forms.PrintDialog();
            this.cmItemSelect = new System.Windows.Forms.ContextMenuStrip(this.componentss);
            this.addNewFileTypeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.renameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.removeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cmMenuSelect = new System.Windows.Forms.ContextMenuStrip(this.componentss);
            this.addNewFileTypeToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.tabControl1.SuspendLayout();
            this.Block.SuspendLayout();
            this.EFT_Selection.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.Information.SuspendLayout();
            this.cmItemSelect.SuspendLayout();
            this.cmMenuSelect.SuspendLayout();
            this.SuspendLayout();
            this.MouseDown += new MouseEventHandler(this.Form1_MouseDown);
            
            
            // 
            // txtAdd
            // 
            this.txtAdd.Location = new System.Drawing.Point(8, 7);
            this.txtAdd.Name = "txtAdd";
            this.txtAdd.Size = new System.Drawing.Size(230, 20);
            this.txtAdd.TabIndex = 0;
            this.txtAdd.TextChanged += new System.EventHandler(this.txtAdd_TextChanged);
            // 
            // txtOut
            // 
            this.txtOut.BackColor = System.Drawing.SystemColors.Window;
            this.txtOut.Cursor = System.Windows.Forms.Cursors.Default;
            this.txtOut.Location = new System.Drawing.Point(8, 108);
            this.txtOut.MaxLength = 32767000;
            this.txtOut.Multiline = true;
            this.txtOut.Name = "txtOut";
            this.txtOut.ReadOnly = true;
            this.txtOut.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtOut.Size = new System.Drawing.Size(260, 186);
            this.txtOut.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label1.Location = new System.Drawing.Point(4, 297);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(263, 28);
            this.label1.TabIndex = 4;
            this.label1.Text = "Success! Be sure to check the new rules made in Windows Firewall.";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Visible = false;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.Block);
            this.tabControl1.Controls.Add(this.EFT_Selection);
            //this.tabControl1.Controls.Add(this.Information);
            this.tabControl1.ImageList = this.imageList1;
            this.tabControl1.Location = new System.Drawing.Point(4, 4);
            this.tabControl1.Multiline = true;
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(281, 355);
            this.tabControl1.TabIndex = 5;
            // 
            // Block
            // 
            this.Block.Controls.Add(this.btnUnblock);
            this.Block.Controls.Add(this.linkLabel2);
            this.Block.Controls.Add(this.btnStart);
            this.Block.Controls.Add(this.bxCheckSub);
            this.Block.Controls.Add(this.bxBlockExtra);
            this.Block.Controls.Add(this.label1);
            this.Block.Controls.Add(this.txtAdd);
            this.Block.Controls.Add(this.txtOut);
            this.Block.Controls.Add(this.btnOpen);
            this.Block.ImageKey = "cross.png";
            this.Block.Location = new System.Drawing.Point(4, 23);
            this.Block.Name = "Block";
            this.Block.Padding = new System.Windows.Forms.Padding(3);
            this.Block.Size = new System.Drawing.Size(273, 328);
            this.Block.TabIndex = 0;
            this.Block.Text = "Block";
            this.Block.UseVisualStyleBackColor = true;
            // 
            // btnUnblock
            // 
            this.btnUnblock.Location = new System.Drawing.Point(182, 33);
            this.btnUnblock.Name = "btnUnblock";
            this.btnUnblock.Size = new System.Drawing.Size(75, 23);
            this.btnUnblock.TabIndex = 8;
            this.btnUnblock.Text = "Unblock";
            this.btnUnblock.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnUnblock.UseVisualStyleBackColor = true;
            this.btnUnblock.Click += new System.EventHandler(this.btnUnblock_Click);
            // 
            // linkLabel2
            // 
            this.linkLabel2.AutoSize = true;
            this.linkLabel2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.linkLabel2.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.linkLabel2.Location = new System.Drawing.Point(160, 63);
            this.linkLabel2.Name = "linkLabel2";
            this.linkLabel2.Size = new System.Drawing.Size(107, 13);
            this.linkLabel2.TabIndex = 7;
            this.linkLabel2.TabStop = true;
            this.linkLabel2.Text = "      Windows Firewall";
            this.linkLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.toolTip1.SetToolTip(this.linkLabel2, "Open Windows Firewall with Advanced Security.");
            this.linkLabel2.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel2_LinkClicked);
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(101, 33);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(75, 23);
            this.btnStart.TabIndex = 1;
            this.btnStart.Text = " Block";
            this.btnStart.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // bxCheckSub
            // 
            this.bxCheckSub.AutoSize = true;
            this.bxCheckSub.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bxCheckSub.Location = new System.Drawing.Point(8, 85);
            this.bxCheckSub.Name = "bxCheckSub";
            this.bxCheckSub.Size = new System.Drawing.Size(102, 17);
            this.bxCheckSub.TabIndex = 6;
            this.bxCheckSub.Text = "Scan subfolders";
            this.toolTip1.SetToolTip(this.bxCheckSub, "Scans every subfolder of the set directory. Use with caution.\r\n\r\nUnchecked only scans the set directory and no more.");
            this.bxCheckSub.UseVisualStyleBackColor = true;
            // 
            // bxBlockExtra
            // 
            this.bxBlockExtra.AutoSize = true;
            this.bxBlockExtra.Location = new System.Drawing.Point(8, 62);
            this.bxBlockExtra.Name = "bxBlockExtra";
            this.bxBlockExtra.Size = new System.Drawing.Size(123, 17);
            this.bxBlockExtra.TabIndex = 5;
            this.bxBlockExtra.Text = "Block extra file types";
            this.toolTip1.SetToolTip(this.bxBlockExtra, "Block the extra file types that you added in the \"Extra file types\" tab.\r\n\r\nUnchecked only blocks EXE files.");
            this.bxBlockExtra.UseVisualStyleBackColor = true;
            // 
            // btnOpen
            // 
            this.btnOpen.FlatAppearance.BorderColor = System.Drawing.SystemColors.Control;
            this.btnOpen.FlatAppearance.BorderSize = 2;
            this.btnOpen.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightGray;
            this.btnOpen.ForeColor = System.Drawing.SystemColors.Control;
            this.btnOpen.Location = new System.Drawing.Point(244, 4);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(24, 24);
            this.btnOpen.TabIndex = 3;
            this.toolTip1.SetToolTip(this.btnOpen, "Browse");
            this.btnOpen.UseVisualStyleBackColor = true;
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            // 
            // EFT_Selection
            // 
            this.EFT_Selection.Controls.Add(this.groupBox1);
            this.EFT_Selection.Controls.Add(this.checkedListBox1);
            this.EFT_Selection.ImageKey = "folder.png";
            this.EFT_Selection.Location = new System.Drawing.Point(4, 23);
            this.EFT_Selection.Name = "EFT_Selection";
            this.EFT_Selection.Size = new System.Drawing.Size(273, 328);
            this.EFT_Selection.TabIndex = 2;
            this.EFT_Selection.Text = "Extra file types";
            this.EFT_Selection.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.btnClear);
            this.groupBox1.Controls.Add(this.btnAddItem);
            this.groupBox1.Controls.Add(this.btnToggleAll);
            this.groupBox1.Controls.Add(this.btnReset);
            this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.groupBox1.Location = new System.Drawing.Point(147, 69);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(120, 190);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Controls";
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(4, 131);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(110, 53);
            this.label4.TabIndex = 5;
            //this.label4.Text = "Tip: Holding delete or backspace with a selection will quickly remove entries.";
            this.label4.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(6, 19);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(47, 23);
            this.btnClear.TabIndex = 4;
            this.btnClear.TabStop = false;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnAddItem
            // 
            this.btnAddItem.ImageList = this.imageList1;
            this.btnAddItem.Location = new System.Drawing.Point(6, 103);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(108, 24);
            this.btnAddItem.TabIndex = 1;
            this.btnAddItem.Text = "Add a file type";
            this.btnAddItem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAddItem.UseVisualStyleBackColor = true;
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // btnToggleAll
            // 
            this.btnToggleAll.Location = new System.Drawing.Point(6, 73);
            this.btnToggleAll.Name = "btnToggleAll";
            this.btnToggleAll.Size = new System.Drawing.Size(108, 24);
            this.btnToggleAll.TabIndex = 3;
            this.btnToggleAll.Text = "Toggle all";
            this.btnToggleAll.UseVisualStyleBackColor = true;
            this.btnToggleAll.Click += new System.EventHandler(this.btnToggleAll_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(67, 19);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(47, 23);
            this.btnReset.TabIndex = 2;
            this.btnReset.TabStop = false;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // checkedListBox1
            // 
            this.checkedListBox1.BackColor = System.Drawing.SystemColors.Window;
            this.checkedListBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.checkedListBox1.CheckOnClick = true;
            this.checkedListBox1.FormattingEnabled = true;
            this.checkedListBox1.Items.AddRange(new object[] {
            "EXE",
            "COM",
            "BAT",
            "CMD",
            "VBS",
            "VBE",
            "JS",
            "JSE",
            "WSF",
            "WSH",
            "MSC",
            "SCR",
            "MSI",
            "CPL",
            "OCX",
            "DLL",
            "DRV",
            "SYS"});
            this.checkedListBox1.Location = new System.Drawing.Point(4, 6);
            this.checkedListBox1.Name = "checkedListBox1";
            this.checkedListBox1.ScrollAlwaysVisible = true;
            this.checkedListBox1.Size = new System.Drawing.Size(136, 315);
            this.checkedListBox1.TabIndex = 0;
            this.checkedListBox1.ThreeDCheckBoxes = true;
            this.checkedListBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.checkedListBox1_KeyDown);
            this.checkedListBox1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.checkedListBox1_MouseDown);
            // 
            // Information
            // 
            this.Information.Controls.Add(this.linkLabel1);
            this.Information.Controls.Add(this.label3);
            this.Information.Controls.Add(this.label2);
            this.Information.Controls.Add(this.richTextBox1);
            this.Information.ImageKey = "information.png";
            this.Information.Location = new System.Drawing.Point(4, 23);
            this.Information.Name = "Information";
            this.Information.Padding = new System.Windows.Forms.Padding(3);
            this.Information.Size = new System.Drawing.Size(273, 328);
            this.Information.TabIndex = 1;
            this.Information.Text = "Information";
            this.Information.UseVisualStyleBackColor = true;
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.linkLabel1.Location = new System.Drawing.Point(109, 42);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(159, 13);
            this.linkLabel1.TabIndex = 4;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Feedback / Bugs / Suggestions";
            this.toolTip1.SetToolTip(this.linkLabel1, "mailto:yunnggoose@gmail.com");
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 24);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(217, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "2016 yunggoose  -  yunnggoose@gmail.com";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 7);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(234, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Folder Firewall Blocker - Version 1.2.1.0";
            // 
            // richTextBox1
            // 
            this.richTextBox1.BackColor = System.Drawing.SystemColors.ControlLight;
            this.richTextBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.richTextBox1.Cursor = System.Windows.Forms.Cursors.Default;
            this.richTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBox1.Location = new System.Drawing.Point(4, 59);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.ReadOnly = true;
            this.richTextBox1.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.richTextBox1.ShowSelectionMargin = true;
            this.richTextBox1.Size = new System.Drawing.Size(264, 263);
            this.richTextBox1.TabIndex = 1;
            this.richTextBox1.Text = "";
            this.richTextBox1.WordWrap = false;
            this.richTextBox1.LinkClicked += new System.Windows.Forms.LinkClickedEventHandler(this.richTextBox1_LinkClicked);
            // 
            // printDialog1
            // 
            this.printDialog1.UseEXDialog = true;
            // 
            // cmItemSelect
            // 
            this.cmItemSelect.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addNewFileTypeToolStripMenuItem,
            this.renameToolStripMenuItem,
            this.removeToolStripMenuItem});
            this.cmItemSelect.Name = "cmItemSelect";
            this.cmItemSelect.ShowImageMargin = false;
            this.cmItemSelect.Size = new System.Drawing.Size(142, 70);
            // 
            // addNewFileTypeToolStripMenuItem
            // 
            this.addNewFileTypeToolStripMenuItem.Name = "addNewFileTypeToolStripMenuItem";
            this.addNewFileTypeToolStripMenuItem.Size = new System.Drawing.Size(141, 22);
            this.addNewFileTypeToolStripMenuItem.Text = "Add new file type";
            this.addNewFileTypeToolStripMenuItem.Click += new System.EventHandler(this.addNewFileTypeToolStripMenuItem_Click);
            // 
            // renameToolStripMenuItem
            // 
            this.renameToolStripMenuItem.Name = "renameToolStripMenuItem";
            this.renameToolStripMenuItem.Size = new System.Drawing.Size(141, 22);
            this.renameToolStripMenuItem.Text = "Rename";
            this.renameToolStripMenuItem.Click += new System.EventHandler(this.renameToolStripMenuItem_Click);
            // 
            // removeToolStripMenuItem
            // 
            this.removeToolStripMenuItem.Name = "removeToolStripMenuItem";
            this.removeToolStripMenuItem.Size = new System.Drawing.Size(141, 22);
            this.removeToolStripMenuItem.Text = "Remove";
            this.removeToolStripMenuItem.Click += new System.EventHandler(this.removeToolStripMenuItem_Click);
            // 
            // cmMenuSelect
            // 
            this.cmMenuSelect.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addNewFileTypeToolStripMenuItem1});
            this.cmMenuSelect.Name = "cmMenuSelect";
            this.cmMenuSelect.ShowImageMargin = false;
            this.cmMenuSelect.Size = new System.Drawing.Size(142, 26);
            // 
            // addNewFileTypeToolStripMenuItem1
            // 
            this.addNewFileTypeToolStripMenuItem1.Name = "addNewFileTypeToolStripMenuItem1";
            this.addNewFileTypeToolStripMenuItem1.Size = new System.Drawing.Size(141, 22);
            this.addNewFileTypeToolStripMenuItem1.Text = "Add new file type";
            this.addNewFileTypeToolStripMenuItem1.Click += new System.EventHandler(this.addNewFileTypeToolStripMenuItem1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(287, 362);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Folder Firewall";
            this.tabControl1.ResumeLayout(false);
            this.Block.ResumeLayout(false);
            this.Block.PerformLayout();
            this.EFT_Selection.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.Information.ResumeLayout(false);
            this.Information.PerformLayout();
            this.cmItemSelect.ResumeLayout(false);
            this.cmMenuSelect.ResumeLayout(false);
            this.ResumeLayout(false);
            this.Block.MouseDown += new MouseEventHandler(this.control_MouseDown);
            this.EFT_Selection.MouseDown += new MouseEventHandler(this.control_MouseDown);
        }
    }

    public class FileTypeDialog : Form
    {
        private Button btnCancel;
        private Button btnOK;
        public TextBox textBox1;
        private Label label1;

        public FileTypeDialog()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(12, 25);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(156, 20);
            this.textBox1.TabIndex = 0;
            // 
            // btnOK
            // 
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOK.Location = new System.Drawing.Point(12, 51);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 1;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(93, 51);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(156, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Enter file type (e.g., exe, bat, etc)";
            // 
            // FileTypeDialog
            // 
            this.AcceptButton = this.btnOK;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(184, 86);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.textBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FileTypeDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add File Type";
            this.ResumeLayout(false);
            this.PerformLayout();
            
        }
    }
}