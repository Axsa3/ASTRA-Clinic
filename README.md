# Sistema de Analitica Integral para Gestion Clinica

Prototipo de escritorio en C# Windows Forms para gestionar informacion clinica basica y apoyar el proyecto descrito en el PDF: centralizacion de pacientes, citas, facturacion e indicadores de gestion.

## Como abrirlo en VS Code

1. Abrir la carpeta `GestionClinicaAnalytics` en VS Code.
2. En la terminal integrada ejecutar:

```powershell
dotnet run
```

Tambien se puede compilar con:

```powershell
dotnet build
```

## Modulos incluidos

- Inicio de sesion: acepta cualquier credencial y permite cargar usuarios de ejemplo.
- Dashboard: muestra KPIs de pacientes, citas, cancelaciones e ingresos por especialidad.
- Pacientes: formulario con guardar, limpiar, cancelar, buscar y validacion de correo/telefono.
- Citas: registro de paciente, especialidad, fecha, hora y estado.
- Facturacion: registro de ingresos por paciente y especialidad.

## Usuarios de ejemplo

La pantalla de inicio acepta cualquier usuario y contrasena. Tambien incluye botones para cargar:

- `admin.clinica` / `datos2026`
- `recepcion` / `citas123`
- `analista` / `bi2026`

## Requerimientos cubiertos

- Navegacion: menu lateral entre Dashboard, Pacientes, Citas y Facturacion.
- Acciones basicas: botones funcionales para Guardar, Cancelar, Limpiar campos y Buscar.
- Validacion: campos obligatorios, correo valido, telefono numerico y valores positivos.
- Consistencia visual: pantalla de inicio, paleta sobria azul/verde, encabezado contextual y fuente Segoe UI.
- Adaptabilidad: layout con paneles acoplados para mantener orden al maximizar la ventana.

## Datos

La informacion se guarda localmente en:

```text
bin\Debug\net10.0-windows\Data\clinica-data.json
```

El sistema crea datos de ejemplo la primera vez que se ejecuta.
