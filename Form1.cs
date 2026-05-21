using System;
using System.Threading;
using System.Windows.Forms;

namespace Lab10_Chubykalo
{
    public partial class Form1 : Form
    {
        // Оголошуємо 3 потоки
        private Thread thread1;
        private Thread thread2;
        private Thread thread3;

        // Безпечні прапорці для зупинки потоків
        private bool isRunning1 = false;
        private bool isRunning2 = false;
        private bool isRunning3 = false;

        private Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        // Безпечний метод для виведення тексту з інших потоків у RichTextBox
        private void SafeLog(RichTextBox rtb, string text)
        {
            if (rtb.InvokeRequired)
            {
                rtb.Invoke(new Action(() => {
                    rtb.AppendText(text + Environment.NewLine);
                    rtb.ScrollToCaret();
                }));
            }
            else
            {
                rtb.AppendText(text + Environment.NewLine);
                rtb.ScrollToCaret();
            }
        }

        // ==========================================
        // МЕТОД 1: Блоковий алгоритм MMB
        // ==========================================
        private void Method1_MMB()
        {
            while (isRunning1)
            {
                int dataBlock = rnd.Next(1000, 9999);
                int key = 3456;
                // Математична симуляція модульного множення (основа MMB)
                int encrypted = (dataBlock * key) % 0xFFFF;

                SafeLog(rtb1, $"[MMB] Блок {dataBlock} -> Зашифровано: {encrypted:X4}");
                Thread.Sleep(500); // Затримка, щоб ми встигали бачити результат
            }
            SafeLog(rtb1, "--- ПОТОК 1 ЗУПИНЕНО ---");
        }

        // ==========================================
        // МЕТОД 2: Хеш-функція AR
        // ==========================================
        private void Method2_ARHash()
        {
            while (isRunning2)
            {
                string input = "Дані_" + rnd.Next(10, 99);
                // Проста симуляція хешування (XOR та зсув)
                int hash = 0;
                foreach (char c in input)
                {
                    hash = (hash << 5) - hash + c;
                }

                SafeLog(rtb2, $"[AR Hash] Вхід: {input} | Хеш: {Math.Abs(hash):X8}");
                Thread.Sleep(400);
            }
            SafeLog(rtb2, "--- ПОТОК 2 ЗУПИНЕНО ---");
        }

        // ==========================================
        // МЕТОД 3: Генератор Плеса
        // ==========================================
        private void Method3_Pless()
        {
            while (isRunning3)
            {
                // Симуляція генератора Плеса (використовує комбінацію регістрів зсуву)
                int lfsr1 = rnd.Next(1, 255);
                int lfsr2 = rnd.Next(1, 255);
                int output = (lfsr1 ^ lfsr2) & 0xFF; // XOR комбінування

                string bitString = Convert.ToString(output, 2).PadLeft(8, '0');
                SafeLog(rtb3, $"[Плес Gen] Згенеровано біти: {bitString}");
                Thread.Sleep(300);
            }
            SafeLog(rtb3, "--- ПОТОК 3 ЗУПИНЕНО ---");
        }

        // ==========================================
        // КЕРУВАННЯ ПОТОКАМИ (КНОПКИ)
        // ==========================================

        private void btnStart1_Click(object sender, EventArgs e)
        {
            if (!isRunning1)
            {
                isRunning1 = true;
                thread1 = new Thread(new ThreadStart(Method1_MMB));
                thread1.IsBackground = true;
                thread1.Start();
            }
        }

        private void btnStop1_Click(object sender, EventArgs e) { isRunning1 = false; }

        private void btnStart2_Click(object sender, EventArgs e)
        {
            if (!isRunning2)
            {
                isRunning2 = true;
                thread2 = new Thread(new ThreadStart(Method2_ARHash));
                thread2.IsBackground = true;
                thread2.Start();
            }
        }

        private void btnStop2_Click(object sender, EventArgs e) { isRunning2 = false; }

        private void btnStart3_Click(object sender, EventArgs e)
        {
            if (!isRunning3)
            {
                isRunning3 = true;
                thread3 = new Thread(new ThreadStart(Method3_Pless));
                thread3.IsBackground = true;
                thread3.Start();
            }
        }

        private void btnStop3_Click(object sender, EventArgs e) { isRunning3 = false; }

        private void btnStartAll_Click(object sender, EventArgs e)
        {
            btnStart1_Click(sender, e);
            btnStart2_Click(sender, e);
            btnStart3_Click(sender, e);
        }

        private void btnStopAll_Click(object sender, EventArgs e)
        {
            isRunning1 = false;
            isRunning2 = false;
            isRunning3 = false;
        }

        // Зупиняємо всі потоки при закритті форми, щоб програма не зависла в диспетчері задач
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            isRunning1 = false;
            isRunning2 = false;
            isRunning3 = false;
        }
    }
}