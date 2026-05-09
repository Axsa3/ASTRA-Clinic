using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace GestionClinicaAnalytics;

public sealed class LoginForm : Form
{
    private readonly TextBox userInput = new();
    private readonly TextBox passwordInput = new();
    private readonly Label hintLabel = new();

    public string AuthenticatedUser { get; private set; } = "Invitado";

    public LoginForm()
    {
        BuildInterface();
    }

    private void BuildInterface()
    {
        Text = "Inicio de sesion";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(920, 560);
        Size = new Size(980, 620);
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(239, 244, 247);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            Padding = new Padding(28),
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
        Controls.Add(root);

        var hero = new GradientPanel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 20, 0),
            Padding = new Padding(34),
            StartColor = Color.FromArgb(19, 61, 83),
            EndColor = Color.FromArgb(38, 139, 128),
        };
        root.Controls.Add(hero, 0, 0);

        var heroTitle = new Label
        {
            Text = "Sistema de Analitica\nIntegral Clinica",
            Dock = DockStyle.Top,
            Height = 116,
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
        };
        hero.Controls.Add(heroTitle);

        var heroText = new Label
        {
            Text = "Centraliza pacientes, citas, facturacion e indicadores para apoyar decisiones clinicas con datos claros.",
            Dock = DockStyle.Top,
            Height = 86,
            ForeColor = Color.FromArgb(225, 246, 244),
            Font = new Font("Segoe UI", 11F),
        };
        hero.Controls.Add(heroText);
        heroText.BringToFront();

        var chips = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 112,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            Padding = new Padding(0, 18, 0, 0),
        };
        hero.Controls.Add(chips);
        chips.BringToFront();
        AddHeroChip(chips, "Pacientes");
        AddHeroChip(chips, "Citas");
        AddHeroChip(chips, "Dashboard");
        AddHeroChip(chips, "Facturacion");

        var footer = new Label
        {
            Text = "Prototipo academico listo para ejecutar",
            Dock = DockStyle.Bottom,
            Height = 34,
            ForeColor = Color.FromArgb(207, 239, 235),
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
        };
        hero.Controls.Add(footer);

        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(44, 38, 44, 34),
        };
        root.Controls.Add(card, 1, 0);

        var title = new Label
        {
            Text = "Inicio de sesion",
            Dock = DockStyle.Top,
            Height = 42,
            ForeColor = Color.FromArgb(18, 53, 72),
            Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold),
        };
        card.Controls.Add(title);

        var subtitle = new Label
        {
            Text = "Puedes ingresar con cualquier usuario y contrasena. Abajo hay usuarios de ejemplo para pruebas.",
            Dock = DockStyle.Top,
            Height = 58,
            ForeColor = Color.FromArgb(83, 103, 116),
            Font = new Font("Segoe UI", 10.5F),
        };
        card.Controls.Add(subtitle);
        subtitle.BringToFront();

        var form = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 222,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(0, 12, 0, 0),
        };
        card.Controls.Add(form);
        form.BringToFront();

        AddLabel(form, "Usuario");
        ConfigureTextBox(userInput, "Ej: admin.clinica");
        form.Controls.Add(userInput);

        AddLabel(form, "Contrasena");
        ConfigureTextBox(passwordInput, "Cualquier valor");
        passwordInput.UseSystemPasswordChar = true;
        form.Controls.Add(passwordInput);

        var showPassword = new CheckBox
        {
            Text = "Mostrar contrasena",
            AutoSize = true,
            ForeColor = Color.FromArgb(63, 86, 101),
            Margin = new Padding(0, 2, 0, 8),
        };
        showPassword.CheckedChanged += (_, _) => passwordInput.UseSystemPasswordChar = !showPassword.Checked;
        form.Controls.Add(showPassword);

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 54,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
        };
        card.Controls.Add(actions);
        actions.BringToFront();

        AddButton(actions, "Ingresar", Login, Color.FromArgb(39, 130, 138), 158);
        AddButton(actions, "Salir", Close, Color.FromArgb(93, 106, 116), 104);

        hintLabel.Text = "Usuarios de ejemplo: admin.clinica / datos2026, recepcion / citas123, analista / bi2026";
        hintLabel.Dock = DockStyle.Top;
        hintLabel.Height = 42;
        hintLabel.ForeColor = Color.FromArgb(83, 103, 116);
        hintLabel.Font = new Font("Segoe UI", 9.5F);
        card.Controls.Add(hintLabel);
        hintLabel.BringToFront();

        var examples = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 92,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
        };
        card.Controls.Add(examples);
        examples.BringToFront();
        AddExampleButton(examples, "Administrador", "admin.clinica", "datos2026");
        AddExampleButton(examples, "Recepcion", "recepcion", "citas123");
        AddExampleButton(examples, "Analista BI", "analista", "bi2026");

        AcceptButton = actions.Controls[0] as Button;
    }

    private static void AddHeroChip(FlowLayoutPanel host, string text)
    {
        var chip = new Label
        {
            Text = text,
            AutoSize = false,
            Width = 124,
            Height = 34,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.White,
            BackColor = Color.FromArgb(55, 154, 146),
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
            Margin = new Padding(0, 0, 8, 8),
        };
        host.Controls.Add(chip);
    }

    private static void AddLabel(FlowLayoutPanel form, string text)
    {
        form.Controls.Add(new Label
        {
            Text = text,
            Width = 380,
            Height = 24,
            ForeColor = Color.FromArgb(18, 53, 72),
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
        });
    }

    private static void ConfigureTextBox(TextBox input, string placeholder)
    {
        input.Width = 380;
        input.Height = 36;
        input.PlaceholderText = placeholder;
        input.BorderStyle = BorderStyle.FixedSingle;
        input.Margin = new Padding(0, 0, 0, 14);
    }

    private static void AddButton(FlowLayoutPanel host, string text, Action action, Color color, int width)
    {
        var button = new Button
        {
            Text = text,
            Width = width,
            Height = 40,
            BackColor = color,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 10, 0),
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) => action();
        host.Controls.Add(button);
    }

    private void AddExampleButton(FlowLayoutPanel host, string label, string user, string password)
    {
        var button = new Button
        {
            Text = label,
            Width = 118,
            Height = 36,
            BackColor = Color.FromArgb(230, 241, 242),
            ForeColor = Color.FromArgb(18, 53, 72),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 8, 8),
        };
        button.FlatAppearance.BorderColor = Color.FromArgb(192, 219, 220);
        button.Click += (_, _) =>
        {
            userInput.Text = user;
            passwordInput.Text = password;
            hintLabel.Text = $"Credencial cargada: {user} / {password}";
        };
        host.Controls.Add(button);
    }

    private void Login()
    {
        AuthenticatedUser = string.IsNullOrWhiteSpace(userInput.Text)
            ? "Invitado"
            : userInput.Text.Trim();

        DialogResult = DialogResult.OK;
        Close();
    }
}

public sealed class GradientPanel : Panel
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color StartColor { get; set; } = Color.FromArgb(19, 61, 83);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color EndColor { get; set; } = Color.FromArgb(38, 139, 128);

    protected override void OnPaint(PaintEventArgs e)
    {
        using var brush = new LinearGradientBrush(ClientRectangle, StartColor, EndColor, 45F);
        e.Graphics.FillRectangle(brush, ClientRectangle);
        base.OnPaint(e);
    }
}
