using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text;
using System.Text.Json;

namespace WinFormsApp3
{
    public partial class Form1 : Form
    {
        private HttpListener _httpListener;
        private bool _isRunning = false;
        private Thread _serverThread;

        public Form1()
        {

            InitializeComponent();
            
            ApplyMigrations();
            
            SeedDatabase();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (_isRunning) return;

            _httpListener = new HttpListener();
           
            _httpListener.Prefixes.Add("http://localhost:8080/");
            _httpListener.Start();

            _isRunning = true;
            Log("Сервер запущено на http://localhost:8080/");

           
            _serverThread = new Thread(HandleIncomingConnections);
            _serverThread.IsBackground = true;
            _serverThread.Start();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            _isRunning = false;
            _httpListener?.Stop();
            Log("Сервер зупинено.");
        }
        private async void HandleIncomingConnections()
        {
            while (_isRunning)
            {
                try
                {
                   
                    var context = await _httpListener.GetContextAsync();
                    var req = context.Request;
                    var resp = context.Response;

                    Log($"Запит: {req.HttpMethod} {req.Url}");

                   
                    if (req.Url.AbsolutePath == "/users" && req.HttpMethod == "GET")
                    {
                       
                        using (var db = new AppDbContext())
                        {
                            var users = db.Users.ToList();

                            
                            string jsonResponse = JsonSerializer.Serialize(users);
                            byte[] data = Encoding.UTF8.GetBytes(jsonResponse);

                            resp.ContentType = "application/json";
                            resp.ContentEncoding = Encoding.UTF8;
                            resp.ContentLength64 = data.LongLength;

                            await resp.OutputStream.WriteAsync(data, 0, data.Length);
                        }
                    }
                    else
                    {
                       
                        byte[] data = Encoding.UTF8.GetBytes("Not Found");
                        resp.StatusCode = 404;
                        await resp.OutputStream.WriteAsync(data, 0, data.Length);
                    }

                    resp.Close();
                }
                catch (HttpListenerException)
                {
                   
                }
                catch (Exception ex)
                {
                    Log("Помилка: " + ex.Message);
                }
            }
        }

        
        private void ApplyMigrations()
        {
            using (var db = new AppDbContext())
            {
               
                db.Database.Migrate();
            }
        }

        
        private void SeedDatabase()
        {
            using (var db = new AppDbContext())
            {
                if (!db.Users.Any())
                {
                    db.Users.Add(new User { Name = "Ivan", Email = "ivan@test.com" });
                    db.Users.Add(new User { Name = "Maria", Email = "maria@test.com" });
                    db.SaveChanges();
                }
            }
        }

        
        private void Log(string message)
        {
            if (textBox1.InvokeRequired)
            {
                textBox1.Invoke(new Action<string>(Log), message);
            }
            else
            {
                textBox1.AppendText($"[{DateTime.Now:T}] {message}{Environment.NewLine}");
            }
        }
    }
}
