using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class ChatForm : Form
    {
        string userName;
        Socket socket;
        Socket clientSocket;
        Thread Thread = null;
        bool activitithread = true;
        Queue<Message> messages = new Queue<Message>();

        public ChatForm()
        {
            InitializeComponent();
        }
        public void CreateSocket(string userName, string ip, int port)
        {
            this.userName = userName;
            IPAddress iPAddress = IPAddress.Parse(ip);
            IPEndPoint iPEndPoint = new IPEndPoint(iPAddress, port);

            socket = new Socket(SocketType.Stream, ProtocolType.Tcp);
            socket.Bind(iPEndPoint);
            socket.Listen(1);
            clientSocket = socket.Accept();
          
            this.Thread = new Thread(threadMrthod);
            Thread.Start();
            timer1.Start();
        }
        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void ChatForm_Load(object sender, EventArgs e)
        {

        }

        private void ChatForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            timer1.Stop();
            activitithread = false;
            // receivedThread.suspend();

            if (socket != null)
            {
                socket.Close();

            }
            if (clientSocket != null)
            {
                clientSocket.Close();
            }
        }

        private void buttonSend_Click(object sender, EventArgs e)
        {
            Message message = new Message(userName, DateTime.Now, TypeMessage.common, textBox1.Text);
            messages.Enqueue(message);
            string msgJSON = JsonConvert.SerializeObject(message);
            byte[] buffer = new byte[1024];
            buffer = Encoding.
                UTF8.GetBytes(msgJSON);

            if (clientSocket == null)
            {
                socket.Send(buffer);

            }
            else
            {
                clientSocket.Send(buffer);
            }
            textBox1.Text = "";
             //   timer1.Start();
            }
        

        public void ConnectSocket(string userName, string ip, int port)
        {
            this.userName = userName;
            IPAddress iPAddress = IPAddress.Parse(ip);
            IPEndPoint ipEndPoint =
                new IPEndPoint(iPAddress, port);
            socket = new Socket(SocketType.Stream, ProtocolType.Tcp);
            socket.Connect(ipEndPoint);
           // timer1.Start();
            this.Thread = new Thread(threadMrthod);
            Thread.Start();
            timer1.Start();
        }

        private void threadMrthod()
        {
            while (activitithread)
            {
                ReceiveFormSocket();

            }

        }
        private void ReceiveFormSocket()
        {
            byte[] buffer = new byte[1024];
            string msgJSON = string.Empty;

            if (clientSocket == null)
            {
                if (socket.Available > 0)
                {
                    socket.Receive(buffer);
                    msgJSON = Encoding.UTF8.GetString(buffer);
                }

            }
            else
            {
                if (clientSocket.Available > 0)
                {
                    clientSocket.Receive(buffer);
                    msgJSON = Encoding.UTF8.GetString(buffer);
                }


            }
            if (msgJSON != string.Empty)
            {
                Message msg = JsonConvert.DeserializeObject<Message>(msgJSON);
                messages.Enqueue(msg);
                //timer1.Start();
                //richTextBox1.AppendText(msgJSON);
                //richTextBox1.AppendText(Environment.NewLine);
            }
        }
        private void timer1_Tick(object sender, EventArgs e)

        {
            if (messages.Count > 0)
            {
                Message msg = messages.Dequeue();
                string dateStr = msg.dateTime.ToShortTimeString();
                richTextBox1.AppendText($"{dateStr} {msg.Name} {msg.texte}");
                richTextBox1.AppendText(Environment.NewLine);
            }

        }
    }
}
