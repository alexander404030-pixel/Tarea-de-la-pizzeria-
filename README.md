# Pizzería La Toscana - Registro de Pedidos

- **Estudiante:** Johan Alexander Escarfuller Arias
- **Matrícula:** 2026-0223
- **Asignatura:** Programación Básica
- **Profesor:** Gamalier Reyes del Carmen

## Descripción del programa

Aplicación de escritorio desarrollada en **C# con Windows Forms** para gestionar y calcular los pedidos de la **Pizzería La Toscana**, organizando sus controles mediante contenedores (`Panel` y `GroupBox`) para separar los datos del cliente, el tamaño de la pizza, los ingredientes extra, el tipo de entrega, el resumen del cálculo y los botones de acción.

## Datos de entrada, proceso y salida

### Entrada
- **Nombre completo** (`txtNombre`) y **Teléfono** (`txtTelefono`) del cliente.
- **Cantidad** (`nudCantidad`, mínimo 1 y máximo 20).
- **Tamaño** (`grpTamano`): Personal (RD$ 250), Mediana (RD$ 450) o Familiar (RD$ 700).
- **Extras** por pizza (`grpExtras`): Queso extra (RD$ 80), Pepperoni (RD$ 100) y Vegetales (RD$ 60).
- **Entrega** (`grpEntrega`): Para llevar (5% de descuento), A domicilio (RD$ 150 de recargo) o En el local (sin cambio).

### Proceso
1. Valida que el nombre y el teléfono no estén vacíos y que haya un tamaño y un tipo de entrega seleccionados.
2. Mantiene deshabilitado `grpExtras` hasta que se elija un tamaño de pizza.
3. Calcula `Subtotal = (tamaño + extras) * cantidad`.
4. Aplica un 5% de descuento si es para llevar o un recargo de RD$ 150 si es a domicilio, y calcula `Total = Subtotal - Descuento + Recargo`.

### Salida
- Muestra `pnlResumen` con **Subtotal**, **Descuento**, **Recargo** y **Total a pagar** formateados con dos decimales.
