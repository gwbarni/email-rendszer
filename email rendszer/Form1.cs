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
        private Dictionary<string, string> domains = new Dictionary<string, string>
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
            textBox3.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (File.Exists("emails.txt"))
            {
                string[] osszes = File.ReadAllLines("emails.txt");
                foreach (var item in domains)
                {
                    listBox1.Items.Add($"{item.Key}:");
                    foreach (var item1 in osszes)
                    {
                        if (item1.Contains(item.Value))
                        {
                            listBox1.Items.Add(item1);
                        }
                    }
                    listBox1.Items.Add("");
                }
            }
            listBox1.Items.Add("Új címek:");

            comboBox1.Items.AddRange(domains.Keys.ToArray());

            if (comboBox1.Items.Count > 0)
            {
                comboBox1.SelectedIndex = 0;
            }
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;

            textBox3.KeyDown += new KeyEventHandler(textbox3_KeyDown);

        }
        private void button1_Click(object sender, EventArgs e)
        {
            List<string> normalized_names = new List<string>();

            normalized_names.Add(Stringing.NormalizeWord(textBox1.Text));

            foreach (var item in textBox2.Text.Split(' '))
            {
                normalized_names.Add(Stringing.NormalizeWord(item));
            }

            string email = normalized_names[0];
            for (int i = 1; i < normalized_names.Count; i++)
            {
                email += $".{normalized_names[i]}";
            }

            domains.TryGetValue(comboBox1.Text.ToString(), out string domain);
            email += $"@{domain}";
            textBox3.Text = email; 
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string new_email = $"{textBox1.Text} {textBox2.Text} : {textBox3.Text}";
            if (listBox1.Items.Contains(new_email))
            {
                MessageBox.Show("Ilyen e-mail cím már létezik");
                button2.Enabled = true;
                button3.Enabled = true;
                return;
            }
            if (textBox3.Text=="")
            {
                MessageBox.Show("Nincs létrehozott e-mail cím!");
                return;
            }
            listBox1.Items.Add(new_email);
            textBox3.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Count>0)
                File.WriteAllLines("emails.txt", listBox1.Items.Cast<string>().ToArray());
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int i=0;
            while (listBox1.Items.Cast<string>().Any(item => item.Contains(textBox3.Text)))
            {
                textBox3.Text = textBox3.Text.ToString().Insert(textBox3.Text.ToString().IndexOf('@'), i.ToString());
                i++;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox3.Enabled = true;
            
        }
        private void textbox3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode==Keys.Enter)
            {
                textBox3.Enabled=false;
                e.SuppressKeyPress = true;
                e.Handled = true;
            }
        }
    }
}
