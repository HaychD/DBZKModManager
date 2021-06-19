using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;
using System.Threading;
using System.Diagnostics;

namespace DBZKModManager
{
    public partial class Form1 : MaterialForm
    {
        #region Vars
        private string Main_Directory = @"C:\Users\" + Environment.UserName + @"\";
        private string Main_Folder = ".dbzkmodmanager";
        private string Settings_Ini_File = "ManagerSettings.ini";
        private string Imported_Mods_Backup_Folder = "ImportedModsBackup";
        private string Default_Mods_Directory = @"C:\Program Files (x86)\Steam\steamapps\common\DRAGON BALL Z KAKAROT\AT\Content\Paks\~mods";
        private string Default_Game_Directory = @"C:\Program Files (x86)\Steam\steamapps\common\DRAGON BALL Z KAKAROT";
        private bool Backup_Mods = false;
        private IniFile settingsIni;
        private float Starter_Image_Opacity = 0;
        #endregion

        private void SetupEverything()
        {
            try
            {
                if (!Directory.Exists(Main_Directory + Main_Folder))
                    Directory.CreateDirectory(Main_Directory + Main_Folder);

                if (!Directory.Exists(Main_Directory + Main_Folder + @"\" + Imported_Mods_Backup_Folder))
                    Directory.CreateDirectory(Main_Directory + Main_Folder + @"\" + Imported_Mods_Backup_Folder);

                if (Directory.Exists(Default_Game_Directory) && !Directory.Exists(Default_Mods_Directory))
                    Directory.CreateDirectory(Default_Mods_Directory);

                if (!File.Exists(Main_Directory + Main_Folder + @"\" + Settings_Ini_File))
                {
                    using (FileStream stream = File.Create(Main_Directory + Main_Folder + @"\" + Settings_Ini_File)) stream.Close();
                    settingsIni = new IniFile(Main_Directory + Main_Folder + @"\" + Settings_Ini_File);
                    settingsIni.Write("DefaultModsDirectory", Default_Mods_Directory, "Settings");
                    settingsIni.Write("DefaultGameDirectory", Default_Game_Directory, "Settings");
                    settingsIni.Write("BackUpMods", (Backup_Mods ? "1" : "0"), "Settings");
                }
                else
                {
                    settingsIni = new IniFile(Main_Directory + Main_Folder + @"\" + Settings_Ini_File);
                    Default_Mods_Directory = settingsIni.Read("DefaultModsDirectory", "Settings");
                    Default_Game_Directory = settingsIni.Read("DefaultGameDirectory", "Settings");
                    Backup_Mods = (settingsIni.Read("BackUpMods", "Settings") == "1" ? true : false);
                }

                RemoveNonPakMods();
                defgd.Text = Default_Game_Directory;
                defmd.Text = Default_Mods_Directory;
                bum.Checked = Backup_Mods;
                gunaElipsePanel1.Visible = false;
            }
            catch(Exception x) { Alert.Show("An error has occurred.", frmAlert.alertTypeEnum.Error); new Thread(() => { MessageBox.Show(x.ToString(), "DBZKModManager | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }).Start(); }
        }

        private void RemoveNonPakMods()
        {
            try
            {
                foreach(string file in Directory.GetFiles(Main_Directory + Main_Folder + @"\" + Imported_Mods_Backup_Folder))
                {
                    if (new FileInfo(file).Extension.ToLower() != ".pak")
                        File.Delete(file);
                }
            }
            catch(Exception) { }
        }

        private void BackupPakMods()
        {
            try
            {
                foreach (string mod in from s in Directory.GetFiles(Default_Mods_Directory) where s.EndsWith(".pak") || s.EndsWith(".dbzkmm") select s)
                {
                    File.Delete(Main_Directory + Main_Folder + @"\" + Imported_Mods_Backup_Folder + @"\" + Path.GetFileNameWithoutExtension(mod) + ".pak");
                    File.Copy(mod, Main_Directory + Main_Folder + @"\" + Imported_Mods_Backup_Folder + @"\" + Path.GetFileNameWithoutExtension(mod) + ".pak");
                }
            }
            catch(Exception x) { Alert.Show("Unable to backup DBZK mods.", frmAlert.alertTypeEnum.Error); new Thread(() => { MessageBox.Show(x.ToString(), "DBZKModManager | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }).Start(); }
        }

        private void RefreshMods()
        {
            try
            {
                foreach(var item in modList.Items)
                    item.Dispose();

                modList.Items.Clear();

                foreach (string mod in from s in Directory.GetFiles(Default_Mods_Directory) where s.EndsWith(".pak") || s.EndsWith(".dbzkmm") select s)
                {
                    modList.Items.Add(Path.GetFileNameWithoutExtension(mod));
                    for (int i = 0; i < modList.Items.Count; i++)
                    {
                        modList.Items[i].CheckedChanged += new EventHandler(MaterialCheckbox_CheckedChanged);
                        if (modList.Items[i].Text == Path.GetFileNameWithoutExtension(mod) && Path.GetFileName(mod).EndsWith(".pak"))
                            modList.Items[i].Checked = true;
                    }
                }
            }
            catch(Exception x) { Alert.Show("Unable to load/refresh DBZK mods.", frmAlert.alertTypeEnum.Error); new Thread(() => { MessageBox.Show(x.ToString(), "DBZKModManager | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }).Start(); }
        }

        public Form1()
        {
            CheckForIllegalCrossThreadCalls = false;
            HttpWebRequest.DefaultWebProxy = new WebProxy();
            InitializeComponent();

            MaterialSkinManager instance = MaterialSkinManager.Instance;
            instance.AddFormToManage(this);
            instance.Theme = MaterialSkinManager.Themes.DARK;
            instance.ColorScheme = new ColorScheme((Primary)1973790, (Primary)1644825, (Primary)6323595, (Accent)4244735, (TextShade)16777215);
            Guna.UI.Lib.GraphicsHelper.ShadowForm(this);
            gunaElipsePanel1.Location = new Point(0, 64);
            gunaElipsePanel1.Size = new Size(504, 390);
            Opacity = 0;
            gunaCirclePictureBox1.Image = Guna.UI.Lib.GraphicsHelper.SetImageOpacity(Properties.Resources.son_goku_512px, 0);
            timer1.Start();
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            if (Opacity >= 0.9)
            {
                Opacity = 0.9;
                Opacity = 1;
                timer1.Stop();
                timer2.Start();
            }
            else
                Opacity += 0.05;
        }

        private void Timer2_Tick(object sender, EventArgs e)
        {
            if(Starter_Image_Opacity >= 1)
            {
                Starter_Image_Opacity = 1;
                gunaCirclePictureBox1.Image = Guna.UI.Lib.GraphicsHelper.SetImageOpacity(Properties.Resources.son_goku_512px, Starter_Image_Opacity);
                timer2.Stop();
                SetupEverything();
            }
            else
            {
                Starter_Image_Opacity += (float)(0.05);
                gunaCirclePictureBox1.Image = Guna.UI.Lib.GraphicsHelper.SetImageOpacity(Properties.Resources.son_goku_512px, Starter_Image_Opacity);
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (Backup_Mods) BackupPakMods();
            Application.Exit();
            Environment.Exit(1);
        }

        private void GunaLinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
            => Process.Start("https://twitter.com/PurpleHato");

        private void GunaLinkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
            => Alert.Show("Discord: HD#6722", frmAlert.alertTypeEnum.DarkInfo);

        private void Guna2GradientButton1_Click(object sender, EventArgs e)
        {
            using(FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
            {
                folderBrowserDialog.Description = "Choose your DRAGON BALL Z KAKAROT folder location." + Environment.NewLine + @"Example: C:\Program Files (x86)\Steam\steamapps\common\DRAGON BALL Z KAKAROT";
                folderBrowserDialog.ShowNewFolderButton = false;
                if (folderBrowserDialog.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(folderBrowserDialog.SelectedPath))
                    defgd.Text = folderBrowserDialog.SelectedPath;
            }
        }

        private void Guna2GradientButton2_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
            {
                folderBrowserDialog.Description = "Choose your DRAGON BALL Z KAKAROT mods folder location." + Environment.NewLine + @"Example: C:\Program Files (x86)\Steam\steamapps\common\DRAGON BALL Z KAKAROT\AT\Content\Paks\~mods";
                folderBrowserDialog.ShowNewFolderButton = false;
                if (folderBrowserDialog.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(folderBrowserDialog.SelectedPath))
                    defmd.Text = folderBrowserDialog.SelectedPath;
            }
        }

        private void MaterialButton1_Click(object sender, EventArgs e)
        {
            try
            {
                Default_Game_Directory = defgd.Text;
                Default_Mods_Directory = defmd.Text;
                Backup_Mods = bum.Checked;
                settingsIni.Write("DefaultModsDirectory", Default_Mods_Directory, "Settings");
                settingsIni.Write("DefaultGameDirectory", Default_Game_Directory, "Settings");
                settingsIni.Write("BackUpMods", (Backup_Mods ? "1" : "0"), "Settings");
                Alert.Show("Settings have been saved.", frmAlert.alertTypeEnum.DarkSuccess);
            }
            catch (Exception x) { Alert.Show("Could not save settings.", frmAlert.alertTypeEnum.Error); new Thread(() => { MessageBox.Show(x.ToString(), "DBZKModManager | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }).Start(); }
        }

        private void ModList_DragEnter(object sender, DragEventArgs e)
        {
            try
            {
                if (e.Data.GetDataPresent(DataFormats.FileDrop))
                    e.Effect = DragDropEffects.Copy;
            }
            catch (Exception x) { Alert.Show("Could not set filedrop effect.", frmAlert.alertTypeEnum.Error); new Thread(() => { MessageBox.Show(x.ToString(), "DBZKModManager | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }).Start(); }
        }

        private void ModList_DragDrop(object sender, DragEventArgs e)
        {
            try
            {
                foreach(string fileData in (string[])e.Data.GetData(DataFormats.FileDrop))
                {
                    if (Path.GetFileName(fileData).EndsWith(".pak"))
                        if (!File.Exists(Default_Mods_Directory + @"\" + Path.GetFileName(fileData)) && !File.Exists(Default_Mods_Directory + @"\" + Path.GetFileNameWithoutExtension(fileData) + ".dbzkmm"))
                            File.Copy(fileData, Default_Mods_Directory + @"\" + Path.GetFileName(fileData));
                        else
                            Alert.Show("Mod is already imported.", frmAlert.alertTypeEnum.Error);
                    else
                        Alert.Show("Only .pak mod files are supported.", frmAlert.alertTypeEnum.Error);
                }

                RefreshMods();
            }
            catch(Exception x) { Alert.Show("Could not import DBZK mods.", frmAlert.alertTypeEnum.Error); new Thread(() => { MessageBox.Show(x.ToString(), "DBZKModManager | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }).Start(); }
        }

        private void MaterialCheckbox_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                MaterialCheckbox modCheckBox = (MaterialCheckbox)sender;
                if(modCheckBox.Checked == true)
                {
                    // create a query to grab .dbzkmm files and turn them into .pak files (enabling the mod)
                    foreach (string mod in from s in Directory.GetFiles(Default_Mods_Directory) where s.EndsWith(".dbzkmm") select s)
                        if (Path.GetFileNameWithoutExtension(mod) == modCheckBox.Text)
                        {
                            File.Move(mod, mod.Replace(Path.GetFileName(mod), Path.GetFileNameWithoutExtension(mod) + ".pak"));
                            break;
                        }
                }
                else
                {
                    // create a query to grab .pak files and turn them into .dbzkmm files (disabling the mod)
                    foreach (string mod in from s in Directory.GetFiles(Default_Mods_Directory) where s.EndsWith(".pak") select s)
                        if (Path.GetFileNameWithoutExtension(mod) == modCheckBox.Text)
                        {
                            File.Move(mod, mod.Replace(Path.GetFileName(mod), Path.GetFileNameWithoutExtension(mod) + ".dbzkmm"));
                            break;
                        }
                }
            }
            catch (Exception x) { Alert.Show("Could not enable/disable DBZK mod.", frmAlert.alertTypeEnum.Error); new Thread(() => { MessageBox.Show(x.ToString(), "DBZKModManager | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }).Start(); }
        }

        private void MaterialButton2_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Pak files (*.pak)|*.pak";
                openFileDialog.Multiselect = true;
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    foreach (string mod in openFileDialog.FileNames)
                        if (File.Exists(Default_Mods_Directory + @"\" + Path.GetFileName(mod)))
                            Alert.Show("Mod is already imported.", frmAlert.alertTypeEnum.Error);
                        else
                            File.Copy(mod, Default_Mods_Directory + @"\" + Path.GetFileName(mod));
                    RefreshMods();
                }
            }
        }

        private void MaterialButton3_Click(object sender, EventArgs e)
        {
            new PopupEffect.transparentBg(this, new Form2(Default_Mods_Directory));
            RefreshMods();
        }

        private void MaterialButton4_Click(object sender, EventArgs e)
            => RefreshMods();

        private void MaterialButton5_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start(Main_Directory + Main_Folder + @"\" + Imported_Mods_Backup_Folder);
            }
            catch (Exception x) { Alert.Show("Could not load mods directory.", frmAlert.alertTypeEnum.Error); new Thread(() => { MessageBox.Show(x.ToString(), "DBZKModManager | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }).Start(); }
        }

        private void MaterialButton6_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start(Default_Mods_Directory);
            }
            catch (Exception x) { Alert.Show("Could not load mods directory.", frmAlert.alertTypeEnum.Error); new Thread(() => { MessageBox.Show(x.ToString(), "DBZKModManager | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }).Start(); }
        }

        private void MaterialButton7_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you sure you would like to restart/run the DBZK game? Note that it will kill all DBZK processes, so be sure to save before confirming.", "DBZKModManager | Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    foreach (Process process in from s in Process.GetProcesses() where s.ProcessName.Contains("DRAGONBALLZKAKAROT") || s.ProcessName.Contains("DRAGON BALL Z: KAKAROT") || s.ProcessName.Contains("KAKAROT") select s)
                        process.Kill();

                    Process.Start(Default_Game_Directory + @"\AT.exe");
                }
            }
            catch (Exception x) { Alert.Show("An error occurred.", frmAlert.alertTypeEnum.Error); new Thread(() => { MessageBox.Show(x.ToString(), "DBZKModManager | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }).Start(); }
        }
    }
}
