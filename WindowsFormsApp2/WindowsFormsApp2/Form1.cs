using System;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class FormChatApp : Form
    {
        public FormChatApp()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBoxPort_TextChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                buttonConected.Text = "Connect";
                Text = "Client chat";
               
            }
            else
            {
                buttonConected.Text = "Create";
                Text = "Server chat";
            }
        }

        private void buttonConected_Click(object sender, EventArgs e)
        {
            ChatForm chatForm = null;
            panel1.Visible = false;
            try
            {
                chatForm = new ChatForm();
                if (radioButton1.Checked)
                {
                    label1.Text = "Connecte to server";
                    panel1.Visible = true;
                    label1.Refresh();
                    chatForm.ConnectSocket(textBoxName.Text, textBoxIPAddress.Text,
                        int.Parse(textBoxPort.Text));

                    label1.Refresh();

                 //   chatForm.ShowDialog();
                }
                else
                {
                    label1.Text = "Wait for clients connection";
                    panel1.Visible = true;
                    label1.Refresh();
                    chatForm.CreateSocket(textBoxName.Text, textBoxIPAddress.Text,
                        int.Parse(textBoxPort.Text));
                 //   chatForm.ShowDialog();
                }


                chatForm.ShowDialog();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

            }
            finally
            {
                chatForm.Close();
            }
        }

        private void textBoxName_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxIPAddress_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
