namespace WindowsFormsApp2
{
    partial class FormAdd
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label brandLabel;
            System.Windows.Forms.Label horsepowerLabel;
            System.Windows.Forms.Label mileageLabel;
            System.Windows.Forms.Label modelLabel;
            System.Windows.Forms.Label priceLabel;
            this.horsepowerTextBox = new System.Windows.Forms.TextBox();
            this.mileageTextBox = new System.Windows.Forms.TextBox();
            this.modelTextBox = new System.Windows.Forms.TextBox();
            this.priceTextBox = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.table_MotorbikeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            brandLabel = new System.Windows.Forms.Label();
            horsepowerLabel = new System.Windows.Forms.Label();
            mileageLabel = new System.Windows.Forms.Label();
            modelLabel = new System.Windows.Forms.Label();
            priceLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.table_MotorbikeBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // brandLabel
            // 
            brandLabel.AutoSize = true;
            brandLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            brandLabel.Location = new System.Drawing.Point(19, 111);
            brandLabel.Name = "brandLabel";
            brandLabel.Size = new System.Drawing.Size(83, 25);
            brandLabel.TabIndex = 0;
            brandLabel.Text = "Марка:";
            // 
            // horsepowerLabel
            // 
            horsepowerLabel.AutoSize = true;
            horsepowerLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            horsepowerLabel.Location = new System.Drawing.Point(19, 236);
            horsepowerLabel.Name = "horsepowerLabel";
            horsepowerLabel.Size = new System.Drawing.Size(54, 25);
            horsepowerLabel.TabIndex = 2;
            horsepowerLabel.Text = "Л/С:";
            // 
            // horsepowerTextBox
            // 
            this.horsepowerTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.table_MotorbikeBindingSource, "Horsepower", true));
            this.horsepowerTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.horsepowerTextBox.Location = new System.Drawing.Point(250, 236);
            this.horsepowerTextBox.Name = "horsepowerTextBox";
            this.horsepowerTextBox.Size = new System.Drawing.Size(259, 31);
            this.horsepowerTextBox.TabIndex = 3;
            this.horsepowerTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.horsepowerTextBox_KeyPress);
            // 
            // mileageLabel
            // 
            mileageLabel.AutoSize = true;
            mileageLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            mileageLabel.Location = new System.Drawing.Point(19, 304);
            mileageLabel.Name = "mileageLabel";
            mileageLabel.Size = new System.Drawing.Size(89, 25);
            mileageLabel.TabIndex = 4;
            mileageLabel.Text = "Пробег:";
            // 
            // mileageTextBox
            // 
            this.mileageTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.table_MotorbikeBindingSource, "Mileage", true));
            this.mileageTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.mileageTextBox.Location = new System.Drawing.Point(250, 301);
            this.mileageTextBox.Name = "mileageTextBox";
            this.mileageTextBox.Size = new System.Drawing.Size(259, 31);
            this.mileageTextBox.TabIndex = 5;
            this.mileageTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.mileageTextBox_KeyPress);
            // 
            // modelLabel
            // 
            modelLabel.AutoSize = true;
            modelLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            modelLabel.Location = new System.Drawing.Point(19, 176);
            modelLabel.Name = "modelLabel";
            modelLabel.Size = new System.Drawing.Size(95, 25);
            modelLabel.TabIndex = 6;
            modelLabel.Text = "Модель:";
            // 
            // modelTextBox
            // 
            this.modelTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.table_MotorbikeBindingSource, "Model", true));
            this.modelTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.modelTextBox.Location = new System.Drawing.Point(250, 173);
            this.modelTextBox.Name = "modelTextBox";
            this.modelTextBox.Size = new System.Drawing.Size(259, 31);
            this.modelTextBox.TabIndex = 7;
            this.modelTextBox.TextChanged += new System.EventHandler(this.modelTextBox_TextChanged);
            // 
            // priceLabel
            // 
            priceLabel.AutoSize = true;
            priceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            priceLabel.Location = new System.Drawing.Point(19, 362);
            priceLabel.Name = "priceLabel";
            priceLabel.Size = new System.Drawing.Size(70, 25);
            priceLabel.TabIndex = 8;
            priceLabel.Text = "Цена:";
            // 
            // priceTextBox
            // 
            this.priceTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.table_MotorbikeBindingSource, "Price", true));
            this.priceTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.priceTextBox.Location = new System.Drawing.Point(250, 359);
            this.priceTextBox.Name = "priceTextBox";
            this.priceTextBox.Size = new System.Drawing.Size(259, 31);
            this.priceTextBox.TabIndex = 9;
            this.priceTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.priceTextBox_KeyPress);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button1.Location = new System.Drawing.Point(24, 23);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(107, 44);
            this.button1.TabIndex = 10;
            this.button1.Text = "Назад";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button2.Location = new System.Drawing.Point(584, 343);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(204, 47);
            this.button2.TabIndex = 11;
            this.button2.Text = "Добавить";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pictureBox1.Location = new System.Drawing.Point(584, 92);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(204, 138);
            this.pictureBox1.TabIndex = 12;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // comboBox1
            // 
            this.comboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.comboBox1.Items.AddRange(new object[] {
            "Mercedes",
            "BMW",
            "Haval",
            "KIA",
            "SWM",
            "Hyundai",
            "Zeekr",
            "Peogeut",
            "Mustang",
            "Mitsubishi",
            "Porsche",
            "Wolksvagen",
            "Opel",
            "Lada"});
            this.comboBox1.Location = new System.Drawing.Point(250, 108);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(259, 33);
            this.comboBox1.TabIndex = 13;
            this.comboBox1.Text = "Mercedes";
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // table_MotorbikeBindingSource
            // 
            this.table_MotorbikeBindingSource.DataSource = typeof(WindowsFormsApp2.ModelEF.Table_Motorbike);
            // 
            // FormAdd
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(priceLabel);
            this.Controls.Add(this.priceTextBox);
            this.Controls.Add(modelLabel);
            this.Controls.Add(this.modelTextBox);
            this.Controls.Add(mileageLabel);
            this.Controls.Add(this.mileageTextBox);
            this.Controls.Add(horsepowerLabel);
            this.Controls.Add(this.horsepowerTextBox);
            this.Controls.Add(brandLabel);
            this.Name = "FormAdd";
            this.Text = "FormAdd";
            this.Load += new System.EventHandler(this.FormAdd_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.table_MotorbikeBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.BindingSource table_MotorbikeBindingSource;
        private System.Windows.Forms.TextBox horsepowerTextBox;
        private System.Windows.Forms.TextBox mileageTextBox;
        private System.Windows.Forms.TextBox modelTextBox;
        private System.Windows.Forms.TextBox priceTextBox;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ComboBox comboBox1;
    }
}