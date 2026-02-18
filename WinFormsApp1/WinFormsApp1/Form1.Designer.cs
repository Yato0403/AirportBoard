namespace WinFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvFlights = new DataGridView();
            btnAddArrival = new Button();
            btnAddDeparture = new Button();
            btnDelete = new Button();
            txtFlightNum = new TextBox();
            txtPlace = new TextBox();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvFlights).BeginInit();
            SuspendLayout();
            // 
            // dgvFlights
            // 
            dgvFlights.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFlights.Location = new Point(12, 12);
            dgvFlights.Name = "dgvFlights";
            dgvFlights.Size = new Size(1010, 300);
            dgvFlights.TabIndex = 0;
            // 
            // btnAddArrival
            // 
            btnAddArrival.Location = new Point(12, 360);
            btnAddArrival.Name = "btnAddArrival";
            btnAddArrival.Size = new Size(150, 23);
            btnAddArrival.TabIndex = 1;
            btnAddArrival.Text = "Добавить Прибытие";
            btnAddArrival.UseVisualStyleBackColor = true;
            btnAddArrival.Click += btnAddArrival_Click;
            // 
            // btnAddDeparture
            // 
            btnAddDeparture.Location = new Point(168, 360);
            btnAddDeparture.Name = "btnAddDeparture";
            btnAddDeparture.Size = new Size(150, 23);
            btnAddDeparture.TabIndex = 2;
            btnAddDeparture.Text = "Добавить Вылет";
            btnAddDeparture.UseVisualStyleBackColor = true;
            btnAddDeparture.Click += btnAddDeparture_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(324, 360);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 23);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // txtFlightNum
            // 
            txtFlightNum.Location = new Point(90, 330);
            txtFlightNum.Name = "txtFlightNum";
            txtFlightNum.Size = new Size(100, 23);
            txtFlightNum.TabIndex = 4;
            // 
            // txtPlace
            // 
            txtPlace.Location = new Point(260, 330);
            txtPlace.Name = "txtPlace";
            txtPlace.Size = new Size(150, 23);
            txtPlace.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 333);
            label1.Name = "label1";
            label1.Size = new Size(83, 15);
            label1.TabIndex = 6;
            label1.Text = "Номер рейса:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(210, 333);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 7;
            label2.Text = "Город:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtPlace);
            Controls.Add(txtFlightNum);
            Controls.Add(btnDelete);
            Controls.Add(btnAddDeparture);
            Controls.Add(btnAddArrival);
            Controls.Add(dgvFlights);
            Name = "Form1";
            Text = "Табло аэропорта (Курсовая работа)";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvFlights).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        private System.Windows.Forms.DataGridView dgvFlights;
        private System.Windows.Forms.Button btnAddArrival;
        private System.Windows.Forms.Button btnAddDeparture;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.TextBox txtFlightNum;
        private System.Windows.Forms.TextBox txtPlace;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}
