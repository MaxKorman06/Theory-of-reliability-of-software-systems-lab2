using System;
using System.Text;
using System.Windows;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;

namespace KrWpfApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ComputeButton_Click(object sender, RoutedEventArgs e)
        {
            ComputeAndShow();
        }

        private void ComputeAndShow()
        {
            double[] lambda = { 0.03e-4, 0.2e-4, 0.6e-4, 0.4e-4, 0.8e-4, 0.4e-4, 1e-4, 1.0e-4 };
            double[] mu = { 0.2e-1, 0.6e-1, 0.5e-1, 0.9e-1, 0.45e-1, 0.36e-1, 0.78e-1, 0.5e-1 };
            double[] r = { 876, 450, 95, 1278, 6290, 65, 12000, 574 }; // ум.одиниці

            int n = lambda.Length;

            // λc і μc
            double lambda_c = 0.0;
            for (int i = 0; i < n; i++) lambda_c += lambda[i];

            double sumInvMu = 0.0;
            for (int i = 0; i < n; i++) sumInvMu += 1.0 / mu[i];
            double mu_c = n / sumInvMu;

            // Σ λ_i * r_i
            double sumLambdaRi = 0.0;
            for (int i = 0; i < n; i++) sumLambdaRi += lambda[i] * r[i];

            // T і стаціонарне Kr
            double T_mean = (lambda_c > 0) ? 1.0 / lambda_c : double.PositiveInfinity;
            double Kr_inf = mu_c / (lambda_c + mu_c);

            var sb = new StringBuilder();
            sb.AppendLine("Варіант 10 — Розрахунок K_r(t), T та R(t)");
            sb.AppendLine();
            sb.AppendLine($"n = {n}");
            sb.AppendLine($"λc = {lambda_c:E6} (год^-1)");
            sb.AppendLine($"μc = {mu_c:E6} (год^-1)");
            sb.AppendLine($"T = 1/λc = {T_mean:F3} годин");
            sb.AppendLine($"K_r(∞) = μc/(λc+μc) = {Kr_inf:F6}");
            sb.AppendLine($"Σ(λ_i * r_i) = {sumLambdaRi:F6} (ум.од./год)");
            sb.AppendLine();
            sb.AppendLine("t (год)\tK_r(t)\t\tR(t) (ум.од.)");
            sb.AppendLine("-----------------------------------------------------");

            var model = new PlotModel { Title = "K_r(t) та R(t)" };

            var bottomAxis = new LinearAxis { Position = AxisPosition.Bottom, Title = "t (години)" };
            var leftAxis = new LinearAxis { Position = AxisPosition.Left, Title = "K_r(t)", Minimum = 0, Maximum = 1.05 };
            var rightAxis = new LinearAxis { Position = AxisPosition.Right, Title = "R(t) (ум.од.)", Key = "R_Axis" };

            model.Axes.Add(bottomAxis);
            model.Axes.Add(leftAxis);
            model.Axes.Add(rightAxis);

            var krSeries = new LineSeries { Title = "K_r(t)", StrokeThickness = 2, MarkerType = MarkerType.Circle, MarkerSize = 3 };
            var rSeries = new LineSeries { Title = "R(t)", StrokeThickness = 2, MarkerType = MarkerType.Diamond, MarkerSize = 3, YAxisKey = "R_Axis" };

            for (int t = 0; t <= 1000; t += 100)
            {
                double kr = ComputeKr(lambda_c, mu_c, t);
                double R = ComputeR(lambda_c, mu_c, sumLambdaRi, t);

                sb.AppendLine($"{t}\t\t{kr:F6}\t{R:F6}");

                krSeries.Points.Add(new DataPoint(t, kr));
                rSeries.Points.Add(new DataPoint(t, R));
            }

            for (int t = 0; t <= 1000; t += 10)
            {
                double kr = ComputeKr(lambda_c, mu_c, t);
                double R = ComputeR(lambda_c, mu_c, sumLambdaRi, t);
                krSeries.Points.Add(new DataPoint(t, kr));
                rSeries.Points.Add(new DataPoint(t, R));
            }

            model.Series.Add(krSeries);
            model.Series.Add(rSeries);

            ReportTextBox.Text = sb.ToString();
            PlotView.Model = model;
        }

        // Формула Kr(t)
        private double ComputeKr(double lambda_c, double mu_c, double t)
        {
            double denom = lambda_c + mu_c;
            if (denom <= 0) return 0.0;
            double first = mu_c / denom;
            double second = (lambda_c / denom) * Math.Exp(-denom * t);
            return first + second;
        }

        // R(t) = (Σ λ_i r_i) * [ μc/(λc+μc) * t + (λc/(λc+μc)) * (1 - e^{-(λc+μc)t})/(λc+μc) ]
        private double ComputeR(double lambda_c, double mu_c, double sumLambdaRi, double t)
        {
            double denom = lambda_c + mu_c;
            if (denom <= 0) return 0.0;
            double part1 = (mu_c / denom) * t;
            double part2 = (lambda_c / denom) * (1.0 - Math.Exp(-denom * t)) / denom;
            return sumLambdaRi * (part1 + part2);
        }
    }
}
