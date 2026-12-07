# NEXUS — Manual de Uso del Sistema

**NEXUS** es un sistema web para la gestión integral de **Cuentas por Pagar**, diseñado con dos perfiles de acceso (**Empleado** y **Gerente**) para controlar proveedores, facturas, pagos, devoluciones, cierres de período e incidencias.

---

## 1. Inicio de Sesión
1. Ingresa tu **correo electrónico** y **contraseña** en la pantalla de inicio de sesión.
2. Presiona **Entrar**; el sistema reconoce automáticamente tu rol (**Empleado** o **Gerente**) y te dirige a tu panel principal.

---

## 2. Navegación y Notificaciones
- **Menú lateral izquierdo**: Muestra las pantallas disponibles según tu rol y el botón **Cerrar sesión** al final.
- **Barra superior derecha**:
  - **Tarjeta de usuario**: Muestra tu nombre y tu rol actual.
  - **Campanita de notificaciones**: Indica con un contador rojo los avisos nuevos. Al hacer clic en una notificación, el sistema te lleva directamente a la pantalla donde ocurrió el movimiento.

---

## 3. Cómo funciona para el Empleado

El **Empleado** se encarga de la operación diaria y de corregir incidencias:

- **Reporte Empleado**: Muestra el resumen general de su gestión (total de facturas, monto facturado, pagado, pendiente y vencido), gráficas de pagos por mes y estado de facturas, y la tabla con el detalle de las facturas.
- **Incidencias**:
  1. Visualiza los reportes de incidencia que le asignó el gerente.
  2. Selecciona una incidencia de la tabla para ver la descripción, instrucciones y factura asociada.
  3. Usa el botón para ir a **corregir la factura**, luego escribe su **Respuesta al Gerente** y presiona **Enviar Respuesta**.
- **Proveedores**: Permite consultar, filtrar, registrar y editar proveedores (nombre, RNC, teléfono, dirección y estado Activo/Inactivo).
- **Facturas**: Permite consultar, filtrar, registrar y editar facturas con sus líneas de detalle, viendo si están pendientes, pagadas o devueltas.
- **Pagos Programar**: Permite seleccionar una factura pendiente, indicar fecha, monto, método de pago y referencia para enviar el pago a aprobación del gerente.
- **Devoluciones**: Permite registrar y editar devoluciones sobre facturas, ajustando el estado de la factura y el saldo pendiente con el proveedor.

*(El empleado no puede aprobar pagos ni eliminar proveedores, facturas, devoluciones o incidencias).*

---

## 4. Cómo funciona para el Gerente

El **Gerente** supervisa toda la operación, aprueba pagos, gestiona el cierre administrativo y administra usuarios:

- **Reporte General**: Panel ejecutivo con indicadores totales, gráficas (*Pagos por Mes*, *Estado de Facturas*, *Top Proveedores por Monto*) y el detalle completo de facturas.
- **Aprobar Pagos**:
  1. Selecciona una programación de pago de la tabla para revisar su detalle.
  2. Puede **Aprobar** (marca la factura como *Pagada*) o **Rechazar** el pago, notificando automáticamente al empleado.
  3. Si ya aprobó o rechazó un pago por error, al seleccionarlo puede usar **Retornar** para devolverlo al estado *Por Aprobar*.
- **Consultar Cuentas**: Permite elegir un proveedor para ver su balance, gráfica resumen de cuenta y sus facturas asociadas.
- **Transacciones**: Historial de auditoría con todos los movimientos de pagos realizados (quién los ejecutó, fecha, acción y detalle).
- **Cierres de Período**:
  1. Permite registrar el cierre administrativo de un mes/año (`MM/yyyy`).
  2. El número de cierre se genera automáticamente, el usuario responsable se completa con el gerente conectado y se calcula la cantidad de facturas procesadas del período.
  3. En la pantalla principal, al seleccionar un cierre de la tabla se muestra su resumen completo y observaciones.
- **Incidencias**:
  1. Crea reportes de incidencia, asigna al empleado encargado y vincula la factura correspondiente.
  2. Cuando el empleado responde, revisa la corrección y elige **Aprobar Revisión** o **Devolver** si aún falta corregir algo.
- **Usuarios y Roles**: Permite crear nuevos usuarios, editar sus datos o contraseña y cambiarles el rol entre **Empleado** y **Gerente**.
- **Gestión Operativa y Eliminación**: El gerente también tiene acceso a **Proveedores**, **Facturas**, **Pagos Programar** y **Devoluciones**, y es el único con permiso para **eliminar** registros (previa confirmación en ventana emergente).

 - Correo:EnelAlmonte@cuentasporpagar.local.ad
 - Contraseña:Aplicada1

  -Miembro realizado:
  Euwin Badia Camilo(2023-0591)
  Rey Enmanuel Marte Pichardo(10005925)
