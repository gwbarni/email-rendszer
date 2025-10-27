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

namespace email_rendszer
{

    public partial class Form1 : Form
    {
        Dictionary<string, string> EmailDomains = new Dictionary<string, string>
        {
            { "Telekom", "telekom.hu" },
            { "Yahoo", "yahoo.com" },
            { "Google", "gmail.com" },
            { "Freemail", "freemail.hu" },
        };

        public Form1()
        {
            InitializeComponent();
            this.Load += new EventHandler(Form1_Load);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (File.Exists("emails.txt"))
            {
                string[] osszes = File.ReadAllLines("emails.txt");
                listBox1.Items.AddRange(osszes);
            }

            comboBox1.Items.AddRange(EmailDomains.Keys.ToArray());

            if (comboBox1.Items.Count > 0)
            {
                comboBox1.SelectedIndex = 0;
            }

        }
        private void button1_Click(object sender, EventArgs e)
        {
            List<string> normalized_names = new List<string>();
            normalized_names.Add(Stringing.NormalizeWord(textBox1.Text));
            foreach (var item in textBox2.Text.Split(' '))
            {
                normalized_names.Add(Stringing.NormalizeWord(item));
            }
            string email = "";
            foreach (var item in normalized_names)
            {
                email += $"{item}.";
            }
            email += "gmail.com";
            textBox3.Text = email;
        }
    }
}
