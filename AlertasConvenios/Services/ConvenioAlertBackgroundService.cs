using AlertasConvenios.Data;
using AlertasConvenios.Models;
using Microsoft.EntityFrameworkCore;

namespace AlertasConvenios.Services;

public class ConvenioAlertBackgroundService(
    IServiceProvider serviceProvider,
    ILogger<ConvenioAlertBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcesarAlertasAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error procesando alertas de convenios");
            }

            await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
        }
    }

    private async Task ProcesarAlertasAsync(CancellationToken cancellationToken)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var emailSender = scope.ServiceProvider.GetRequiredService<IEmailSender>();
        var today = DateTime.UtcNow.Date;

        var convenios = await context.Convenios.ToListAsync(cancellationToken);

        foreach (var convenio in convenios)
        {
            var diasRestantes = (convenio.FechaVencimiento.Date - today).TotalDays;

            if (diasRestantes <= 30 && diasRestantes > 20 && !convenio.AlertaUnMesEnviada)
            {
                await emailSender.SendEmailAsync(
                    convenio.CorreoNotificacion,
                    $"Alerta preventiva: convenio {convenio.Nombre}",
                    $"<p>El convenio <strong>{convenio.Nombre}</strong> vence en {diasRestantes:0} días ({convenio.FechaVencimiento:dd/MM/yyyy}).</p><p>Estado semáforo: <strong>NARANJA</strong>.</p>");

                convenio.AlertaUnMesEnviada = true;
            }

            if (diasRestantes <= 20 && !convenio.AlertaVeinteDiasEnviada)
            {
                await emailSender.SendEmailAsync(
                    convenio.CorreoNotificacion,
                    $"ALERTA ROJA: convenio {convenio.Nombre}",
                    $"<p>El convenio <strong>{convenio.Nombre}</strong> vence en {diasRestantes:0} días ({convenio.FechaVencimiento:dd/MM/yyyy}).</p><p>Estado semáforo: <strong>ROJO</strong>.</p>");

                convenio.AlertaVeinteDiasEnviada = true;
            }
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
