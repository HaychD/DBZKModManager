using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.Threading;
using System.IO;

namespace DBZKModManager
{
    public partial class Form2 : Form
    {

        private string Default_Mods_Directory = @"";

        private void RefreshMods()
        {
            try
            {
                modList.Items.Clear();

                foreach (string mod in from s in Directory.GetFiles(Default_Mods_Directory) where s.EndsWith(".pak") || s.EndsWith(".dbzkmm") select s)
                    modList.Items.Add(Path.GetFileNameWithoutExtension(mod));

                if (modList.Items.Count == 0) modList.Items.Add("No mods found.");
            }
            catch (Exception x) { Alert.Show("Unable to load/refresh DBZK mods.", frmAlert.alertTypeEnum.Error); new Thread(() => { MessageBox.Show(x.ToString(), "DBZKModManager | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }).Start(); }
        }

        public Form2(string modsLocation)
        {
            CheckForIllegalCrossThreadCalls = false;
            HttpWebRequest.DefaultWebProxy = new WebProxy();
            InitializeComponent();

            Default_Mods_Directory = modsLocation;
            Guna.UI.Lib.GraphicsHelper.ShadowForm(this);
            Opacity = 0;
            timer1.Start();
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            if (Opacity >= 0.9)
            {
                Opacity = 0.9;
                timer1.Stop();
                RefreshMods();
            }
            else
                Opacity += 0.05;
        }

        private void MaterialButton1_Click(object sender, EventArgs e)
            => this.Close();

        private void MaterialButton2_Click(object sender, EventArgs e)
        {
            try
            {

                if(modList.SelectedIndex != -1)
                {
                    if (modList.Items[modList.SelectedIndex].ToString() == "No mods found.") modList.SelectedIndex = -1;
                    else if (MessageBox.Show("Are you sure you would like to delete the mod you selected?" + Environment.NewLine + "(" + modList.Items[modList.SelectedIndex].ToString() + ")", "DBZKModManager | Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        if (File.Exists(Default_Mods_Directory + @"\" + modList.Items[modList.SelectedIndex].ToString() + ".pak"))
                        {
                            File.Delete(Default_Mods_Directory + @"\" + modList.Items[modList.SelectedIndex].ToString() + ".pak");
                            Alert.Show("Mod has been deleted.", frmAlert.alertTypeEnum.DarkSuccess);
                        }
                        else if (File.Exists(Default_Mods_Directory + @"\" + modList.Items[modList.SelectedIndex].ToString() + ".dbzkmm"))
                        {
                            File.Delete(Default_Mods_Directory + @"\" + modList.Items[modList.SelectedIndex].ToString() + ".dbzkmm");
                            Alert.Show("Mod has been deleted.", frmAlert.alertTypeEnum.DarkSuccess);
                        }
                        else
                            Alert.Show("Selected mod does not exist.", frmAlert.alertTypeEnum.Error);
                    }
                    RefreshMods();
                }
                else
                    Alert.Show("No mod selected to delete.", frmAlert.alertTypeEnum.Error);
            }
            catch (Exception x) { Alert.Show("Unable to delete DBZK mod.", frmAlert.alertTypeEnum.Error); new Thread(() => { MessageBox.Show(x.ToString(), "DBZKModManager | Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }).Start(); }
        }
    }
}
