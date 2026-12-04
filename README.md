# pizzer-a-La-Toscana_Jams-Ramirez

NOMBRE Y MATRICULA: Jams Ismael Ramirez 2024-3966.


Pizzería La Toscana es una aplicación de escritorio desarrollada en C# utilizando Windows Forms en Visual Studio. Su objetivo es facilitar el registro y cálculo de pedidos de pizzas, permitiendo introducir los datos del cliente, seleccionar el tamaño de la pizza, agregar ingredientes extras y elegir el tipo de entrega.
El programa calcula automáticamente el subtotal, los descuentos, los recargos y el total que debe pagar el cliente.

Funcionalidades principales:

Registrar el nombre y el teléfono del cliente.
Seleccionar la cantidad de pizzas que desea ordenar.
Elegir el tamaño de la pizza: personal, mediana o familiar.
Agregar ingredientes extras al pedido.
Seleccionar el tipo de entrega.
Calcular automáticamente el costo del pedido.
Mostrar un resumen con el subtotal, descuento, recargo y total.
Limpiar los campos para registrar un nuevo pedido.

Tipos de entrega
Para llevar: aplica un descuento del 5 % sobre el subtotal.

A domicilio: agrega un recargo fijo de RD$150.00.

En el local: no aplica descuento ni recargo.

Cómo realiza los cálculos
El programa utiliza las siguientes fórmulas:t

Subtotal: (precio del tamaño + precio de los ingredientes extras) × cantidad de pizzas.
Descuento: subtotal × 0.05, únicamente cuando el pedido es para llevar.
Recargo: RD$150.00 cuando la entrega es a domicilio.
Total: subtotal − descuento + recargo.

Los resultados monetarios se muestran con dos decimales.

Validaciones y reglas del programa
El nombre del cliente no puede quedar vacío.
El teléfono del cliente no puede quedar vacío.
Es obligatorio seleccionar un tamaño de pizza.
Es obligatorio seleccionar un tipo de entrega.
La cantidad de pizzas debe estar entre 1 y 20.

Los ingredientes extras permanecen deshabilitados hasta seleccionar un tamaño.
El resumen de resultados permanece oculto hasta realizar un cálculo válido.
Si falta algún dato obligatorio, el programa muestra un mensaje indicando qué información debe completarse.t

Función de los botones

Calcular: valida los datos, realiza las operaciones y muestra el resumen del pedido.

Limpiar: borra los datos, restablece la cantidad a 1, desmarca las opciones y devuelve el formulario a su estado inicial.

Salir: solicita confirmación antes de cerrar la aplicación.

<img width="533" height="478" alt="Captura de pantalla 2026-12-03 204123" src="https://github.com/user-attachments/assets/c149e8c4-a0aa-4260-9e87-df024d12402e" />

<img width="562" height="528" alt="Captura de pantalla 2026-12-03 203717" src="https://github.com/user-attachments/assets/85b5a81c-f6bb-41a2-89db-36bd567be336" />

