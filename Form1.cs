namespace WinFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string msg;
        int total1 = 0;
        int[] sum1=new int[4] {5,6,8,6};
        int[] sum2 = new int[3] {5,8,10};
        private void Form1_Load(object sender, EventArgs e)
        {
            string[] name = new string[] { "紅茶", "綠茶", "奶茶", "冬瓜茶" };
            string[] size = new string[] { "小杯", "中杯", "大杯" };
            label1.Text = "數量";
            button1.Text = "添加";
            button2.Text = "清除";
            button3.Text = "統計";
            groupBox1.Text = "小料";
            checkBox1.Text = "珍珠";
            checkBox2.Text = "耶果";
            checkBox3.Text = "芋泥";
            comboBox1.Items.AddRange(name);
            comboBox2.Items.AddRange(size);
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
            textBox1.Text = "1";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int sum = 0,total=0;
            string s = "";
            if (checkBox1.Checked == true)
            {
                s += checkBox1.Text ;
            }
            if (checkBox2.Checked == true)
            {
                s += checkBox2.Text ;
            }
            if (checkBox3.Checked == true)
            {
                s += checkBox3.Text   ;
            }
            sum = sum1[comboBox1.SelectedIndex] * sum2[comboBox2.SelectedIndex];
            total=sum* Convert.ToInt32(textBox1.Text);
            listBox1.Items.Add($"{comboBox1.Text} {comboBox2.Text} {s} {textBox1.Text} 杯");
            msg += $"{comboBox1.Text} {comboBox2.Text} {s} {sum}元 {textBox1.Text} 杯 共{total}元\n";
            total1 += total;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            msg = "";
            total1 = 0;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            msg += $"共計{total1}元";
            MessageBox.Show(msg, "統計");
        }
    }
}
