using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PointofSales
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void AddItem(string itemName, int qty, decimal price)
        {
            decimal total = qty * price;
            dataGridView1.Rows.Add(itemName, qty, price, total);
            UpdateTotal();
        }
        private void UpdateTotal()
        {
            decimal grandTotal = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["colTotal"].Value != null)
                    grandTotal += Convert.ToDecimal(row.Cells["colTotal"].Value);
            }
            label1.Text = $"Total: ₱{grandTotal:F2}";
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void btnBurger_Click(object sender, EventArgs e)
        {
            AddItem("Burger", 1, 89.00m);
        }

        private void btnPizza_Click(object sender, EventArgs e)
        {
            AddItem("Pizza", 1, 120.00m);
        }

        private void btnCoffee_Click(object sender, EventArgs e)
        {
            AddItem("Coffee", 1, 65.00m);
        }

        private void btnSoup_Click(object sender, EventArgs e)
        {
            AddItem("Sinigang na Gummy worm", 1, 150.00m);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            label1.Text = "Total: ₱0.00";
            txtCash.Text = string.Empty;
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            decimal grandTotal = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["colTotal"].Value != null)
                    grandTotal += Convert.ToDecimal(row.Cells["colTotal"].Value);
            }

            if (decimal.TryParse(txtCash.Text, out decimal cash))
            {
                if (cash >= grandTotal)
                {
                    decimal change = cash - grandTotal;

                    string receipt =
                        "★ 9 Eleven Receipt ★\n" +
                        "Quezon City, Metro Manila\n" +
                        "----------------------------\n" +
                        $"Total:      ₱{grandTotal:F2}\n" +
                        $"Cash:       ₱{cash:F2}\n" +
                        $"Change:     ₱{change:F2}\n" +
                        "----------------------------\n" +
                        "Thank you for your purchase!\n" +
                        "Drive safe and come again.";
                        MessageBox.Show(receipt, "Receipt", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Insufficient cash provided.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid cash amount.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblChange_Click(object sender, EventArgs e)
        {

        }
    }
}
