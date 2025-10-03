using System.IO; // Added for 'Stream' type
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace EntryToNetwork_2._0
{
    internal class Program
    {
        private const int _port = 1234;
        private const string _serverIp = "10.2.206.67";

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            TcpClient client = null;
            NetworkStream stream = null;

            string login = "";

            string b = "1";

            Console.Write("Введіть логін: ");
            login = Console.ReadLine();

            while (true)
            {
                Console.WriteLine("1.Підключитись до сервера\n2.Змінити логін\n3.Вийти");
                b = Console.ReadLine();

                if (b == "1")
                {

                    try
                    {
                        client = new TcpClient();
                        IPAddress serverAddress = IPAddress.Parse(_serverIp);
                        client.Connect(new IPEndPoint(serverAddress, _port));

                        stream = client.GetStream();
                        Console.WriteLine("*** EXCELLENT CONNECTION ***");

                        try
                        {
                            byte[] msg = Encoding.UTF8.GetBytes($"Клієнт: {login}");
                            stream.Write(msg, 0, msg.Length);

                            byte[] buf = new byte[1024];
                            int bytesRead = stream.Read(buf, 0, buf.Length);
                            string answer = Encoding.UTF8.GetString(buf, 0, bytesRead);
                            Console.WriteLine($"Цитата: {answer}");

                            while (true)
                            {
                                string a;
                                Console.WriteLine($"1.Запросити цитату\n2.Відключиться від серверу");

                                a = Console.ReadLine();

                                if (a == "1")
                                {
                                    msg = Encoding.UTF8.GetBytes("quote");
                                    stream.Write(msg, 0, msg.Length);

                                    buf = new byte[1024];
                                    bytesRead = stream.Read(buf, 0, buf.Length);
                                    answer = Encoding.UTF8.GetString(buf, 0, bytesRead);
                                    Console.WriteLine($"Цитата: {answer}");
                                }
                                else if (a == "2")
                                {
                                    break;
                                }

                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Error during communication: " + ex.Message);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Connection error: " + ex.Message);
                    }
                    finally
                    {
                        stream?.Close();
                        client?.Close();
                    }
                }
                else if (b == "2")
                {
                    Console.Write("Введіть логін: ");
                    login = Console.ReadLine();
                }
                else if (b == "3")
                {
                    break;
                }
            }
        }
    }
}


//    using System.Diagnostics;
//using System.Net;
//using System.Net.Sockets;
//using System.Text;
//
//namespace Server_cl5
//    {
//        internal class Program
//        {
//
//            private const int _port = 1234;
//            private const string _serverIp = "10.2.206.67";
//            private const string _appname = "cl5Server";
//
//            static void Main(string[] args)
//            {
//                AddFirewallRule(_port, _appname);
//
//                IPAddress ip = IPAddress.Parse(_serverIp);
//                IPEndPoint ep = new IPEndPoint(ip, _port);
//                TcpListener listener = new TcpListener(ep);
//
//                listener.Start();
//                Console.WriteLine("*** SERVER START WORKING ***");
//
//                TcpClient client = listener.AcceptTcpClient();
//                Console.WriteLine("*** CLIENT IS CONNECTED ***");
//                DateTime clientDateConnect = DateTime.Now;
//
//                NetworkStream stream = client.GetStream();
//                try
//                {
//                    byte[] buf = new byte[1024];
//                    int bytesRead = stream.Read(buf, 0, buf.Length);
//                    string message = Encoding.UTF8.GetString(buf, 0, bytesRead);
//
//                    string response = "HELLO FROM SERVER";
//                    byte[] bytes = Encoding.UTF8.GetBytes(response);
//                    stream.Write(bytes, 0, bytes.Length);
//                }
//                catch (Exception ex)
//                {
//                    Console.WriteLine(ex.Message);
//                }
//                finally
//                {
//                    stream.Close();
//                    client.Close();
//                    Console.WriteLine("*** CLIENT IS DISCONNECTED ***");
//                }
//            }
//
//            public static void AddFirewallRule(int port, string appName)
//            {
//                // Команда для добавления входящего правила для TCP порта
//                string arguments = $"advfirewall firewall add rule name=\"{appName}\" dir=in action=allow protocol=TCP localport={port}";
//
//                var process = new Process
//                {
//                    StartInfo = new ProcessStartInfo
//                    {
//                        FileName = "netsh",
//                        Arguments = arguments,
//                        UseShellExecute = false,
//                        CreateNoWindow = true
//                    }
//                };
//
//                // Эту команду нужно запускать с правами Администратора!
//                process.Start();
//                process.WaitForExit();
//            }
//        }
//    }