using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Collections.Generic;

namespace ServerApp
{
    class Program
    {
        static Dictionary<string, Dictionary<string, int>> collection =
            new Dictionary<string, Dictionary<string, int>>()
            {
                {"SetA", new Dictionary<string,int>{{"One",1},{"Two",2}}},
                {"SetB", new Dictionary<string,int>{{"Three",3},{"Four",4}}},
                {"SetC", new Dictionary<string,int>{{"Five",5},{"Six",6}}},
                {"SetD", new Dictionary<string,int>{{"Seven",7},{"Eight",8}}},
                {"SetE", new Dictionary<string,int>{{"Nine",9},{"Ten",10}}}
            };

        static void Main()
        {
            TcpListener listener = new TcpListener(IPAddress.Any, 9000);
            listener.Start();
            Console.WriteLine("Server started...");

            while (true)
            {
                TcpClient client = listener.AcceptTcpClient();
                new Thread(() => Handle(client)).Start();
            }
        }

        static string Encrypt(string s) => Convert.ToBase64String(Encoding.UTF8.GetBytes(s));
        static string Decrypt(string s) => Encoding.UTF8.GetString(Convert.FromBase64String(s));

        static void Handle(TcpClient client)
        {
            NetworkStream ns = client.GetStream();
            byte[] buffer = new byte[1024];
            int read = ns.Read(buffer,0,buffer.Length);
            string enc = Encoding.UTF8.GetString(buffer,0,read);
            string text = Decrypt(enc);

            string[] parts = text.Split('-');
            if(parts.Length!=2 || 
               !collection.ContainsKey(parts[0]) ||
               !collection[parts[0]].ContainsKey(parts[1]))
            {
                Send("EMPTY",ns);
                client.Close();
                return;
            }

            int n = collection[parts[0]][parts[1]];

            for(int i=0;i<n;i++)
            {
                string msg = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                Send(msg,ns);
                Thread.Sleep(1000);
            }

           // client.Close();
        }

        static void Send(string msg, NetworkStream ns)
        {
            string enc = Encrypt(msg) + "\n";   
            byte[] data = Encoding.UTF8.GetBytes(enc);
            ns.Write(data, 0, data.Length);
        }
    }
}
