namespace WeatherApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtCity = new TextBox();
            btnSearch = new Button();
            lblTemp = new Label();
            lblDescription = new Label();
            lblHumidity = new Label();
            lblWindSpeed = new Label();
            SuspendLayout();
            // 
            // txtCity
            // 
            txtCity.Location = new Point(20, 30);
            txtCity.Name = "txtCity";
            txtCity.Size = new Size(250, 23);
            txtCity.TabIndex = 0;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(20, 70);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(120, 23);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Get Weather";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // lblTemp
            // 
            lblTemp.AutoSize = true;
            lblTemp.Font = new Font("Georgia", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTemp.Location = new Point(20, 120);
            lblTemp.Name = "lblTemp";
            lblTemp.Size = new Size(109, 16);
            lblTemp.TabIndex = 2;
            lblTemp.Text = "Temperature:";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Georgia", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescription.Location = new Point(20, 160);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(149, 16);
            lblDescription.TabIndex = 3;
            lblDescription.Text = "Weather Condition:";
            // 
            // lblHumidity
            // 
            lblHumidity.AutoSize = true;
            lblHumidity.Font = new Font("Georgia", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHumidity.Location = new Point(20, 200);
            lblHumidity.Name = "lblHumidity";
            lblHumidity.Size = new Size(83, 16);
            lblHumidity.TabIndex = 4;
            lblHumidity.Text = "Humidity:";
            // 
            // lblWindSpeed
            // 
            lblWindSpeed.AutoSize = true;
            lblWindSpeed.Font = new Font("Georgia", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWindSpeed.Location = new Point(20, 240);
            lblWindSpeed.Name = "lblWindSpeed";
            lblWindSpeed.Size = new Size(95, 16);
            lblWindSpeed.TabIndex = 5;
            lblWindSpeed.Text = "Wind Speed:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(384, 261);
            Controls.Add(lblWindSpeed);
            Controls.Add(lblHumidity);
            Controls.Add(lblDescription);
            Controls.Add(lblTemp);
            Controls.Add(btnSearch);
            Controls.Add(txtCity);
            Name = "Form1";
            Text = "Weather App";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCity;
        private Button btnSearch;
        private Label lblTemp;
        private Label lblDescription;
        private Label lblHumidity;
        private Label lblWindSpeed;
    }
}
