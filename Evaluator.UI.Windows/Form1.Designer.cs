namespace Evaluator.UI.Windows
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox display;
        private Button[] numberButtons;
        private Button btnAdd, btnSub, btnMul, btnDiv, btnPow, btnDot;
        private Button btnOpenParen, btnCloseParen;
        private Button btnEqual, btnClear, btnDelete;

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
            this.display = new TextBox();
            this.numberButtons = new Button[10];
            this.btnAdd = new Button();
            this.btnSub = new Button();
            this.btnMul = new Button();
            this.btnDiv = new Button();
            this.btnPow = new Button();
            this.btnDot = new Button();
            this.btnOpenParen = new Button();
            this.btnCloseParen = new Button();
            this.btnEqual = new Button();
            this.btnClear = new Button();
            this.btnDelete = new Button();

            this.SuspendLayout();

            // Display
            this.display.Font = new Font("Consolas", 18F, FontStyle.Bold);
            this.display.Location = new Point(10, 10);
            this.display.Size = new Size(360, 40);
            this.display.ReadOnly = true;
            this.display.TextAlign = HorizontalAlignment.Right;

            // Number Buttons
            for (int i = 0; i <= 9; i++)
            {
                this.numberButtons[i] = new Button();
                this.numberButtons[i].Text = i.ToString();
                this.numberButtons[i].Size = new Size(60, 50);
                this.numberButtons[i].Font = new Font("Consolas", 14F, FontStyle.Bold);
                this.numberButtons[i].Click += (s, e) => display.Text += ((Button)s).Text;
            }

            // Ubicación números
            int x = 10, y = 60;
            for (int i = 1; i <= 9; i++)
            {
                this.numberButtons[i].Location = new Point(x, y);
                this.Controls.Add(this.numberButtons[i]);
                x += 65;
                if (i % 3 == 0) { x = 10; y += 55; }
            }
            // Botón 0
            this.numberButtons[0].Location = new Point(10, y);
            this.Controls.Add(this.numberButtons[0]);

            // Decimal
            this.btnDot.Text = ".";
            this.btnDot.Size = new Size(60, 50);
            this.btnDot.Location = new Point(75, y);
            this.btnDot.Click += (s, e) => display.Text += ".";
            this.Controls.Add(this.btnDot);

            // Operadores
            this.btnAdd.Text = "+";
            this.btnSub.Text = "-";
            this.btnMul.Text = "*";
            this.btnDiv.Text = "/";
            this.btnPow.Text = "^";
            this.btnOpenParen.Text = "(";
            this.btnCloseParen.Text = ")";

            Button[] ops = { btnAdd, btnSub, btnMul, btnDiv, btnPow, btnOpenParen, btnCloseParen };
            int ox = 240, oy = 60;
            foreach (var op in ops)
            {
                op.Size = new Size(60, 50);
                op.Location = new Point(ox, oy);
                op.Click += (s, e) => display.Text += ((Button)s).Text;
                this.Controls.Add(op);
                oy += 55;
            }

            // Botón "="
            this.btnEqual.Text = "=";
            this.btnEqual.Size = new Size(125, 50);
            this.btnEqual.Location = new Point(140, y);
            this.btnEqual.Click += btnEqual_Click;
            this.Controls.Add(this.btnEqual);

            // Botón Clear
            this.btnClear.Text = "Clear";
            this.btnClear.Size = new Size(125, 50);
            this.btnClear.Location = new Point(310, 60);
            this.btnClear.Click += (s, e) => display.Text = "";
            this.Controls.Add(this.btnClear);

            // Botón Delete
            this.btnDelete.Text = "Delete";
            this.btnDelete.Size = new Size(125, 50);
            this.btnDelete.Location = new Point(310, 115);
            this.btnDelete.Click += (s, e) => { if (display.Text.Length > 0) display.Text = display.Text[..^1]; };
            this.Controls.Add(this.btnDelete);

            // Form
            this.ClientSize = new Size(450, 350);
            this.Controls.Add(this.display);
            this.Text = "Functions Evaluator";
            this.ResumeLayout(false);
        }
    }
}
