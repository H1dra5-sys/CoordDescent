using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CoordDescentFriend {
  public partial class CoordinateDescent : Form {
    public CoordinateDescent() {
      InitializeComponent();
      InitGrids((int)numSize.Value);
    }

    private void NumSize_ValueChanged(object sender, EventArgs e) {
      InitGrids((int)numSize.Value);
    }

    private void InitGrids(int size) {
      dgvA.Columns.Clear();
      dgvA.Rows.Clear();

      for (int col = 0; col < size; col++) {
        int idx = dgvA.Columns.Add($"a{col}", $"A{col + 1}");
        dgvA.Columns[idx].Width = 58;
        dgvA.Columns[idx].SortMode = DataGridViewColumnSortMode.NotSortable;
      }

      dgvA.Rows.Add(size);
      for (int row = 0; row < size; row++) {
        dgvA.Rows[row].HeaderCell.Value = (row + 1).ToString();
      }

      dgvBX0.Columns.Clear();
      dgvBX0.Rows.Clear();

      int colB = dgvBX0.Columns.Add("colB", "B");
      dgvBX0.Columns[colB].Width = 90;
      dgvBX0.Columns[colB].SortMode = DataGridViewColumnSortMode.NotSortable;
      dgvBX0.Columns[colB].DefaultCellStyle.BackColor = Color.FromArgb(236, 245, 255);

      int colX0 = dgvBX0.Columns.Add("colX0", "X0");
      dgvBX0.Columns[colX0].Width = 90;
      dgvBX0.Columns[colX0].SortMode = DataGridViewColumnSortMode.NotSortable;
      dgvBX0.Columns[colX0].DefaultCellStyle.BackColor = Color.FromArgb(255, 250, 232);

      dgvBX0.Rows.Add(size);
      for (int row = 0; row < size; row++) {
        dgvBX0.Rows[row].HeaderCell.Value = (row + 1).ToString();
        dgvBX0.Rows[row].Cells[1].Value = "0";
      }

      lvResult.Items.Clear();
      txtLog.Clear();
    }

    private async void MiSolve_Click(object sender, EventArgs e) {
      try {
        if (!TryReadDouble(txtEps.Text, out double eps) || eps <= 0)
          throw new Exception("Точность 'e' должна быть положительным числом.");
        if (!TryReadDouble(txtStep.Text, out double startStep) || startStep <= 0)
          throw new Exception("Начальный шаг 'h' должен быть положительным числом.");

        int size = (int)numSize.Value;
        double[,] matrixA = ReadMatrixA(size);
        double[] vectorB = ReadVectorColumn(size, 0, "B");
        double[] startX = ReadVectorColumn(size, 1, "X0");

        miSolve.Enabled = false;
        lblInfo.Text = "Идёт расчёт...";

        DescentResult result = await Task.Run(() =>
          CoordinateSolver.Run(matrixA, vectorB, startX, eps, startStep));

        lvResult.Items.Clear();
        for (int idx = 0; idx < size; idx++) {
          ListViewItem item = new ListViewItem($"x{idx + 1}");
          item.SubItems.Add(result.MinPoint[idx].ToString("F6"));
          lvResult.Items.Add(item);
        }

        txtLog.Text = result.Protocol;
        lblInfo.Text =
          $"f(X_min) = {result.MinValue:F6}\r\n" +
          $"Итераций: {result.Iterations}\r\n" +
          $"Время: {result.Milliseconds:F3} мс";
      } catch (Exception ex) {
        MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        lblInfo.Text = "Ошибка ввода данных.";
      } finally {
        miSolve.Enabled = true;
      }
    }

    private double[,] ReadMatrixA(int size) {
      double[,] matrix = new double[size, size];
      for (int row = 0; row < size; row++) {
        for (int col = 0; col < size; col++) {
          string raw = dgvA.Rows[row].Cells[col].Value?.ToString();
          if (!TryReadDouble(raw, out double val))
            throw new Exception($"Некорректное число в матрице A[{row + 1}, {col + 1}].");
          matrix[row, col] = val;
        }
      }
      return matrix;
    }

    private double[] ReadVectorColumn(int size, int colIndex, string name) {
      double[] vec = new double[size];
      for (int row = 0; row < size; row++) {
        string raw = dgvBX0.Rows[row].Cells[colIndex].Value?.ToString();
        if (!TryReadDouble(raw, out double val))
          throw new Exception($"Некорректное число в векторе {name}[{row + 1}].");
        vec[row] = val;
      }
      return vec;
    }

    private void MiGenerate_Click(object sender, EventArgs e) {
      int size = (int)numSize.Value;
      Random rnd = new Random();
      double[,] matrix = new double[size, size];

      for (int row = 0; row < size; row++) {
        for (int col = row + 1; col < size; col++) {
          int val = rnd.Next(-4, 5);
          matrix[row, col] = val;
          matrix[col, row] = val;
        }
      }

      for (int row = 0; row < size; row++) {
        double sumAbs = 0;
        for (int col = 0; col < size; col++) {
          if (row != col) sumAbs += Math.Abs(matrix[row, col]);
        }
        matrix[row, row] = sumAbs + rnd.Next(2, 7);
      }

      for (int row = 0; row < size; row++) {
        for (int col = 0; col < size; col++) {
          dgvA.Rows[row].Cells[col].Value = matrix[row, col].ToString("G");
        }
        dgvBX0.Rows[row].Cells[0].Value = rnd.Next(-20, 21).ToString();
        dgvBX0.Rows[row].Cells[1].Value = "0";
      }

      lblInfo.Text = $"Матрица {size}×{size} сгенерирована.\r\nНажмите «Найти минимум».";
    }

    private void MiClear_Click(object sender, EventArgs e) {
      InitGrids((int)numSize.Value);
      lblInfo.Text = "Данные очищены.";
    }

    private void MiExit_Click(object sender, EventArgs e) {
      Close();
    }

    private static bool TryReadDouble(string text, out double value) {
      value = 0;
      if (string.IsNullOrWhiteSpace(text)) return false;
      string clean = text.Trim().Replace(',', '.');
      if (!double.TryParse(clean, NumberStyles.Float, CultureInfo.InvariantCulture, out value)) return false;
      return !double.IsNaN(value) && !double.IsInfinity(value);
    }
  }

  internal class DescentResult {
    public double[] MinPoint { get; set; }
    public double MinValue { get; set; }
    public int Iterations { get; set; }
    public double Milliseconds { get; set; }
    public string Protocol { get; set; }
  }

  internal static class CoordinateSolver {
    public static DescentResult Run(double[,] a, double[] b, double[] x0, double eps, double step) {
      Stopwatch sw = Stopwatch.StartNew();
      int n = x0.Length;
      double[] x = (double[])x0.Clone();
      double fVal = CalcFunc(a, b, x);
      int iterations = 0;
      const int maxIter = 500000;

      StringBuilder log = new StringBuilder();
      log.AppendLine($"Старт: h = {step:G6}, f(X0) = {fVal:F6}");

      while (step > eps && iterations < maxIter) {
        bool improved = false;

        for (int coord = 0; coord < n; coord++) {
          iterations++;
          double oldCoord = x[coord];

          x[coord] = oldCoord + step;
          double fPlus = CalcFunc(a, b, x);
          if (fPlus < fVal) {
            fVal = fPlus;
            improved = true;
            continue;
          }

          x[coord] = oldCoord - step;
          double fMinus = CalcFunc(a, b, x);
          if (fMinus < fVal) {
            fVal = fMinus;
            improved = true;
            continue;
          }

          x[coord] = oldCoord;
        }

        if (!improved) {
          step *= 0.5;
          log.AppendLine($"Итерация {iterations,-7} | h = {step,-10:G5} | f(X) = {fVal:F6}");
        }
      }

      sw.Stop();
      log.AppendLine($"Готово: итераций = {iterations}, f(X_min) = {fVal:F6}");

      return new DescentResult {
        MinPoint = x,
        MinValue = fVal,
        Iterations = iterations,
        Milliseconds = sw.Elapsed.TotalMilliseconds,
        Protocol = log.ToString()
      };
    }

    private static double CalcFunc(double[,] a, double[] b, double[] x) {
      int n = x.Length;
      double quad = 0.0;
      double lin = 0.0;

      for (int row = 0; row < n; row++) {
        lin += b[row] * x[row];
        double rowSum = 0.0;
        for (int col = 0; col < n; col++) {
          rowSum += a[row, col] * x[col];
        }
        quad += x[row] * rowSum;
      }

      return 0.5 * quad + lin;
    }
  }
}

