using System.Globalization;
using System.IO;

namespace Lab06_1;

public class fMain : Form
{
        private TextBox tbx1min = null!;
    private TextBox tbx1max = null!;
    private TextBox tbdx1 = null!;
    private TextBox tbx2min = null!;
    private TextBox tbx2max = null!;
    private TextBox tbdx2 = null!;
    private DataGridView gv = null!;
    private Button btnCalc = null!;
    private Button btnClear = null!;
    private Button btnSave = null!;
    private Button btnLoad = null!;
    private Button btnExit = null!;
    private Label lblX1min = null!;
    private Label lblX1max = null!;
    private Label lblDx1 = null!;
    private Label lblX2min = null!;
    private Label lblX2max = null!;
    private Label lblDx2 = null!;

    public fMain()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "Лабораторна робота №6_1";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.MaximizeBox = false;
        this.Size = new Size(750, 500);

        // Labels
        lblX1min = new Label { Text = "X1min", Location = new Point(10, 15), AutoSize = true };
        lblX1max = new Label { Text = "X1max", Location = new Point(200, 15), AutoSize = true };
        lblDx1 = new Label { Text = "dX1", Location = new Point(390, 15), AutoSize = true };
        lblX2min = new Label { Text = "X2min", Location = new Point(10, 45), AutoSize = true };
        lblX2max = new Label { Text = "X2max", Location = new Point(200, 45), AutoSize = true };
        lblDx2 = new Label { Text = "dX2", Location = new Point(390, 45), AutoSize = true };

        // TextBoxes
        tbx1min = new TextBox { Location = new Point(70, 12), Size = new Size(100, 23) };
        tbx1max = new TextBox { Location = new Point(260, 12), Size = new Size(100, 23) };
        tbdx1 = new TextBox { Location = new Point(430, 12), Size = new Size(80, 23) };
        tbx2min = new TextBox { Location = new Point(70, 42), Size = new Size(100, 23) };
        tbx2max = new TextBox { Location = new Point(260, 42), Size = new Size(100, 23) };
        tbdx2 = new TextBox { Location = new Point(430, 42), Size = new Size(80, 23) };

        // DataGridView
        gv = new DataGridView
        {
            Location = new Point(10, 75),
            Size = new Size(580, 370),
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            RowHeadersWidth = 80
        };

        // Buttons
        btnCalc = new Button { Text = "Розрахувати", Location = new Point(610, 75), Size = new Size(110, 30) };
        btnCalc.Click += btnCalc_Click;

        btnClear = new Button { Text = "Очистити", Location = new Point(610, 115), Size = new Size(110, 30) };
        btnClear.Click += btnClear_Click;

        btnSave = new Button { Text = "Зберегти", Location = new Point(610, 165), Size = new Size(110, 30) };
        btnSave.Click += btnSave_Click;

        btnLoad = new Button { Text = "Завантажити", Location = new Point(610, 205), Size = new Size(110, 30) };
        btnLoad.Click += btnLoad_Click;

        btnExit = new Button { Text = "Вийти", Location = new Point(610, 415), Size = new Size(110, 30) };
        btnExit.Click += btnExit_Click;

        this.Controls.AddRange(new Control[] {
            lblX1min, lblX1max, lblDx1, lblX2min, lblX2max, lblDx2,
            tbx1min, tbx1max, tbdx1, tbx2min, tbx2max, tbdx2,
            gv, btnCalc, btnClear, btnSave, btnLoad, btnExit
        });
    }

    private void btnCalc_Click(object? sender, EventArgs e)
    {
        try
        {
            double x1min = double.Parse(tbx1min.Text);
            double x1max = double.Parse(tbx1max.Text);
            double x2min = double.Parse(tbx2min.Text);
            double x2max = double.Parse(tbx2max.Text);
            double dx1 = double.Parse(tbdx1.Text);
            double dx2 = double.Parse(tbdx2.Text);

            int colCount = (int)Math.Truncate((x2max - x2min) / dx2) + 1;
            int rowCount = (int)Math.Truncate((x1max - x1min) / dx1) + 1;

            // +1 for summary column/row
            gv.ColumnCount = colCount + 1;
            gv.RowCount = rowCount + 1;

            // Row headers (x1 values)
            for (int i = 0; i < rowCount; i++)
                gv.Rows[i].HeaderCell.Value = (x1min + i * dx1).ToString("0.000");
            gv.Rows[rowCount].HeaderCell.Value = "Сума/Сер";

            // Column headers (x2 values)
            for (int i = 0; i < colCount; i++)
                gv.Columns[i].HeaderCell.Value = (x2min + i * dx2).ToString("0.000");
            gv.Columns[colCount].HeaderCell.Value = "Сума/Сер";

            // Fill values f(x1,x2) = x1 + x2
            double x1 = x1min;
            int rw = 0;
            while (x1 <= x1max)
            {
                double x2 = x2min;
                int cl = 0;
                while (x2 <= x2max)
                {
                    double y = x1 + x2;
                    gv.Rows[rw].Cells[cl].Value = y.ToString("0.000");
                    x2 += dx2;
                    cl++;
                }
                x1 += dx1;
                rw++;
            }

            // Summary row and column (sufficient level)
            for (int c = 0; c < colCount; c++)
            {
                double sum = 0;
                for (int r = 0; r < rowCount; r++)
                    sum += double.Parse(gv.Rows[r].Cells[c].Value?.ToString() ?? "0");
                double avg = sum / rowCount;
                gv.Rows[rowCount].Cells[c].Value = $"{sum:0.000}/{avg:0.000}";
            }

            for (int r = 0; r < rowCount; r++)
            {
                double sum = 0;
                for (int c = 0; c < colCount; c++)
                    sum += double.Parse(gv.Rows[r].Cells[c].Value?.ToString() ?? "0");
                double avg = sum / colCount;
                gv.Rows[r].Cells[colCount].Value = $"{sum:0.000}/{avg:0.000}";
            }

            // Corner cell - total sum / total avg
            {
                double totalSum = 0;
                for (int r = 0; r < rowCount; r++)
                    for (int c = 0; c < colCount; c++)
                        totalSum += double.Parse(gv.Rows[r].Cells[c].Value?.ToString() ?? "0");
                double totalAvg = totalSum / (rowCount * colCount);
                gv.Rows[rowCount].Cells[colCount].Value = $"{totalSum:0.000}/{totalAvg:0.000}";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Помилка: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        tbx1min.Text = "";
        tbx1max.Text = "";
        tbx2min.Text = "";
        tbx2max.Text = "";
        tbdx1.Text = "";
        tbdx2.Text = "";

        gv.Rows.Clear();
        for (int cl = 0; cl < gv.ColumnCount; cl++)
            gv.Columns[cl].HeaderCell.Value = "";
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        try
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV файли|*.csv", Title = "Зберегти дані" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using StreamWriter sw = new StreamWriter(sfd.FileName);
                // Save parameters
                sw.WriteLine($"{tbx1min.Text};{tbx1max.Text};{tbdx1.Text};{tbx2min.Text};{tbx2max.Text};{tbdx2.Text}");
                // Save grid data
                for (int r = 0; r < gv.RowCount; r++)
                {
                    var cells = new List<string>();
                    cells.Add(gv.Rows[r].HeaderCell.Value?.ToString() ?? "");
                    for (int c = 0; c < gv.ColumnCount; c++)
                        cells.Add(gv.Rows[r].Cells[c].Value?.ToString() ?? "");
                    sw.WriteLine(string.Join(";", cells));
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Помилка збереження: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnLoad_Click(object? sender, EventArgs e)
    {
        try
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "CSV файли|*.csv", Title = "Завантажити дані" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string[] lines = File.ReadAllLines(ofd.FileName);
                if (lines.Length < 2) return;

                // Load parameters
                string[] pars = lines[0].Split(';');
                tbx1min.Text = pars[0];
                tbx1max.Text = pars[1];
                tbdx1.Text = pars[2];
                tbx2min.Text = pars[3];
                tbx2max.Text = pars[4];
                tbdx2.Text = pars[5];

                // Load grid
                int rowCount = lines.Length - 1;
                string[] firstRow = lines[1].Split(';');
                int colCount = firstRow.Length - 1;

                gv.ColumnCount = colCount;
                gv.RowCount = rowCount;

                for (int r = 0; r < rowCount; r++)
                {
                    string[] parts = lines[r + 1].Split(';');
                    gv.Rows[r].HeaderCell.Value = parts[0];
                    for (int c = 0; c < colCount && c + 1 < parts.Length; c++)
                        gv.Rows[r].Cells[c].Value = parts[c + 1];
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Помилка завантаження: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnExit_Click(object? sender, EventArgs e)
    {
        if (MessageBox.Show("Закрити програму?", "Вихід з програми",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            Application.Exit();
    }
}
