using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace объод_графа
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int[,] from_to = new int[,]
        {
            {1, 3},
            {2, 4},
            {3, 1},
            {3, 5},
            {3, 9},
            {4, 2},
            {4, 7},
            {5, 3},
            {5, 9},
            {5, 10},
            {6, 11},
            {6, 12},
            {6, 22},
            {7, 4},
            {7, 13},
            {7, 14},
            {8, 15},
            {8, 16},
            {8, 20},
            {8, 21},
            {9, 3},
            {9, 5},
            {10, 5},
            {10, 19},
            {11, 6},
            {11, 21},
            {11, 22},
            {12, 6},
            {12, 18},
            {12, 22},
            {13, 7},
            {13, 19},
            {13, 22},
            {14, 7},
            {14, 21},
            {14, 22},
            {15, 8},
            {15, 17},
            {15, 18},
            {16, 8},
            {16, 19},
            {16, 20},
            {17, 15},
            {17, 18},
            {17, 20},
            {18, 12},
            {18, 15},
            {18, 17},
            {19, 10},
            {19, 13},
            {19, 16},
            {19, 20},
            {20, 8},
            {20, 16},
            {20, 17},
            {20, 19},
            {21, 8},
            {21, 11},
            {21, 14},
            {22, 6},
            {22, 11},
            {22, 12},
            {22, 13},
            {22, 14}
        };

        int v, k = 1;
        int[] days = new int[22];
        int[] pred = new int[22];

        private void Form1_Load(object sender, EventArgs e)
        {
            button3.Enabled = false;
            button2.Enabled = false;
            dataGridView1.RowCount = 22;
            dataGridView1.ColumnCount = 2;
            dataGridView1.ScrollBars = ScrollBars.None;
            dataGridView1.AutoResizeColumnHeadersHeight();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.DefaultCellStyle.Font = new Font("Arial", 9);
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 9);
            dataGridView1.RowHeadersDefaultCellStyle.Font = new Font("Arial", 9);

            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                dataGridView1.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }

            for (int i = 0; i < dataGridView1.ColumnCount; i++)
            {
                dataGridView1.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
                dataGridView1.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            dataGridView1.Columns[0].HeaderCell.Value = "№ дня";
            dataGridView1.Columns[1].HeaderCell.Value = "предыдущая вершина";

            dataGridView1.Width = dataGridView1.Columns.GetColumnsWidth(DataGridViewElementStates.Visible) + dataGridView1.RowHeadersWidth;
            dataGridView1.Height = dataGridView1.Rows.GetRowsHeight(DataGridViewElementStates.Visible) + dataGridView1.ColumnHeadersHeight;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.ReadOnly = true;
            button1.Enabled = false;
            button2.Enabled = true;
            button3.Enabled = true;
            v = int.Parse(textBox1.Text);
            days[v - 1] = k;
            pred[v - 1] = -1;
            textBox2.Text = v.ToString();


            for (int i = 0; i < dataGridView1.Rows.Count; i++) 
            {
                if (days[i] != 0) 
                {
                    dataGridView1.Rows[i].Cells[0].Value = days[i].ToString();
                }
            }

            dataGridView1.Rows[v - 1].Cells[1].Value = "-1";
            pictureBox1.Image = Image.FromFile($"C:images\\{v}.jpg");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = Image.FromFile($"images\\graph.jpg");
            button1.Enabled = true;
            button2.Enabled = false;
            button3.Enabled = false;
            k = 1;
            Array.Clear(days, 0, days.Length);
            Array.Clear(pred, 0, pred.Length);
            textBox1.Clear();
            textBox2.Clear();
            textBox1.ReadOnly = false;
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            dataGridView1.RowCount = 22;
            dataGridView1.ColumnCount = 2;
            dataGridView1.ScrollBars = ScrollBars.None;
            dataGridView1.AutoResizeColumnHeadersHeight();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.DefaultCellStyle.Font = new Font("Arial", 9);
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 9);
            dataGridView1.RowHeadersDefaultCellStyle.Font = new Font("Arial", 9);

            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                dataGridView1.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }

            for (int i = 0; i < dataGridView1.ColumnCount; i++)
            {
                dataGridView1.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
                dataGridView1.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            dataGridView1.Columns[0].HeaderCell.Value = "№ дня";
            dataGridView1.Columns[1].HeaderCell.Value = "предыдущая вершина";

            dataGridView1.Width = dataGridView1.Columns.GetColumnsWidth(DataGridViewElementStates.Visible) + dataGridView1.RowHeadersWidth;
            dataGridView1.Height = dataGridView1.Rows.GetRowsHeight(DataGridViewElementStates.Visible) + dataGridView1.ColumnHeadersHeight;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (k < 22)
            {
                k++;
                int c = 0;
                int count = 0;

                for (int i = 0; i < from_to.GetLength(0); i++) 
                {
                    if (from_to[i, 0] == v) 
                    {
                        count++;
                    }
                }


                for (int i = 0; i < from_to.GetLength(0); i++) 
                {
                    if (from_to[i, 0] == v) 
                    {
                        if (days[from_to[i, 1]-1] == 0)
                        {
                            days[from_to[i, 1]-1] = k;
                            int temp = v;
                            v = from_to[i, 1];
                            pred[v - 1] = temp;
                            break;
                        }
                        else 
                        {
                            c++;
                        }
                    }
                    
                }
                if (count == c)
                {
                    v = pred[v - 1];
                    k--;
                }
                textBox2.Text = v.ToString();
                pictureBox1.Image = Image.FromFile($"images\\{v}.jpg");
                
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    if (days[i] != 0)
                    {
                        dataGridView1.Rows[i].Cells[0].Value = days[i].ToString();
                        dataGridView1.Rows[i].Cells[1].Value = pred[i].ToString();
                    }
                }
                

                dataGridView1.Width = dataGridView1.Columns.GetColumnsWidth(DataGridViewElementStates.Visible) + dataGridView1.RowHeadersWidth;
                dataGridView1.Height = dataGridView1.Rows.GetRowsHeight(DataGridViewElementStates.Visible) + dataGridView1.ColumnHeadersHeight;
            }
            else 
            {
                button3.Enabled = false;
            }
        }
    }
}
