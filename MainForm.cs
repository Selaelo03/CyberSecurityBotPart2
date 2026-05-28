using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;
using System.IO;

namespace CyberSecurityBotPart2
{
    public partial class MainForm : Form
    {
        Random random = new Random();
        string favoriteTopic = "";
        Dictionary<string, string[]> responses =
            new Dictionary<string, string[]>
        {
    {
        "password",
        new string[]
        {
            "Use strong passwords with symbols.",
            "Avoid using your name in passwords.",
            "Use different passwords for each account."
        }
    },

    {
        "phishing",
        new string[]
        {
            "Never click suspicious links.",
            "Check email addresses carefully.",
            "Phishing scams often create urgency."
        }
    },

    {
        "privacy",
        new string[]
        {
            "Avoid sharing personal information online.",
            "Review privacy settings regularly.",
            "Use two-factor authentication."
        }
    },

    {
        "scam",
        new string[]
        {
            "Be careful of online scams.",
            "Never send money to unknown people.",
            "Scammers often pretend to be trusted companies."
        }
    }
,

{
    "vpn",
    new string[]
    {
        "A VPN helps protect your online privacy.",
        "VPNs encrypt your internet connection.",
        "Using a VPN is safer on public Wi-Fi."
    }
},

{
    "malware",
    new string[]
    {
        "Install antivirus software to protect against malware.",
        "Avoid downloading files from unknown websites.",
        "Keep your software updated to reduce malware risks."
    }
},

{
    "2fa",
    new string[]
    {
        "Two-factor authentication improves account security.",
        "2FA adds an extra layer of protection.",
        "Enable 2FA on important accounts whenever possible."
    }
}
        };
        private void PlayGreeting()
        {
            try
            {
                string path =
                    Path.Combine(Application.StartupPath, "greeting.wav");

                if (File.Exists(path))
                {
                    SoundPlayer player = new SoundPlayer(path);
                    player.Play();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Audio error: " + ex.Message);
            }
        }
        public MainForm()
        {
            InitializeComponent();
            rtbChat.AppendText(
    "Bot: Welcome to the Cybersecurity Awareness Bot!"
    + Environment.NewLine);

            rtbChat.AppendText(
                "Bot: Ask me about passwords, phishing, scams, or privacy."
                + Environment.NewLine + Environment.NewLine);
            PlayGreeting();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            rtbChat.Clear();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void rtbChat_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            
            string userInput = txtUserInput.Text.ToLower();

            if (string.IsNullOrWhiteSpace(userInput))
            {
                MessageBox.Show("Please enter a message.");
                return;
            }

            rtbChat.AppendText(
    "[" + DateTime.Now.ToShortTimeString() + "] You: "
    + userInput
    + Environment.NewLine);
            if (userInput.Contains("my favorite topic is"))
            {
                favoriteTopic = userInput.Replace("my favorite topic is", "").Trim();

                rtbChat.AppendText(
                    "Bot: I will remember that your favorite topic is "
                    + favoriteTopic +
                    Environment.NewLine + Environment.NewLine);

                txtUserInput.Clear();
                return;
            }

            if (userInput.Contains("favorite topic"))
            {
                if (favoriteTopic != "")
                {
                    rtbChat.AppendText(
                        "Bot: Earlier you mentioned that your favorite topic is "
                        + favoriteTopic +
                        Environment.NewLine + Environment.NewLine);
                }
                else
                {
                    rtbChat.AppendText(
                        "Bot: You have not told me your favorite topic yet."
                        + Environment.NewLine + Environment.NewLine);
                }

                txtUserInput.Clear();
                return;
            }
            if (userInput.Contains("stressed") ||
    userInput.Contains("sad") ||
    userInput.Contains("worried"))
            {
                rtbChat.AppendText(
                    "Bot: I'm sorry you're feeling that way. Remember to stay safe online and take breaks."
                    + Environment.NewLine + Environment.NewLine);

                txtUserInput.Clear();
                return;
            }

            if (userInput.Contains("happy") ||
                userInput.Contains("excited"))
            {
                rtbChat.AppendText(
                    "Bot: That's great to hear! Keep staying positive and cyber safe."
                    + Environment.NewLine + Environment.NewLine);

                txtUserInput.Clear();
                return;
            }
            bool found = false;

            foreach (var keyword in responses.Keys)
            {
                if (userInput.Contains(keyword))
                {
                    string[] possibleResponses = responses[keyword];

                    string response =
                        possibleResponses[random.Next(possibleResponses.Length)];

                    rtbChat.AppendText("Bot: " + response + Environment.NewLine + Environment.NewLine);

                    found = true;
                    break;
                }
            }

            if (!found)
            {
                rtbChat.AppendText(
                    "Bot: I do not understand. Try asking about passwords, scams, phishing, or privacy."
                    + Environment.NewLine + Environment.NewLine);
            }

            txtUserInput.Clear();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
