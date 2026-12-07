"use strict";

(function () {
    if (typeof signalR === "undefined") {
        return;
    }

    let listenerActual = null;
    let iniciada = false;
    let panelOculto = false;

    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/notificacionHub")
        .withAutomaticReconnect()
        .build();

    function obtenerContenedor() {
        return document.getElementById("notificaciones-contenedor");
    }

    function obtenerClaveStorage() {
        const contenedor = obtenerContenedor();
        const rol = contenedor?.dataset?.rol || "Usuario";
        return `notificaciones_${rol}`;
    }

    function leerGuardadas() {
        try {
            const raw = localStorage.getItem(obtenerClaveStorage());
            return raw ? JSON.parse(raw) : [];
        } catch {
            return [];
        }
    }

    function guardarLista(lista) {
        try {
            localStorage.setItem(obtenerClaveStorage(), JSON.stringify(lista));
        } catch (err) {
            console.error("No se pudo guardar la notificacion:", err);
        }
    }

    function crearIdNotificacion(notificacion) {
        return `${notificacion.pagoId}_${notificacion.estadoPago}_${notificacion.enviadoEn}`;
    }

    function actualizarBadge() {
        const badge = document.getElementById("notificaciones-badge");
        if (!badge) return;

        const cantidad = leerGuardadas().length;
        badge.textContent = String(cantidad);
        if (cantidad > 0) {
            badge.classList.remove("d-none");
        } else {
            badge.classList.add("d-none");
        }
    }

    function obtenerClaveDescartadas() {
        const contenedor = obtenerContenedor();
        const rol = contenedor?.dataset?.rol || "Usuario";
        return `notificaciones_descartadas_${rol}`;
    }

    function leerDescartadas() {
        try {
            const raw = localStorage.getItem(obtenerClaveDescartadas());
            return raw ? JSON.parse(raw) : [];
        } catch {
            return [];
        }
    }

    function guardarDescartada(id) {
        try {
            const descartadas = leerDescartadas();
            if (!descartadas.includes(id)) {
                descartadas.push(id);
                localStorage.setItem(obtenerClaveDescartadas(), JSON.stringify(descartadas.slice(-100)));
            }
        } catch (err) {
            console.error("No se pudo guardar el descarte:", err);
        }
    }

    async function eliminarNotificacionGuardada(notificacion, id) {
        guardarDescartada(id);
        const lista = leerGuardadas().filter(n => crearIdNotificacion(n) !== id);
        guardarLista(lista);
        actualizarBadge();

        if (connection.state === signalR.HubConnectionState.Connected && notificacion) {
            try {
                await connection.invoke("EliminarNotificacion", notificacion.pagoId, notificacion.estadoPago);
            } catch (err) {
                console.error("No se pudo eliminar en servidor:", err);
            }
        }
    }

    function renderizarNotificacion(notificacion) {
        const contenedor = obtenerContenedor();
        if (!contenedor) {
            return;
        }

        const id = crearIdNotificacion(notificacion);
        if (leerDescartadas().includes(id)) {
            return;
        }
        if (contenedor.querySelector(`[data-notificacion-id="${id}"]`)) {
            return;
        }

        const alerta = document.createElement("div");
        const esRechazo = notificacion.estadoPago === "Rechazada";
        const esAprobado = notificacion.estadoPago === "Aprobada";
        const claseTipo = esRechazo ? "alert-danger" : (esAprobado ? "alert-success" : "alert-info");

        const urlDestino = notificacion.urlDestino || (notificacion.destinatarioRol === "Gerente" ? "/Pagos/Aprobar" : "/Pagos/Index");

        alerta.className = `alert ${claseTipo} alert-dismissible shadow border mb-2`;
        alerta.setAttribute("role", "button");
        alerta.setAttribute("data-notificacion-id", id);
        alerta.setAttribute("data-pago-id", String(notificacion.pagoId));
        alerta.setAttribute("data-estado-pago", String(notificacion.estadoPago));
        alerta.setAttribute("data-url-destino", urlDestino);

        const titulo = document.createElement("div");
        titulo.className = "fw-bold mb-1";
        titulo.textContent = "Notificacion";

        const cuerpo = document.createElement("div");
        cuerpo.className = "small";
        cuerpo.textContent = notificacion.mensaje;

        const detalle = document.createElement("div");
        detalle.className = "text-muted small mt-1";
        const hora = notificacion.enviadoEn
            ? new Date(notificacion.enviadoEn).toLocaleTimeString()
            : "";
        detalle.textContent = notificacion.estadoFactura === "Incidencia"
            ? `Incidencia: ${notificacion.estadoPago}${hora ? " | " + hora : ""}`
            : `Pago: ${notificacion.estadoPago} | Factura: ${notificacion.estadoFactura}${hora ? " | " + hora : ""}`;

        const botonCerrar = document.createElement("button");
        botonCerrar.type = "button";
        botonCerrar.className = "btn-close";
        botonCerrar.setAttribute("aria-label", "Cerrar");

        alerta.appendChild(titulo);
        alerta.appendChild(cuerpo);
        alerta.appendChild(detalle);
        alerta.appendChild(botonCerrar);

        contenedor.appendChild(alerta);
    }

    document.addEventListener("click", (e) => {
        const botonToggle = e.target.closest("#btn-toggle-notificaciones");
        if (botonToggle) {
            e.preventDefault();
            e.stopPropagation();
            const contenedor = obtenerContenedor();
            if (!contenedor) {
                return;
            }
            if (contenedor.children.length === 0 && leerGuardadas().length > 0) {
                cargarGuardadas();
            }
            panelOculto = !panelOculto;
            contenedor.classList.toggle("d-none", panelOculto);
            return;
        }

        const boton = e.target.closest("#notificaciones-contenedor .btn-close");
        if (boton) {
            e.preventDefault();
            e.stopPropagation();
            const alerta = boton.closest("[data-notificacion-id]");
            if (!alerta) {
                return;
            }
            const id = alerta.getAttribute("data-notificacion-id");
            const pagoId = Number(alerta.getAttribute("data-pago-id") || 0);
            const estadoPago = alerta.getAttribute("data-estado-pago") || "";
            alerta.remove();
            eliminarNotificacionGuardada({ pagoId, estadoPago }, id);
            return;
        }

        const alertaClick = e.target.closest("#notificaciones-contenedor [data-notificacion-id]");
        if (!alertaClick) {
            return;
        }

        const urlDestino = alertaClick.getAttribute("data-url-destino");
        if (urlDestino) {
            const contenedor = obtenerContenedor();
            panelOculto = true;
            if (contenedor) {
                contenedor.classList.add("d-none");
            }
            const enlace = document.createElement("a");
            enlace.href = urlDestino;
            enlace.style.display = "none";
            document.body.appendChild(enlace);
            enlace.click();
            enlace.remove();
        }
    });

    function cargarGuardadas() {
        const contenedor = obtenerContenedor();
        if (!contenedor) {
            return;
        }
        const lista = leerGuardadas();
        lista.forEach(renderizarNotificacion);
        actualizarBadge();
    }

    function configurarBotonToggle() {
        const contenedor = obtenerContenedor();
        if (contenedor) {
            contenedor.classList.toggle("d-none", panelOculto);
        }
    }

    connection.on("RecibirNotificacion", async (notificacion) => {
        const id = crearIdNotificacion(notificacion);
        if (leerDescartadas().includes(id)) {
            return;
        }

        const lista = leerGuardadas();
        const esNueva = !lista.some(n => crearIdNotificacion(n) === id);

        if (esNueva) {
            lista.push(notificacion);
            guardarLista(lista);
        }

        panelOculto = false;
        const contenedor = obtenerContenedor();
        if (contenedor) {
            contenedor.classList.remove("d-none");
        }

        renderizarNotificacion(notificacion);
        actualizarBadge();

        if (esNueva && listenerActual) {
            try {
                await listenerActual.invokeMethodAsync("SincronizarEstadoAsync");
            } catch (err) {
                console.error("No se pudo sincronizar la vista:", err);
            }
        }
    });

    connection.onreconnecting(() => {
        console.warn("SignalR: Reconectando...");
    });

    connection.onreconnected(() => {
        console.info("SignalR: Conectado");
    });

    async function startConnection() {
        configurarBotonToggle();
        cargarGuardadas();

        if (iniciada) {
            return;
        }
        iniciada = true;
        try {
            await connection.start();
            console.info("SignalR: Conectado a /notificacionHub");
        } catch (error) {
            iniciada = false;
            console.error("SignalR: Error de conexion", error);
        }
    }

    window.notificacionesSignalR = {
        registrar: function (dotNetHelper) {
            listenerActual = dotNetHelper;
            startConnection();
        },
        desregistrar: function () {
            listenerActual = null;
        }
    };

    if (window.Blazor && typeof window.Blazor.addEventListener === "function") {
        window.Blazor.addEventListener("enhancedload", () => {
            if (obtenerContenedor()) {
                startConnection();
            }
        });
    }

    if (obtenerContenedor()) {
        startConnection();
    }
})();
