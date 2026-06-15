# Proyecto Capa de Presentación

Aplicación de escritorio desarrollada en C# con Windows Forms App (.NET Framework).

## Descripción

Este proyecto fue desarrollado para la asignatura Programación II.  
La aplicación presenta un menú principal con acceso a tres módulos:

- Editor de texto
- Paint con paleta de colores
- Calculadora funcional

El objetivo principal del proyecto es practicar el desarrollo de interfaces gráficas usando Windows Forms y controles visuales como formularios, botones, paneles, menús, diálogos y layouts.

## Tecnologías utilizadas

- C#
- Windows Forms
- .NET Framework 4.8
- Visual Studio

## Estructura del proyecto

```text
ProyectoCapaPresentacion/
│
├── Program.cs
├── Forms/
│   ├── frmMenuPrincipal.cs
│   ├── frmEditorTexto.cs
│   ├── frmPaint.cs
│   └── frmCalculadora.cs
│
├── App.config
├── Properties/
├── .gitignore
└── README.md
```

## Módulos
### Menú principal

Pantalla inicial de la aplicación. Permite abrir los tres módulos principales del sistema.

### Editor de texto

Permite escribir texto, abrir archivos .txt, guardar archivos, guardar como y limpiar el contenido del editor.

### Paint

Permite cambiar el color del área principal usando botones de colores rápidos y el componente ColorDialog de Windows Forms.

### Calculadora

Calculadora funcional que permite escribir expresiones completas y evaluarlas al presionar el botón igual.

Incluye:

- Suma
- Resta
- Multiplicación
- División
- Decimales
- Cambio de signo
- Borrado de último carácter
- Porcentaje
- Manejo de errores en pantalla

## Autor

Israel Liranzo F.
