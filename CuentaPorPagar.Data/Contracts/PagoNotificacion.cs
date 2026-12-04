namespace CuentasPorPagar.Data.Contracts;

public sealed record PagoNotificacion(
    int PagoId,
    int FacturaId,
    int NumFactura,
    string EstadoPago,
    string EstadoFactura,
    double Monto,
    string Mensaje,
    string DestinatarioRol,
    DateTimeOffset EnviadoEn,
    string UrlDestino = "");
