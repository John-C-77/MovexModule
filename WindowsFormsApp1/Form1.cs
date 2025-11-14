using Ookii.Dialogs.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();


        }

        private void button1_Click(object sender, EventArgs e)
        {
            //string targetFilePathWithoutExtension = Path.Combine(Path.GetRandomFileName(), Path.GetRandomFileName(), "abcd");

            //MessageBox.Show(Path.GetTempPath());

            //MessageBox.Show(nameof(targetFilePathWithoutExtension));

            this.tbxComment.AppendText(ConfigurationManager.AppSettings["hello"] + Environment.NewLine);
            this.tbxComment.AppendText(ConfigurationManager.AppSettings["test"] + Environment.NewLine);
            this.tbxComment.AppendText(ConfigurationManager.ConnectionStrings["testdb"] + Environment.NewLine);

            //VistaOpenFileDialog test = new VistaOpenFileDialog();
           
            //VistaFolderBrowserDialog dialog = new VistaFolderBrowserDialog();
            //dialog.ShowDialog();

            //test.ShowDialog();

        }

        private void button2_Click(object sender, EventArgs e)
        {

            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            ConfigurationSection section = config.GetSection("connectionStrings");

            //if (section.SectionInformation.IsProtected == false)
            //{
            //    section.SectionInformation.ProtectSection("DataProtectionConfigurationProvider");

            //    config.Save();
            //}

            config.ConnectionStrings.ConnectionStrings["testdb"].ConnectionString = "safdsaf";

            config.Save();





        }
    }
}
