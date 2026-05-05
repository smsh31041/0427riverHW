namespace _0427riverHW
{
    public partial class Form1 : Form
    {
        private List<string> _leftList;
        private List<string> _rightList;
        public Form1()
        {
            InitializeComponent();
            CreateList();
            Selection_Mode();
            UpdateDisplay();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void CreateList()
        {
            _leftList = new List<string>
            {
                "農夫","狼","羊","菜"
            };
            _rightList = new List<string>();
        }

        private void Selection_Mode()
        {
            listBox1.SelectionMode = SelectionMode.One;
            listBox2.SelectionMode = SelectionMode.One;
        }

        private void UpdateDisplay()
        {
            listBox1.DataSource = null;
            listBox2.DataSource = null;
            listBox1.DataSource = _leftList;
            listBox2.DataSource = _rightList;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 檢查農夫是否在左邊
            if (!_leftList.Contains("農夫")) return;

            // 1. 移動農夫
            _leftList.Remove("農夫");
            _rightList.Add("農夫");

            // 2. 檢查有沒有選其他要帶的東西 (狼/羊/菜)
            if (listBox1.SelectedItem != null && (string)listBox1.SelectedItem != "農夫")
            {
                string item = (string)listBox1.SelectedItem;
                _leftList.Remove(item);
                _rightList.Add(item);
            }

            UpdateDisplay();
            CheckRules(); // 移動完馬上請裁判檢查
        }
        

        private void button2_Click(object sender, EventArgs e)
        {
            // 檢查農夫是否在右邊
            if (!_rightList.Contains("農夫")) return;

            // 1. 移動農夫
            _rightList.Remove("農夫");
            _leftList.Add("農夫");

            // 2. 檢查有沒有選其他要帶的東西
            if (listBox2.SelectedItem != null && (string)listBox2.SelectedItem != "農夫")
            {
                string item = (string)listBox2.SelectedItem;
                _rightList.Remove(item);
                _leftList.Add(item);
            }

            UpdateDisplay();
            CheckRules();
        }

        private void CheckRules()
        {
            // 檢查左岸：如果農夫不在左邊
            if (!_leftList.Contains("農夫"))
            {
                // 狼羊同在 或 羊菜同在
                if ((_leftList.Contains("狼") && _leftList.Contains("羊")) ||
                    (_leftList.Contains("羊") && _leftList.Contains("菜")))
                {
                    MessageBox.Show("遊戲結束：左岸失敗！");
                    this.Enabled = false; // 凍結視窗，結束遊戲
                }
            }

            // 檢查右岸：如果農夫不在右邊
            if (!_rightList.Contains("農夫"))
            {
                if ((_rightList.Contains("狼") && _rightList.Contains("羊")) ||
                    (_rightList.Contains("羊") && _rightList.Contains("菜")))
                {
                    MessageBox.Show("遊戲結束：右岸失敗");
                    this.Enabled = false;
                }
            }

            // 勝利條件
            if (_rightList.Count == 4)
            {
                MessageBox.Show("恭喜成功渡河");
                this.Enabled = false;
            }
        }
    }
}
