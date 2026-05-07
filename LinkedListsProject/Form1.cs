using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Linq;

namespace LinkedListsProject
{
    public partial class Form1 : Form
    {
        DoublyLinkedList<string> myDataList = new DoublyLinkedList<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtInput.Text))
            {
                myDataList.AddOrdered(txtInput.Text.Trim());
                UpdateDisplay();
                txtInput.Clear();
                txtInput.Focus();
            }
        }

        private void btnShowBackward_Click(object sender, EventArgs e)
        {
            lstDisplay.Items.Clear();
            Node<string> curr = myDataList.Tail;
            while (curr != null)
            {
                lstDisplay.Items.Add(curr.Data);
                curr = curr.Previous;
            }
        }

        private void btnSortDescending_Click(object sender, EventArgs e)
        {
            myDataList.SortDescending();
            UpdateDisplay();
        }

        private void btnShowMode_Click(object sender, EventArgs e)
        {
            var modes = myDataList.GetModes();
            if (modes.Count > 0)
            {
                string msg = modes.Count > 1 ? "The modes are: " : "The mode is: ";
                MessageBox.Show(msg + string.Join(", ", modes), "Mode Result");
            }
            else
            {
                MessageBox.Show("The list is empty", "Notice");
            }
        }

        private void btnExists_Click(object sender, EventArgs e)
        {
            string val = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(val)) return;
            MessageBox.Show(myDataList.Exists(val) ? $"The value {val} exists." : $"The value {val} does not exist.");
        }

        private void btnRemoveSelected_Click(object sender, EventArgs e)
        {
            if (lstDisplay.SelectedIndex != -1)
            {
                string selectedText = lstDisplay.GetItemText(lstDisplay.SelectedItem);
                myDataList.RemoveOne(selectedText);
                UpdateDisplay();
            }
            else
            {
                MessageBox.Show("Please select an item from the list to remove.");
            }
        }

        private void btnRemoveAll_Click(object sender, EventArgs e)
        {
            if (lstDisplay.SelectedIndex != -1)
            {
                string selectedText = lstDisplay.GetItemText(lstDisplay.SelectedItem);
                myDataList.RemoveAll(selectedText);
                UpdateDisplay();
            }
        }

        private void UpdateDisplay()
        {
            lstDisplay.Items.Clear();
            txtChart.Clear();
            Node<string> curr = myDataList.Head;

            while (curr != null)
            {
                lstDisplay.Items.Add(curr.Data);
                curr = curr.Next;
            }

            var freqs = myDataList.GetFrequencies();
            foreach (var item in freqs)
            {
                txtChart.AppendText(item.Key + " " + new string('*', item.Value) + Environment.NewLine);
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}