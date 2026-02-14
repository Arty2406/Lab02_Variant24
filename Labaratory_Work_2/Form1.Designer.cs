namespace Labaratory_Work_2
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            input_voltage = new TextBox();
            label5 = new Label();
            input_resistance = new TextBox();
            label6 = new Label();
            input_time = new TextBox();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            result_current = new TextBox();
            result_power = new TextBox();
            result_work = new TextBox();
            calculation = new Button();
            label = new Label();
            label11 = new Label();
            input_power_coast = new TextBox();
            input_time_coast = new TextBox();
            coast = new Button();
            label10 = new Label();
            label12 = new Label();
            label13 = new Label();
            result_energy = new TextBox();
            result_coast = new TextBox();
            input_tariff = new TextBox();
            paint = new Button();
            voltage_grafic = new TextBox();
            resistance_grafic = new TextBox();
            current_grafic = new TextBox();
            label14 = new Label();
            label15 = new Label();
            label16 = new Label();
            picture = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picture).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(410, 41);
            label1.TabIndex = 2;
            label1.Text = "Калькулятор электричества";
            label1.TextAlign = ContentAlignment.TopCenter;
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(489, 9);
            label2.Name = "label2";
            label2.Size = new Size(269, 41);
            label2.TabIndex = 3;
            label2.Text = "Расчёт стоимости";
            label2.TextAlign = ContentAlignment.TopCenter;
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(878, 9);
            label3.Name = "label3";
            label3.Size = new Size(310, 41);
            label3.TabIndex = 4;
            label3.Text = "График зависимости";
            label3.TextAlign = ContentAlignment.TopCenter;
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.Black;
            label4.Location = new Point(12, 72);
            label4.Name = "label4";
            label4.Size = new Size(208, 21);
            label4.TabIndex = 5;
            label4.Text = "Введите напряжение U (В.):";
            label4.Click += label4_Click;
            // 
            // input_voltage
            // 
            input_voltage.Location = new Point(279, 65);
            input_voltage.Name = "input_voltage";
            input_voltage.Size = new Size(140, 28);
            input_voltage.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.Black;
            label5.Location = new Point(12, 110);
            label5.Name = "label5";
            label5.Size = new Size(241, 21);
            label5.TabIndex = 7;
            label5.Text = "Введите сопротивление R (Ом.):";
            label5.Click += label5_Click;
            // 
            // input_resistance
            // 
            input_resistance.Location = new Point(279, 107);
            input_resistance.Name = "input_resistance";
            input_resistance.Size = new Size(140, 28);
            input_resistance.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.Black;
            label6.Location = new Point(12, 152);
            label6.Name = "label6";
            label6.Size = new Size(157, 21);
            label6.TabIndex = 9;
            label6.Text = "Введите время t (с.):";
            // 
            // input_time
            // 
            input_time.Location = new Point(279, 149);
            input_time.Name = "input_time";
            input_time.Size = new Size(140, 28);
            input_time.TabIndex = 10;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.Black;
            label7.Location = new Point(12, 279);
            label7.Name = "label7";
            label7.Size = new Size(138, 21);
            label7.TabIndex = 12;
            label7.Text = "Мощность P (Вт.):";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.Black;
            label8.Location = new Point(12, 237);
            label8.Name = "label8";
            label8.Size = new Size(74, 21);
            label8.TabIndex = 13;
            label8.Text = "Ток I (A.):";
            label8.Click += label8_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = Color.Black;
            label9.Location = new Point(12, 320);
            label9.Name = "label9";
            label9.Size = new Size(198, 21);
            label9.TabIndex = 14;
            label9.Text = "Работа A за время t (Дж.):";
            // 
            // result_current
            // 
            result_current.Location = new Point(279, 234);
            result_current.Name = "result_current";
            result_current.Size = new Size(140, 28);
            result_current.TabIndex = 15;
            // 
            // result_power
            // 
            result_power.Location = new Point(279, 276);
            result_power.Name = "result_power";
            result_power.Size = new Size(140, 28);
            result_power.TabIndex = 16;
            // 
            // result_work
            // 
            result_work.Location = new Point(279, 317);
            result_work.Name = "result_work";
            result_work.Size = new Size(140, 28);
            result_work.TabIndex = 17;
            // 
            // calculation
            // 
            calculation.Location = new Point(12, 193);
            calculation.Name = "calculation";
            calculation.Size = new Size(407, 29);
            calculation.TabIndex = 18;
            calculation.Text = "Расчитать ток I, мощность P, работу A за время t";
            calculation.UseVisualStyleBackColor = true;
            // 
            // label
            // 
            label.AutoSize = true;
            label.Location = new Point(446, 72);
            label.Name = "label";
            label.Size = new Size(197, 21);
            label.TabIndex = 19;
            label.Text = "Введите мощность P (Вт.):";
            label.Click += label10_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(446, 110);
            label11.Name = "label11";
            label11.Size = new Size(157, 21);
            label11.TabIndex = 20;
            label11.Text = "Введите время t (с.):";
            // 
            // input_power_coast
            // 
            input_power_coast.Location = new Point(666, 65);
            input_power_coast.Name = "input_power_coast";
            input_power_coast.Size = new Size(140, 28);
            input_power_coast.TabIndex = 21;
            // 
            // input_time_coast
            // 
            input_time_coast.Location = new Point(666, 107);
            input_time_coast.Name = "input_time_coast";
            input_time_coast.Size = new Size(140, 28);
            input_time_coast.TabIndex = 22;
            // 
            // coast
            // 
            coast.Location = new Point(446, 193);
            coast.Name = "coast";
            coast.Size = new Size(360, 69);
            coast.TabIndex = 23;
            coast.Text = "Расчитать потреблённую энергию и стоимость при заданном тарифе";
            coast.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(446, 152);
            label10.Name = "label10";
            label10.Size = new Size(157, 21);
            label10.TabIndex = 24;
            label10.Text = "Тариф (руб./кВт.*ч.):";
            label10.Click += label10_Click_2;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.ForeColor = Color.Black;
            label12.Location = new Point(446, 281);
            label12.Name = "label12";
            label12.Size = new Size(221, 21);
            label12.TabIndex = 25;
            label12.Text = "Потреблённая энергия (Дж.):";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.ForeColor = Color.Black;
            label13.Location = new Point(446, 320);
            label13.Name = "label13";
            label13.Size = new Size(190, 21);
            label13.TabIndex = 26;
            label13.Text = "Стоимость (руб./кВт.*ч.):";
            // 
            // result_energy
            // 
            result_energy.Location = new Point(666, 276);
            result_energy.Name = "result_energy";
            result_energy.Size = new Size(140, 28);
            result_energy.TabIndex = 27;
            // 
            // result_coast
            // 
            result_coast.Location = new Point(666, 317);
            result_coast.Name = "result_coast";
            result_coast.Size = new Size(140, 28);
            result_coast.TabIndex = 28;
            // 
            // input_tariff
            // 
            input_tariff.Location = new Point(666, 149);
            input_tariff.Name = "input_tariff";
            input_tariff.Size = new Size(140, 28);
            input_tariff.TabIndex = 30;
            // 
            // paint
            // 
            paint.Location = new Point(841, 193);
            paint.Name = "paint";
            paint.Size = new Size(387, 29);
            paint.TabIndex = 31;
            paint.Text = "Нарисовать график";
            paint.UseVisualStyleBackColor = true;
            // 
            // voltage_grafic
            // 
            voltage_grafic.Location = new Point(1088, 65);
            voltage_grafic.Name = "voltage_grafic";
            voltage_grafic.Size = new Size(140, 28);
            voltage_grafic.TabIndex = 32;
            // 
            // resistance_grafic
            // 
            resistance_grafic.Location = new Point(1088, 107);
            resistance_grafic.Name = "resistance_grafic";
            resistance_grafic.Size = new Size(140, 28);
            resistance_grafic.TabIndex = 33;
            // 
            // current_grafic
            // 
            current_grafic.Location = new Point(1088, 149);
            current_grafic.Name = "current_grafic";
            current_grafic.Size = new Size(140, 28);
            current_grafic.TabIndex = 34;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.ForeColor = Color.Black;
            label14.Location = new Point(841, 72);
            label14.Name = "label14";
            label14.Size = new Size(208, 21);
            label14.TabIndex = 35;
            label14.Text = "Введите напряжение U (В.):";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.ForeColor = Color.Black;
            label15.Location = new Point(841, 110);
            label15.Name = "label15";
            label15.Size = new Size(241, 21);
            label15.TabIndex = 36;
            label15.Text = "Введите сопротивление R (Ом.):";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.ForeColor = Color.Black;
            label16.Location = new Point(841, 152);
            label16.Name = "label16";
            label16.Size = new Size(178, 21);
            label16.TabIndex = 37;
            label16.Text = "Введите силу тока I (А):";
            // 
            // picture
            // 
            picture.Location = new Point(841, 237);
            picture.Name = "picture";
            picture.Size = new Size(387, 108);
            picture.TabIndex = 38;
            picture.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1353, 473);
            Controls.Add(picture);
            Controls.Add(label16);
            Controls.Add(label15);
            Controls.Add(label14);
            Controls.Add(current_grafic);
            Controls.Add(resistance_grafic);
            Controls.Add(voltage_grafic);
            Controls.Add(paint);
            Controls.Add(input_tariff);
            Controls.Add(result_coast);
            Controls.Add(result_energy);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label10);
            Controls.Add(coast);
            Controls.Add(input_time_coast);
            Controls.Add(input_power_coast);
            Controls.Add(label11);
            Controls.Add(label);
            Controls.Add(calculation);
            Controls.Add(result_work);
            Controls.Add(result_power);
            Controls.Add(result_current);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(input_time);
            Controls.Add(label6);
            Controls.Add(input_resistance);
            Controls.Add(label5);
            Controls.Add(input_voltage);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Calibri", 10F);
            ForeColor = Color.Black;
            Name = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picture).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox input_voltage;
        private Label label5;
        private TextBox input_resistance;
        private Label label6;
        private TextBox input_time;
        private Label label7;
        private Label label8;
        private Label label9;
        private TextBox result_current;
        private TextBox result_power;
        private TextBox result_work;
        private Button calculation;
        private Label label;
        private Label label11;
        private TextBox input_power_coast;
        private TextBox input_time_coast;
        private Button coast;
        private Label label10;
        private Label label12;
        private Label label13;
        private TextBox result_energy;
        private TextBox result_coast;
        private TextBox input_tariff;
        private Button paint;
        private TextBox voltage_grafic;
        private TextBox resistance_grafic;
        private TextBox current_grafic;
        private Label label14;
        private Label label15;
        private Label label16;
        private PictureBox picture;
    }
}
