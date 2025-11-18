using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Windows.Forms;

namespace ADO_NET_Data_Providers
{
    public partial class Form1 : Form
    {
        private List<String> dbConnStrings = new List<String>();
        private DbProviderFactory dpf;
        private DbConnection conn;

        public Form1()
        {
            InitializeComponent();
            EncryptConnSettings("connectionStrings");

        }
        private static void EncryptConnSettings(string section)
        {
            Configuration objConfig = ConfigurationManager.OpenExeConfiguration(
                GetAppPath() + "ADO_NET_Data_Providers.exe"
            );
            var conSringSection = (ConnectionStringsSection)objConfig.GetSection(section);
            if (!conSringSection.SectionInformation.IsProtected)
            {
                conSringSection.SectionInformation.ProtectSection("RsaProtectedConfigurationProvider");
                conSringSection.SectionInformation.ForceSave = true;
                objConfig.Save(ConfigurationSaveMode.Modified);
            }
        }

        private static string GetAppPath()
        {
            var modules = System.Reflection.Assembly.GetExecutingAssembly().GetModules();
            string location = System.IO.Path.GetDirectoryName(modules[0].FullyQualifiedName);
            if ((location != "") && (location[location.Length - 1] != '\\'))
                location += '\\';
            return location;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            updateListDbProviders();
            DataTable t = DbProviderFactories.GetFactoryClasses();
            dataGridView.DataSource = t;
        }

        private void updateListDbProviders()
        {
            dbConnStrings.Clear();
            comboBoxProviders.Items.Clear();
            foreach (ConnectionStringSettings cs in ConfigurationManager.ConnectionStrings)
            {
                dbConnStrings.Add(cs.Name);
                comboBoxProviders.Items.Add($"{cs.Name} - {cs.ProviderName}");
            }
            comboBoxProviders.SelectedIndex = 0;
        }

        private void connBtn_Click(object sender, EventArgs e)
        {
            ConnectionStringSettings cs;
            try
            {
                cs = ConfigurationManager.ConnectionStrings[
                        dbConnStrings[comboBoxProviders.SelectedIndex]
                    ];
                dpf = DbProviderFactories.GetFactory(cs.ProviderName);
                conn = dpf.CreateConnection();
                conn.ConnectionString = cs.ConnectionString;
                conn.Open();
                queryButton.Enabled = true;
                textBoxQuery.Enabled = true;
            } catch (Exception ex) { 
                queryButton.Enabled = false;
                textBoxQuery.Enabled = false;
                textBoxQuery.Clear();
                dataGridView.DataSource = null;
                MessageBox.Show("Error connecting to database", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            conn?.Close();
        }

        private void queryButton_Click(object sender, EventArgs e)
        {
            dataGridView.DataSource = null;
            try
            {
                DbCommand cmd = conn.CreateCommand();
                cmd.CommandText = textBoxQuery.Text;
                DbDataAdapter da = dpf.CreateDataAdapter();
                da.SelectCommand = cmd;
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView.DataSource = dt;
            }
            catch
            {
                MessageBox.Show("Error executing query", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
