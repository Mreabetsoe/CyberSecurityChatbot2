using System;
using System.Collections.Generic;
using System.Windows;
using CyberSecurityChatbot2.Services;

namespace CyberSecurityChatbot2
{
    public partial class MainWindow : Window
    {
        private ChatbotService chatbot;
        private SentimentService sentiment;

        private Dictionary<string, string> memory;

        private string lastTopic = "";

        public MainWindow()
        {
            InitializeComponent();

            chatbot = new ChatbotService();
            sentiment = new SentimentService();

            memory = new Dictionary<string, string>();

            string greeting =
                "Hello! Welcome to the Cybersecurity Awareness Chatbot. What is your name?";

            txtChat.Text +=
                "Bot: " +
                greeting +
                "\n\n";

            
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMessage.Text))
                return;

            string userMessage =
                txtMessage.Text.Trim();

            string message =
                userMessage.ToLower();

            txtChat.Text +=
                "You: " +
                userMessage +
                "\n";

            string response = "";

            // Remember Name
            if (message.Contains("my name is"))
            {
                string name =
                    userMessage
                    .Replace("my name is", "")
                    .Trim();

                memory["name"] = name;

                response =
                    "Nice to meet you " +
                    name +
                    "! I will remember your name.";
            }

            // Greetings
            else if (message =="hi" ||
                     message =="hello" ||
                     message == "hey")
            {
                string name =
                    memory.ContainsKey("name")
                    ? memory["name"]
                    : "friend";

                response =
                    "Hello " +
                    name +
                    "! How can I help you stay safe online?";
            }

            // Advice + memory recall
            else if (message.Contains("advice"))
            {
                string name =
                    memory.ContainsKey("name")
                    ? memory["name"]
                    : "friend";

                response =
                    name +
                    ", remember to use strong passwords and avoid suspicious links.";
            }

            // Sentiment Detection
            else
            {
                string mood =
                    sentiment.DetectSentiment(message);

                if (mood == "happy")
                {
                    response =
                        "I'm glad you're happy today!";
                }
                else if (mood == "sad")
                {
                    response =
                        "I'm sorry you're feeling sad.";
                }
                else if (mood == "stressed")
                {
                    response =
                        "You sound stressed. Take a break.";
                }
                else
                {
                    response =
                        chatbot.GetResponse(message);
                }
            }

            txtChat.Text +=
                "Bot: " +
                response +
                "\n\n";



            txtMessage.Clear();
            txtChat.ScrollToEnd();
        }
    }
}