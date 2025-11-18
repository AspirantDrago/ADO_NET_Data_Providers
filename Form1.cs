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
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            updateListDbProviders();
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
            } catch { 
                queryButton.Enabled = false;
                textBoxQuery.Enabled = false;
                textBoxQuery.Clear();
                dataGridView.DataSource = null;
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            conn?.Close();
        }
    }
}
