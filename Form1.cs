using System.ComponentModel;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace GestionClinicaAnalytics;

public partial class Form1 : Form
{
    private readonly ClinicStore store = new();
    private readonly ErrorProvider errors = new();
    private readonly string currentUser;

    private readonly Panel contentPanel = new();
    private readonly Label sectionTitle = new();
    private readonly Label sectionSubtitle = new();
    private readonly Label userBadge = new();
    private readonly Dictionary<string, Button> navButtons = new();

    private BindingList<Patient> patients = new();
    private BindingList<Appointment> appointments = new();
    private BindingList<Invoice> invoices = new();

    private DataGridView patientsGrid = null!;
    private TextBox patientNameInput = null!;
    private TextBox patientDocumentInput = null!;
    private TextBox patientEmailInput = null!;
    private TextBox patientPhoneInput = null!;
    private ComboBox patientRiskInput = null!;
    private TextBox patientSearchInput = null!;

    private DataGridView appointmentsGrid = null!;
    private ComboBox appointmentPatientInput = null!;
    private ComboBox appointmentSpecialtyInput = null!;
    private DateTimePicker appointmentDateInput = null!;
    private ComboBox appointmentStatusInput = null!;
    private TextBox appointmentSearchInput = null!;

    private DataGridView invoicesGrid = null!;
    private ComboBox invoicePatientInput = null!;
    private ComboBox invoiceSpecialtyInput = null!;
    private NumericUpDown invoiceAmountInput = null!;
    private DateTimePicker invoiceDateInput = null!;
    private TextBox invoiceSearchInput = null!;

    private Label patientsKpi = null!;
    private Label appointmentsKpi = null!;
    private Label cancelledKpi = null!;
    private Label revenueKpi = null!;
    private DataGridView specialtiesGrid = null!;

    private Patient? selectedPatient;
    private Appointment? selectedAppointment;
    private Invoice? selectedInvoice;

    public Form1() : this("Invitado")
    {
    }

    public Form1(string userName)
    {
        currentUser = string.IsNullOrWhiteSpace(userName) ? "Invitado" : userName;
        InitializeComponent();
        BuildShell();
        LoadData();
        ShowSection("Dashboard");
    }

    private void BuildShell()
    {
        Text = "Sistema de Analitica Integral para Gestion Clinica";
        MinimumSize = new Size(1050, 680);
        Size = new Size(1220, 780);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(238, 244, 247);
        errors.BlinkStyle = ErrorBlinkStyle.NeverBlink;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 260));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(root);

        var sidebar = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(18, 53, 72),
            Padding = new Padding(18),
        };
        root.Controls.Add(sidebar, 0, 0);

        var title = new Label
        {
            Text = "Gestion Clinica\nAnalytics",
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold),
            Dock = DockStyle.Top,
            Height = 84,
            TextAlign = ContentAlignment.MiddleLeft,
        };
        sidebar.Controls.Add(title);

        var tagline = new Label
        {
            Text = "Analitica operativa para pacientes, citas e ingresos.",
            ForeColor = Color.FromArgb(202, 225, 229),
            Font = new Font("Segoe UI", 9.5F),
            Dock = DockStyle.Top,
            Height = 54,
        };
        sidebar.Controls.Add(tagline);
        tagline.BringToFront();

        var userPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 78,
            Padding = new Padding(12),
            BackColor = Color.FromArgb(27, 71, 91),
        };
        sidebar.Controls.Add(userPanel);

        var userLabel = new Label
        {
            Text = "Sesion activa",
            Dock = DockStyle.Top,
            Height = 22,
            ForeColor = Color.FromArgb(188, 220, 225),
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
        };
        userPanel.Controls.Add(userLabel);

        userBadge.Text = currentUser;
        userBadge.Dock = DockStyle.Fill;
        userBadge.ForeColor = Color.White;
        userBadge.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        userBadge.TextAlign = ContentAlignment.MiddleLeft;
        userPanel.Controls.Add(userBadge);
        userBadge.BringToFront();

        var navPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(0, 22, 0, 0),
        };
        sidebar.Controls.Add(navPanel);
        navPanel.BringToFront();

        AddNavButton(navPanel, "Dashboard", "Dashboard");
        AddNavButton(navPanel, "Pacientes", "Pacientes");
        AddNavButton(navPanel, "Citas", "Citas");
        AddNavButton(navPanel, "Facturacion", "Facturacion");

        var main = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            Padding = new Padding(26),
            BackColor = Color.FromArgb(238, 244, 247),
        };
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 86));
        main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.Controls.Add(main, 1, 0);

        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 260));
        main.Controls.Add(header, 0, 0);

        var headerText = new Panel
        {
            Dock = DockStyle.Fill,
        };
        header.Controls.Add(headerText, 0, 0);

        sectionTitle.Text = "Dashboard";
        sectionTitle.Dock = DockStyle.Top;
        sectionTitle.Height = 42;
        sectionTitle.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
        sectionTitle.ForeColor = Color.FromArgb(18, 53, 72);
        sectionTitle.TextAlign = ContentAlignment.MiddleLeft;
        headerText.Controls.Add(sectionTitle);

        sectionSubtitle.Text = "Resumen estrategico del sistema clinico";
        sectionSubtitle.Dock = DockStyle.Fill;
        sectionSubtitle.Font = new Font("Segoe UI", 10.5F);
        sectionSubtitle.ForeColor = Color.FromArgb(83, 103, 116);
        headerText.Controls.Add(sectionSubtitle);
        sectionSubtitle.BringToFront();

        var statusBox = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(14),
            Margin = new Padding(12, 0, 0, 12),
        };
        header.Controls.Add(statusBox, 1, 0);

        var statusTitle = new Label
        {
            Text = "Prototipo activo",
            Dock = DockStyle.Top,
            Height = 24,
            ForeColor = Color.FromArgb(39, 130, 138),
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
        };
        statusBox.Controls.Add(statusTitle);

        var statusText = new Label
        {
            Text = "Datos locales + validaciones",
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(83, 103, 116),
            Font = new Font("Segoe UI", 9.5F),
            TextAlign = ContentAlignment.MiddleLeft,
        };
        statusBox.Controls.Add(statusText);
        statusText.BringToFront();

        contentPanel.Dock = DockStyle.Fill;
        contentPanel.BackColor = Color.White;
        contentPanel.Padding = new Padding(20);
        contentPanel.BorderStyle = BorderStyle.FixedSingle;
        main.Controls.Add(contentPanel, 0, 1);
    }

    private void AddNavButton(FlowLayoutPanel panel, string text, string section)
    {
        var button = new Button
        {
            Text = text,
            Tag = section,
            Width = 198,
            Height = 46,
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(16, 0, 0, 0),
            ForeColor = Color.White,
            BackColor = Color.FromArgb(18, 53, 72),
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 0, 10),
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) => ShowSection(section);
        navButtons[section] = button;
        panel.Controls.Add(button);
    }

    private void LoadData()
    {
        var data = store.Load();
        patients = new BindingList<Patient>(data.Patients);
        appointments = new BindingList<Appointment>(data.Appointments);
        invoices = new BindingList<Invoice>(data.Invoices);

        if (patients.Count == 0)
        {
            SeedDemoData();
            SaveData();
        }
    }

    private void SeedDemoData()
    {
        patients.Add(new Patient("Ana Torres", "1020304050", "ana.torres@clinica.com", "3001234567", "Medio"));
        patients.Add(new Patient("Carlos Ruiz", "79456123", "carlos.ruiz@clinica.com", "3109876543", "Alto"));
        patients.Add(new Patient("Marta Gomez", "52555111", "marta.gomez@clinica.com", "3152223344", "Bajo"));

        appointments.Add(new Appointment("Ana Torres", "Medicina general", DateTime.Today.AddHours(9), "Programada"));
        appointments.Add(new Appointment("Carlos Ruiz", "Cardiologia", DateTime.Today.AddHours(11), "Cancelada"));
        appointments.Add(new Appointment("Marta Gomez", "Laboratorio", DateTime.Today.AddDays(1).AddHours(8), "Atendida"));

        invoices.Add(new Invoice("Ana Torres", "Medicina general", 85000, DateTime.Today));
        invoices.Add(new Invoice("Carlos Ruiz", "Cardiologia", 180000, DateTime.Today.AddDays(-1)));
        invoices.Add(new Invoice("Marta Gomez", "Laboratorio", 62000, DateTime.Today.AddDays(-2)));
    }

    private void SaveData()
    {
        store.Save(new ClinicData
        {
            Patients = patients.ToList(),
            Appointments = appointments.ToList(),
            Invoices = invoices.ToList(),
        });
    }

    private void ShowSection(string section)
    {
        sectionTitle.Text = section;
        sectionSubtitle.Text = section switch
        {
            "Pacientes" => "Registro maestro de pacientes y datos de contacto.",
            "Citas" => "Agenda medica con estados para medir atencion y cancelaciones.",
            "Facturacion" => "Ingresos por paciente y especialidad para alimentar los indicadores.",
            _ => "Resumen estrategico de pacientes, citas, cancelaciones e ingresos.",
        };
        contentPanel.Controls.Clear();
        errors.Clear();

        foreach (var item in navButtons)
        {
            item.Value.BackColor = item.Key == section
                ? Color.FromArgb(43, 143, 132)
                : Color.FromArgb(18, 53, 72);
            item.Value.ForeColor = Color.White;
        }

        if (section == "Pacientes")
        {
            BuildPatientsView();
        }
        else if (section == "Citas")
        {
            BuildAppointmentsView();
        }
        else if (section == "Facturacion")
        {
            BuildInvoicesView();
        }
        else
        {
            BuildDashboardView();
        }
    }

    private void BuildPatientsView()
    {
        var layout = CreateFormAndGridLayout();
        contentPanel.Controls.Add(layout);

        var form = CreateFieldPanel();
        layout.Controls.Add(form, 0, 0);

        patientNameInput = AddTextField(form, "Nombre completo *");
        patientDocumentInput = AddTextField(form, "Documento *");
        patientEmailInput = AddTextField(form, "Correo *");
        patientPhoneInput = AddTextField(form, "Telefono *");
        patientRiskInput = AddComboField(form, "Riesgo clinico *", "Bajo", "Medio", "Alto");

        var buttons = CreateButtonRow();
        AddActionButton(buttons, "Guardar", SavePatient, Color.FromArgb(39, 130, 138));
        AddActionButton(buttons, "Limpiar", ClearPatientForm, Color.FromArgb(63, 86, 101));
        AddActionButton(buttons, "Cancelar", () => ShowSection("Dashboard"), Color.FromArgb(130, 70, 55));
        form.Controls.Add(buttons);

        var right = CreateGridPanel();
        layout.Controls.Add(right, 1, 0);
        patientSearchInput = AddSearchRow(right, "Buscar paciente por nombre/documento", SearchPatients);
        patientsGrid = CreateGrid();
        patientsGrid.DataSource = patients;
        patientsGrid.SelectionChanged += (_, _) => SelectPatientFromGrid();
        right.Controls.Add(patientsGrid);
    }

    private void BuildAppointmentsView()
    {
        var layout = CreateFormAndGridLayout();
        contentPanel.Controls.Add(layout);

        var form = CreateFieldPanel();
        layout.Controls.Add(form, 0, 0);

        appointmentPatientInput = AddComboField(form, "Paciente *", patients.Select(p => p.Name).ToArray());
        appointmentSpecialtyInput = AddComboField(form, "Especialidad *", "Medicina general", "Cardiologia", "Pediatria", "Laboratorio", "Odontologia");
        appointmentDateInput = AddDateTimeField(form, "Fecha y hora *");
        appointmentStatusInput = AddComboField(form, "Estado *", "Programada", "Atendida", "Cancelada");

        var buttons = CreateButtonRow();
        AddActionButton(buttons, "Guardar", SaveAppointment, Color.FromArgb(39, 130, 138));
        AddActionButton(buttons, "Limpiar", ClearAppointmentForm, Color.FromArgb(63, 86, 101));
        AddActionButton(buttons, "Cancelar", () => ShowSection("Dashboard"), Color.FromArgb(130, 70, 55));
        form.Controls.Add(buttons);

        var right = CreateGridPanel();
        layout.Controls.Add(right, 1, 0);
        appointmentSearchInput = AddSearchRow(right, "Buscar cita por paciente/especialidad", SearchAppointments);
        appointmentsGrid = CreateGrid();
        appointmentsGrid.DataSource = appointments;
        appointmentsGrid.SelectionChanged += (_, _) => SelectAppointmentFromGrid();
        right.Controls.Add(appointmentsGrid);
    }

    private void BuildInvoicesView()
    {
        var layout = CreateFormAndGridLayout();
        contentPanel.Controls.Add(layout);

        var form = CreateFieldPanel();
        layout.Controls.Add(form, 0, 0);

        invoicePatientInput = AddComboField(form, "Paciente *", patients.Select(p => p.Name).ToArray());
        invoiceSpecialtyInput = AddComboField(form, "Especialidad *", "Medicina general", "Cardiologia", "Pediatria", "Laboratorio", "Odontologia");
        invoiceAmountInput = AddMoneyField(form, "Valor facturado *");
        invoiceDateInput = AddDateField(form, "Fecha *");

        var buttons = CreateButtonRow();
        AddActionButton(buttons, "Guardar", SaveInvoice, Color.FromArgb(39, 130, 138));
        AddActionButton(buttons, "Limpiar", ClearInvoiceForm, Color.FromArgb(63, 86, 101));
        AddActionButton(buttons, "Cancelar", () => ShowSection("Dashboard"), Color.FromArgb(130, 70, 55));
        form.Controls.Add(buttons);

        var right = CreateGridPanel();
        layout.Controls.Add(right, 1, 0);
        invoiceSearchInput = AddSearchRow(right, "Buscar factura por paciente/especialidad", SearchInvoices);
        invoicesGrid = CreateGrid();
        invoicesGrid.DataSource = invoices;
        invoicesGrid.SelectionChanged += (_, _) => SelectInvoiceFromGrid();
        right.Controls.Add(invoicesGrid);
    }

    private void BuildDashboardView()
    {
        var dashboard = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
        };
        dashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 126));
        dashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
        dashboard.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        contentPanel.Controls.Add(dashboard);

        var kpis = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            Padding = new Padding(0, 0, 0, 14),
        };
        for (var i = 0; i < 4; i++)
        {
            kpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        }
        dashboard.Controls.Add(kpis, 0, 0);

        patientsKpi = AddKpi(kpis, "Pacientes", "0", 0);
        appointmentsKpi = AddKpi(kpis, "Citas", "0", 1);
        cancelledKpi = AddKpi(kpis, "Cancelaciones", "0%", 2);
        revenueKpi = AddKpi(kpis, "Ingresos", "$0", 3);

        var quickActions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
        };
        dashboard.Controls.Add(quickActions, 0, 1);
        AddActionButton(quickActions, "Nuevo paciente", () => ShowSection("Pacientes"), Color.FromArgb(39, 130, 138));
        AddActionButton(quickActions, "Nueva cita", () => ShowSection("Citas"), Color.FromArgb(39, 130, 138));
        AddActionButton(quickActions, "Registrar factura", () => ShowSection("Facturacion"), Color.FromArgb(39, 130, 138));

        var gridHost = CreateGridPanel();
        dashboard.Controls.Add(gridHost, 0, 2);
        var subtitle = new Label
        {
            Text = "Ingresos por especialidad",
            Dock = DockStyle.Top,
            Height = 36,
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold),
            ForeColor = Color.FromArgb(18, 53, 72),
        };
        gridHost.Controls.Add(subtitle);

        specialtiesGrid = CreateGrid();
        specialtiesGrid.DataSource = BuildSpecialtySummary();
        gridHost.Controls.Add(specialtiesGrid);
        specialtiesGrid.BringToFront();
        RefreshDashboard();
    }

    private TableLayoutPanel CreateFormAndGridLayout()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 330));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        return layout;
    }

    private FlowLayoutPanel CreateFieldPanel()
    {
        return new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(4, 4, 20, 4),
            AutoScroll = true,
            BackColor = Color.White,
        };
    }

    private Panel CreateGridPanel()
    {
        return new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14),
            BackColor = Color.FromArgb(247, 250, 251),
        };
    }

    private TextBox AddTextField(FlowLayoutPanel form, string label)
    {
        AddLabel(form, label);
        var input = new TextBox
        {
            Width = 285,
            Height = 34,
            Margin = new Padding(0, 0, 0, 12),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.FromArgb(252, 254, 255),
        };
        form.Controls.Add(input);
        return input;
    }

    private ComboBox AddComboField(FlowLayoutPanel form, string label, params string[] values)
    {
        AddLabel(form, label);
        var input = new ComboBox
        {
            Width = 285,
            Height = 34,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Margin = new Padding(0, 0, 0, 12),
            BackColor = Color.FromArgb(252, 254, 255),
        };
        input.Items.AddRange(values);
        if (input.Items.Count > 0)
        {
            input.SelectedIndex = 0;
        }
        form.Controls.Add(input);
        return input;
    }

    private DateTimePicker AddDateTimeField(FlowLayoutPanel form, string label)
    {
        AddLabel(form, label);
        var input = new DateTimePicker
        {
            Width = 285,
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy HH:mm",
            ShowUpDown = true,
            Margin = new Padding(0, 0, 0, 12),
            CalendarTitleBackColor = Color.FromArgb(39, 130, 138),
        };
        form.Controls.Add(input);
        return input;
    }

    private DateTimePicker AddDateField(FlowLayoutPanel form, string label)
    {
        AddLabel(form, label);
        var input = new DateTimePicker
        {
            Width = 285,
            Format = DateTimePickerFormat.Short,
            Margin = new Padding(0, 0, 0, 12),
            CalendarTitleBackColor = Color.FromArgb(39, 130, 138),
        };
        form.Controls.Add(input);
        return input;
    }

    private NumericUpDown AddMoneyField(FlowLayoutPanel form, string label)
    {
        AddLabel(form, label);
        var input = new NumericUpDown
        {
            Width = 285,
            Minimum = 0,
            Maximum = 999999999,
            DecimalPlaces = 0,
            ThousandsSeparator = true,
            Increment = 10000,
            Margin = new Padding(0, 0, 0, 12),
            BackColor = Color.FromArgb(252, 254, 255),
        };
        form.Controls.Add(input);
        return input;
    }

    private void AddLabel(FlowLayoutPanel form, string text)
    {
        form.Controls.Add(new Label
        {
            Text = text,
            Width = 285,
            Height = 24,
            ForeColor = Color.FromArgb(18, 53, 72),
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            Margin = new Padding(0, 4, 0, 0),
        });
    }

    private FlowLayoutPanel CreateButtonRow()
    {
        return new FlowLayoutPanel
        {
            Width = 300,
            Height = 104,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            Margin = new Padding(0, 8, 0, 0),
        };
    }

    private void AddActionButton(FlowLayoutPanel panel, string text, Action action, Color color)
    {
        var button = new Button
        {
            Text = text,
            Width = 132,
            Height = 38,
            BackColor = color,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 8, 8),
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) => action();
        panel.Controls.Add(button);
    }

    private TextBox AddSearchRow(Panel host, string placeholder, Action searchAction)
    {
        var row = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 48,
            ColumnCount = 2,
        };
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));

        var input = new TextBox
        {
            Dock = DockStyle.Fill,
            PlaceholderText = placeholder,
            Margin = new Padding(0, 4, 8, 8),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White,
        };
        row.Controls.Add(input, 0, 0);

        var button = new Button
        {
            Text = "Buscar",
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(39, 130, 138),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            Margin = new Padding(0, 4, 0, 8),
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) => searchAction();
        row.Controls.Add(button, 1, 0);

        host.Controls.Add(row);
        return input;
    }

    private DataGridView CreateGrid()
    {
        return new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoGenerateColumns = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            RowHeadersVisible = false,
            GridColor = Color.FromArgb(226, 235, 238),
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeight = 38,
            ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(18, 53, 72),
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                SelectionBackColor = Color.FromArgb(18, 53, 72),
            },
            DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Color.FromArgb(42, 57, 66),
                SelectionBackColor = Color.FromArgb(216, 238, 237),
                SelectionForeColor = Color.FromArgb(18, 53, 72),
                Font = new Font("Segoe UI", 9.5F),
            },
            AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(247, 250, 251),
            },
            RowTemplate = { Height = 34 },
        };
    }

    private Label AddKpi(TableLayoutPanel host, string label, string value, int column)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 12, 0),
            Padding = new Padding(16),
            BackColor = Color.FromArgb(232, 244, 243),
        };
        host.Controls.Add(card, column, 0);

        var title = new Label
        {
            Text = label,
            Dock = DockStyle.Top,
            Height = 28,
            ForeColor = Color.FromArgb(63, 86, 101),
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
        };
        card.Controls.Add(title);

        var metric = new Label
        {
            Text = value,
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(18, 53, 72),
            Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
        };
        card.Controls.Add(metric);
        metric.BringToFront();
        return metric;
    }

    private void SavePatient()
    {
        if (!ValidatePatient())
        {
            return;
        }

        var patient = selectedPatient ?? new Patient();
        patient.Name = patientNameInput.Text.Trim();
        patient.Document = patientDocumentInput.Text.Trim();
        patient.Email = patientEmailInput.Text.Trim();
        patient.Phone = patientPhoneInput.Text.Trim();
        patient.RiskLevel = patientRiskInput.Text;

        if (selectedPatient == null)
        {
            patients.Add(patient);
        }

        SaveData();
        patientsGrid.Refresh();
        ClearPatientForm();
        MessageBox.Show("Paciente guardado correctamente.", "Gestion Clinica", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private bool ValidatePatient()
    {
        errors.Clear();
        var ok = true;

        ok &= Required(patientNameInput, "El nombre es obligatorio.");
        ok &= Required(patientDocumentInput, "El documento es obligatorio.");
        ok &= Required(patientEmailInput, "El correo es obligatorio.");
        ok &= Required(patientPhoneInput, "El telefono es obligatorio.");

        if (!string.IsNullOrWhiteSpace(patientEmailInput.Text) && !Regex.IsMatch(patientEmailInput.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            errors.SetError(patientEmailInput, "Formato de correo invalido.");
            ok = false;
        }

        if (!string.IsNullOrWhiteSpace(patientPhoneInput.Text) && !Regex.IsMatch(patientPhoneInput.Text.Trim(), @"^\d{7,12}$"))
        {
            errors.SetError(patientPhoneInput, "Use solo numeros, entre 7 y 12 digitos.");
            ok = false;
        }

        if (selectedPatient == null && patients.Any(p => p.Document == patientDocumentInput.Text.Trim()))
        {
            errors.SetError(patientDocumentInput, "Ya existe un paciente con este documento.");
            ok = false;
        }

        return ok;
    }

    private bool Required(Control control, string message)
    {
        var value = control is ComboBox combo ? combo.Text : control.Text;
        if (!string.IsNullOrWhiteSpace(value))
        {
            return true;
        }

        errors.SetError(control, message);
        return false;
    }

    private void ClearPatientForm()
    {
        selectedPatient = null;
        patientNameInput.Clear();
        patientDocumentInput.Clear();
        patientEmailInput.Clear();
        patientPhoneInput.Clear();
        patientRiskInput.SelectedIndex = 0;
        errors.Clear();
        patientsGrid.ClearSelection();
    }

    private void SearchPatients()
    {
        var term = patientSearchInput.Text.Trim().ToLowerInvariant();
        patientsGrid.DataSource = string.IsNullOrWhiteSpace(term)
            ? patients
            : new BindingList<Patient>(patients.Where(p =>
                p.Name.ToLowerInvariant().Contains(term) ||
                p.Document.ToLowerInvariant().Contains(term)).ToList());
    }

    private void SelectPatientFromGrid()
    {
        if (patientsGrid.CurrentRow?.DataBoundItem is not Patient patient)
        {
            return;
        }

        selectedPatient = patients.FirstOrDefault(p => p.Id == patient.Id);
        if (selectedPatient == null)
        {
            return;
        }

        patientNameInput.Text = selectedPatient.Name;
        patientDocumentInput.Text = selectedPatient.Document;
        patientEmailInput.Text = selectedPatient.Email;
        patientPhoneInput.Text = selectedPatient.Phone;
        patientRiskInput.Text = selectedPatient.RiskLevel;
    }

    private void SaveAppointment()
    {
        if (!ValidateAppointment())
        {
            return;
        }

        var appointment = selectedAppointment ?? new Appointment();
        appointment.PatientName = appointmentPatientInput.Text;
        appointment.Specialty = appointmentSpecialtyInput.Text;
        appointment.ScheduledAt = appointmentDateInput.Value;
        appointment.Status = appointmentStatusInput.Text;

        if (selectedAppointment == null)
        {
            appointments.Add(appointment);
        }

        SaveData();
        appointmentsGrid.Refresh();
        ClearAppointmentForm();
        MessageBox.Show("Cita guardada correctamente.", "Gestion Clinica", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private bool ValidateAppointment()
    {
        errors.Clear();
        var ok = true;
        ok &= Required(appointmentPatientInput, "Seleccione un paciente.");
        ok &= Required(appointmentSpecialtyInput, "Seleccione una especialidad.");
        ok &= Required(appointmentStatusInput, "Seleccione un estado.");

        if (appointmentDateInput.Value < DateTime.Today.AddDays(-1))
        {
            errors.SetError(appointmentDateInput, "La fecha no puede ser anterior al dia actual.");
            ok = false;
        }

        return ok;
    }

    private void ClearAppointmentForm()
    {
        selectedAppointment = null;
        if (appointmentPatientInput.Items.Count > 0) appointmentPatientInput.SelectedIndex = 0;
        appointmentSpecialtyInput.SelectedIndex = 0;
        appointmentStatusInput.SelectedIndex = 0;
        appointmentDateInput.Value = DateTime.Now;
        errors.Clear();
        appointmentsGrid.ClearSelection();
    }

    private void SearchAppointments()
    {
        var term = appointmentSearchInput.Text.Trim().ToLowerInvariant();
        appointmentsGrid.DataSource = string.IsNullOrWhiteSpace(term)
            ? appointments
            : new BindingList<Appointment>(appointments.Where(a =>
                a.PatientName.ToLowerInvariant().Contains(term) ||
                a.Specialty.ToLowerInvariant().Contains(term)).ToList());
    }

    private void SelectAppointmentFromGrid()
    {
        if (appointmentsGrid.CurrentRow?.DataBoundItem is not Appointment appointment)
        {
            return;
        }

        selectedAppointment = appointments.FirstOrDefault(a => a.Id == appointment.Id);
        if (selectedAppointment == null)
        {
            return;
        }

        appointmentPatientInput.Text = selectedAppointment.PatientName;
        appointmentSpecialtyInput.Text = selectedAppointment.Specialty;
        appointmentDateInput.Value = selectedAppointment.ScheduledAt;
        appointmentStatusInput.Text = selectedAppointment.Status;
    }

    private void SaveInvoice()
    {
        if (!ValidateInvoice())
        {
            return;
        }

        var invoice = selectedInvoice ?? new Invoice();
        invoice.PatientName = invoicePatientInput.Text;
        invoice.Specialty = invoiceSpecialtyInput.Text;
        invoice.Amount = invoiceAmountInput.Value;
        invoice.InvoiceDate = invoiceDateInput.Value.Date;

        if (selectedInvoice == null)
        {
            invoices.Add(invoice);
        }

        SaveData();
        invoicesGrid.Refresh();
        ClearInvoiceForm();
        MessageBox.Show("Factura guardada correctamente.", "Gestion Clinica", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private bool ValidateInvoice()
    {
        errors.Clear();
        var ok = true;
        ok &= Required(invoicePatientInput, "Seleccione un paciente.");
        ok &= Required(invoiceSpecialtyInput, "Seleccione una especialidad.");

        if (invoiceAmountInput.Value <= 0)
        {
            errors.SetError(invoiceAmountInput, "El valor debe ser mayor que cero.");
            ok = false;
        }

        return ok;
    }

    private void ClearInvoiceForm()
    {
        selectedInvoice = null;
        if (invoicePatientInput.Items.Count > 0) invoicePatientInput.SelectedIndex = 0;
        invoiceSpecialtyInput.SelectedIndex = 0;
        invoiceAmountInput.Value = 0;
        invoiceDateInput.Value = DateTime.Today;
        errors.Clear();
        invoicesGrid.ClearSelection();
    }

    private void SearchInvoices()
    {
        var term = invoiceSearchInput.Text.Trim().ToLowerInvariant();
        invoicesGrid.DataSource = string.IsNullOrWhiteSpace(term)
            ? invoices
            : new BindingList<Invoice>(invoices.Where(i =>
                i.PatientName.ToLowerInvariant().Contains(term) ||
                i.Specialty.ToLowerInvariant().Contains(term)).ToList());
    }

    private void SelectInvoiceFromGrid()
    {
        if (invoicesGrid.CurrentRow?.DataBoundItem is not Invoice invoice)
        {
            return;
        }

        selectedInvoice = invoices.FirstOrDefault(i => i.Id == invoice.Id);
        if (selectedInvoice == null)
        {
            return;
        }

        invoicePatientInput.Text = selectedInvoice.PatientName;
        invoiceSpecialtyInput.Text = selectedInvoice.Specialty;
        invoiceAmountInput.Value = selectedInvoice.Amount;
        invoiceDateInput.Value = selectedInvoice.InvoiceDate;
    }

    private void RefreshDashboard()
    {
        patientsKpi.Text = patients.Count.ToString();
        appointmentsKpi.Text = appointments.Count.ToString();
        var cancelRate = appointments.Count == 0 ? 0 : appointments.Count(a => a.Status == "Cancelada") * 100m / appointments.Count;
        cancelledKpi.Text = $"{cancelRate:0}%";
        revenueKpi.Text = $"{invoices.Sum(i => i.Amount):C0}";
    }

    private List<SpecialtySummary> BuildSpecialtySummary()
    {
        return invoices
            .GroupBy(i => i.Specialty)
            .Select(group => new SpecialtySummary
            {
                Specialty = group.Key,
                Invoices = group.Count(),
                Revenue = group.Sum(i => i.Amount),
            })
            .OrderByDescending(item => item.Revenue)
            .ToList();
    }
}

public sealed class ClinicStore
{
    private readonly string dataPath = Path.Combine(AppContext.BaseDirectory, "Data", "clinica-data.json");

    public ClinicData Load()
    {
        if (!File.Exists(dataPath))
        {
            return new ClinicData();
        }

        var json = File.ReadAllText(dataPath);
        return JsonSerializer.Deserialize<ClinicData>(json) ?? new ClinicData();
    }

    public void Save(ClinicData data)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(dataPath)!);
        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(dataPath, json);
    }
}

public sealed class ClinicData
{
    public List<Patient> Patients { get; set; } = new();
    public List<Appointment> Appointments { get; set; } = new();
    public List<Invoice> Invoices { get; set; } = new();
}

public sealed class Patient
{
    public Patient()
    {
    }

    public Patient(string name, string document, string email, string phone, string riskLevel)
    {
        Name = name;
        Document = document;
        Email = email;
        Phone = phone;
        RiskLevel = riskLevel;
    }

    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Document { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string RiskLevel { get; set; } = "Bajo";
}

public sealed class Appointment
{
    public Appointment()
    {
    }

    public Appointment(string patientName, string specialty, DateTime scheduledAt, string status)
    {
        PatientName = patientName;
        Specialty = specialty;
        ScheduledAt = scheduledAt;
        Status = status;
    }

    public Guid Id { get; set; } = Guid.NewGuid();
    public string PatientName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public DateTime ScheduledAt { get; set; } = DateTime.Now;
    public string Status { get; set; } = "Programada";
}

public sealed class Invoice
{
    public Invoice()
    {
    }

    public Invoice(string patientName, string specialty, decimal amount, DateTime invoiceDate)
    {
        PatientName = patientName;
        Specialty = specialty;
        Amount = amount;
        InvoiceDate = invoiceDate;
    }

    public Guid Id { get; set; } = Guid.NewGuid();
    public string PatientName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime InvoiceDate { get; set; } = DateTime.Today;
}

public sealed class SpecialtySummary
{
    public string Specialty { get; set; } = string.Empty;
    public int Invoices { get; set; }
    public decimal Revenue { get; set; }
}
