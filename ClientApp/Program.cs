using System;
using System.Net.Sockets;
using System.Text;

namespace ClientApp
{
    class Program
    {
        //git
        static void Main()
        {
            Console.Write("Enter input (e.g. SetA-Two): ");
            string input = Console.ReadLine();

            TcpClient client = new TcpClient("127.0.0.1", 9000);
            NetworkStream ns = client.GetStream();

            string enc = Encrypt(input);
            byte[] data = Encoding.UTF8.GetBytes(enc);
            ns.Write(data,0,data.Length);
            int read;

            byte[] buffer = new byte[1024];
            StringBuilder sb = new StringBuilder();

            while ((read = ns.Read(buffer, 0, buffer.Length)) > 0)
            {
                sb.Append(Encoding.UTF8.GetString(buffer, 0, read));

                string dataStr = sb.ToString();

                int idx;
                while ((idx = dataStr.IndexOf("\n")) >= 0)
                {
                    string oneMsg = dataStr.Substring(0, idx).Trim();
                    dataStr = dataStr.Substring(idx + 1);
                    sb.Clear();
                    sb.Append(dataStr);

                    string resp = Decrypt(oneMsg);
                    Console.WriteLine(resp);
                }
            }
            client.Close();
        }

        static string Encrypt(string s) => Convert.ToBase64String(Encoding.UTF8.GetBytes(s));
        static string Decrypt(string s) => Encoding.UTF8.GetString(Convert.FromBase64String(s));
    }
}
