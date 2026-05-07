namespace LinkedListsProject
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtInput = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.lstDisplay = new System.Windows.Forms.ListBox();
            this.txtChart = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnShowMode = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnShowBackward = new System.Windows.Forms.Button();
            this.btnSortDescending = new System.Windows.Forms.Button();
            this.btnExists = new System.Windows.Forms.Button();
            this.btnRemoveAll = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtInput
            // 
            this.txtInput.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtInput.Location = new System.Drawing.Point(12, 30);
            this.txtInput.Name = "txtInput";
            this.txtInput.Size = new System.Drawing.Size(107, 22);
            this.txtInput.TabIndex = 0;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(125, 30);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(88, 23);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Text = "Add Item";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lstDisplay
            // 
            this.lstDisplay.FormattingEnabled = true;
            this.lstDisplay.ItemHeight = 16;
            this.lstDisplay.Location = new System.Drawing.Point(219, 28);
            this.lstDisplay.Name = "lstDisplay";
            this.lstDisplay.Size = new System.Drawing.Size(126, 388);
            this.lstDisplay.TabIndex = 2;
            // 
            // txtChart
            // 
            this.txtChart.Location = new System.Drawing.Point(373, 28);
            this.txtChart.Multiline = true;
            this.txtChart.Name = "txtChart";
            this.txtChart.ReadOnly = true;
            this.txtChart.Size = new System.Drawing.Size(133, 388);
            this.txtChart.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(386, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Frequency Chart";
            // 
            // btnShowMode
            // 
            this.btnShowMode.Location = new System.Drawing.Point(525, 28);
            this.btnShowMode.Name = "btnShowMode";
            this.btnShowMode.Size = new System.Drawing.Size(200, 33);
            this.btnShowMode.TabIndex = 5;
            this.btnShowMode.Text = "Show Mode";
            this.btnShowMode.UseVisualStyleBackColor = true;
            this.btnShowMode.Click += new System.EventHandler(this.btnShowMode_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.Location = new System.Drawing.Point(525, 68);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(200, 37);
            this.btnRemove.TabIndex = 6;
            this.btnRemove.Text = "Remove Selected";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemoveSelected_Click);
            // 
            // btnShowBackward
            // 
            this.btnShowBackward.Location = new System.Drawing.Point(532, 111);
            this.btnShowBackward.Name = "btnShowBackward";
            this.btnShowBackward.Size = new System.Drawing.Size(193, 33);
            this.btnShowBackward.TabIndex = 7;
            this.btnShowBackward.Text = "Show Backward";
            this.btnShowBackward.UseVisualStyleBackColor = true;
            this.btnShowBackward.Click += new System.EventHandler(this.btnShowBackward_Click);
            // 
            // btnSortDescending
            // 
            this.btnSortDescending.Location = new System.Drawing.Point(525, 150);
            this.btnSortDescending.Name = "btnSortDescending";
            this.btnSortDescending.Size = new System.Drawing.Size(200, 34);
            this.btnSortDescending.TabIndex = 8;
            this.btnSortDescending.Text = "Order Descending";
            this.btnSortDescending.UseVisualStyleBackColor = true;
            this.btnSortDescending.Click += new System.EventHandler(this.btnSortDescending_Click);
            // 
            // btnExists
            // 
            this.btnExists.Location = new System.Drawing.Point(525, 190);
            this.btnExists.Name = "btnExists";
            this.btnExists.Size = new System.Drawing.Size(200, 36);
            this.btnExists.TabIndex = 9;
            this.btnExists.Text = "Search Element";
            this.btnExists.UseVisualStyleBackColor = true;
            this.btnExists.Click += new System.EventHandler(this.btnExists_Click);
            // 
            // btnRemoveAll
            // 
            this.btnRemoveAll.Location = new System.Drawing.Point(525, 232);
            this.btnRemoveAll.Name = "btnRemoveAll";
            this.btnRemoveAll.Size = new System.Drawing.Size(200, 34);
            this.btnRemoveAll.TabIndex = 10;
            this.btnRemoveAll.Text = "Remove All Occurrences";
            this.btnRemoveAll.UseVisualStyleBackColor = true;
            this.btnRemoveAll.Click += new System.EventHandler(this.btnRemoveAll_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(594, 272);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 27);
            this.button1.TabIndex = 11;
            this.button1.Text = "Exit";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(26, 11);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 16);
            this.label2.TabIndex = 12;
            this.label2.Text = "Enter Value";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(247, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 16);
            this.label3.TabIndex = 13;
            this.label3.Text = "Sorted List";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(791, 450);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnRemoveAll);
            this.Controls.Add(this.btnExists);
            this.Controls.Add(this.btnSortDescending);
            this.Controls.Add(this.btnShowBackward);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnShowMode);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtChart);
            this.Controls.Add(this.lstDisplay);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtInput);
            this.Name = "Form1";
            this.Text = "Double Linked List Manager";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.ListBox lstDisplay;
        private System.Windows.Forms.TextBox txtChart;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnShowMode;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnShowBackward;
        private System.Windows.Forms.Button btnSortDescending;
        private System.Windows.Forms.Button btnExists;
        private System.Windows.Forms.Button btnRemoveAll;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}

