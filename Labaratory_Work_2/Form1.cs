namespace Labaratory_Work_2
{
    public partial class Form1 : Form
    {
        double voltage, resistance, time;
        double current, power, work;
        double power_coast, tariff;
        double energy, coastrub;
        double voltage_point, resistance_point, current_point;
        public Form1()
        {
            InitializeComponent();
            calculation.Click += electricity_Click;
            coast.Click += coast_Click;
            paint.Click += paint_Click;
        } //события при нажатии кнопок

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void electricity_Click(object sender, EventArgs e)
        {
            try
            {
                voltage = double.Parse(input_voltage.Text);
                resistance = double.Parse(input_resistance.Text);
                time = double.Parse(input_time.Text);

                if (voltage < 0 || resistance < 0 || time < 0)
                {
                    MessageBox.Show("Параметры должны быть больше, либо равны нулю!.", "Ошибка ввода",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                current = (voltage / resistance);
                power = ((voltage * voltage) / resistance);
                work = (power * time);

                result_current.Text = current.ToString("F2");
                result_power.Text = power.ToString("F2");
                result_work.Text = work.ToString("F2");
            }
            catch (FormatException)
            {
                MessageBox.Show("Некорректный формат! Введите число.", "Ошибка ввода",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        } //Задача 1. Расчёт тока, мощности и работы

        private void coast_Click(object sender, EventArgs e)
        {
            try
            {
                power_coast = double.Parse(input_power_coast.Text);
                time = double.Parse(input_time_coast.Text);
                tariff = double.Parse(input_tariff.Text);

                if (power_coast < 0 || time < 0 || tariff < 0)
                {
                    MessageBox.Show("Параметры должны быть больше, либо равны нулю!", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                energy = (power_coast * time) / 3600000;
                coastrub = energy * tariff;

                result_energy.Text = energy.ToString("F2");
                result_coast.Text = coastrub.ToString("F2");
            }
            catch (FormatException)
            {
                MessageBox.Show("Некорректный формат! Введите число.", "Ошибка ввода",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        } //Задача 2. Расчёт энергопотребления и стоимости с фиксированным тарифом

        private void paint_Click(object sender, EventArgs e)
        {
            try
            {


                voltage_point = double.Parse(voltage_grafic.Text);
                resistance_point = double.Parse(resistance_grafic.Text);
                current_point = double.Parse(current_grafic.Text);

                if (voltage_point < 0 || resistance < 0 || current_point < 0)
                {
                    MessageBox.Show("Параметры должны быть больше, либо равны нулю!", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    current_grafic.Focus();
                    return;
                }

                // Получаем объект Graphics для существующего PictureBox
                using (Graphics g = picture.CreateGraphics())
                {
                    // Очищаем фон
                    g.Clear(Color.White);

                    // Настраиваем перо для рисования графика
                    using (Pen pen = new Pen(Color.Black, 2))
                    {
                        // Параметры расчёта
                        double step = resistance_point / picture.Width; // шаг по сопротивлению

                        PointF prevPoint = PointF.Empty;

                        // Рисуем график по точкам
                        for (int x = 0; x < picture.Width; x++)
                        {
                            resistance_point = x * step;
                            if (resistance_point == 0) continue; // избегаем деления на ноль

                            // Закон Ома: I = U / R
                            current_point = voltage_point / resistance_point;

                            // Преобразуем ток в координату Y (переворачиваем ось Y)
                            int y = (int)(picture.Height - current_point * 10); // масштаб 10 для наглядности

                            PointF currentPoint = new PointF(x, y);

                            // Соединяем точки линиями
                            if (x > 0)
                            {
                                g.DrawLine(pen, prevPoint, currentPoint);
                            }

                            prevPoint = currentPoint;
                        }
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Неверный формат!", "Ошибка ввода",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        } //Задача 3. Построение графика

        //ярлыки
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click_1(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click_2(object sender, EventArgs e)
        {

        }
    }
}
