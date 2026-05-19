using ClubPadel.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ClubPadel.Model.Repositorios
{
    /// <summary>
    /// Repositorio para operaciones sobre la tabla Cuotas.
    /// Gestiona la creación, consulta y pago de cuotas mensuales.
    /// </summary>
    public class RepositorioCuotas
    {
        /// <summary>
        /// Obtiene todas las cuotas con datos del socio.
        /// </summary>
        /// <returns>Lista completa de cuotas con información del socio</returns>
        public List<Cuotas> ObtenerTodas()
        {
            using (var db = new ClubPadelEntities())
            {
                return db.Cuotas.Include("Socios").ToList();
            }
        }

        /// <summary>
        /// Obtiene las cuotas pendientes de pago.
        /// </summary>
        /// <returns>Lista de cuotas con Pagado = false</returns>
        public List<Cuotas> ObtenerPendientes()
        {
            using (var db = new ClubPadelEntities())
            {
                return db.Cuotas
                         .Include("Socios")
                         .Where(c => c.Pagado == false)
                         .ToList();
            }
        }

        /// <summary>
        /// Obtiene las cuotas de un socio concreto.
        /// </summary>
        /// <param name="idSocio">ID del socio a consultar</param>
        /// <returns>Lista de cuotas del socio indicado</returns>
        public List<Cuotas> ObtenerPorSocio(int idSocio)
        {
            using (var db = new ClubPadelEntities())
            {
                return db.Cuotas
                         .Where(c => c.IdSocio == idSocio)
                         .ToList();
            }
        }

        /// <summary>
        /// Inserta una nueva cuota manual en la base de datos.
        /// La marca automáticamente como no pagada.
        /// </summary>
        /// <param name="cuota">Objeto Cuotas con los datos a insertar</param>
        public void Insertar(Cuotas cuota)
        {
            using (var db = new ClubPadelEntities())
            {
                cuota.Pagado = false;
                db.Cuotas.Add(cuota);
                db.SaveChanges();
            }
        }

        /// <summary>
        /// Marca una cuota como pagada registrando la fecha de pago actual.
        /// </summary>
        /// <param name="idCuota">ID de la cuota a marcar como pagada</param>
        public void MarcarComoPagada(int idCuota)
        {
            using (var db = new ClubPadelEntities())
            {
                var cuota = db.Cuotas.Find(idCuota);
                if (cuota == null) return;

                cuota.Pagado = true;
                cuota.FechaPago = DateTime.Now;
                db.SaveChanges();
            }
        }

        /// <summary>
        /// Elimina una cuota solo si no está pagada.
        /// Las cuotas ya pagadas no se pueden eliminar.
        /// </summary>
        /// <param name="idCuota">ID de la cuota a eliminar</param>
        public void Eliminar(int idCuota)
        {
            using (var db = new ClubPadelEntities())
            {
                var cuota = db.Cuotas.Find(idCuota);
                if (cuota == null || cuota.Pagado == true) return;

                db.Cuotas.Remove(cuota);
                db.SaveChanges();
            }
        }

        /// <summary>
        /// Comprueba si ya existe una cuota para un socio en un mes y año concretos.
        /// Se usa para evitar duplicados en la generación masiva.
        /// </summary>
        /// <param name="idSocio">ID del socio a comprobar</param>
        /// <param name="mes">Número del mes (1-12)</param>
        /// <param name="anyo">Año de la cuota</param>
        /// <returns>True si ya existe la cuota, false si no existe</returns>
        public bool ExisteCuota(int idSocio, int mes, int anyo)
        {
            using (var db = new ClubPadelEntities())
            {
                return db.Cuotas.Any(c =>
                    c.IdSocio == idSocio &&
                    c.Mes == (int?)mes &&
                    c.Año == (int?)anyo);
            }
        }

        /// <summary>
        /// Genera las cuotas mensuales para todos los socios activos
        /// calculando el importe según sus reservas del mes:
        /// duración de cada reserva × precio/hora de la instalación.
        /// Solo genera cuotas para socios que tengan reservas ese mes.
        /// No crea duplicados si ya existe la cuota.
        /// </summary>
        /// <param name="mes">Número del mes a generar (1-12)</param>
        /// <param name="anyo">Año de las cuotas a generar</param>
        /// <returns>Número de cuotas generadas</returns>
        public int GenerarCuotasMensuales(int mes, int anyo)
        {
            int cuotasGeneradas = 0;

            using (var db = new ClubPadelEntities())
            {
                // Obtener reservas confirmadas del mes con datos de instalación
                var reservasDelMes = db.Reservas
                    .Include("Instalaciones")
                    .Where(r =>
                        r.Fecha.HasValue &&
                        r.Fecha.Value.Month == mes &&
                        r.Fecha.Value.Year == anyo &&
                        r.Estado == "Confirmada")
                    .ToList();

                // Agrupar reservas por socio
                var reservasPorSocio = reservasDelMes
                    .GroupBy(r => r.IdSocio)
                    .ToList();

                foreach (var grupo in reservasPorSocio)
                {
                    // IdSocio en Reservas es int? en EF6
                    int idSocio = grupo.Key ?? 0;
                    if (idSocio == 0) continue;

                    // Comprobar si ya existe cuota para este socio/mes/año
                    bool yaExiste = db.Cuotas.Any(c =>
                        c.IdSocio == idSocio &&
                        c.Mes == (int?)mes &&
                        c.Año == (int?)anyo);

                    if (yaExiste) continue;

                    // Calcular importe total:
                    // Para cada reserva: horas × precio/hora de la instalación
                    decimal importeTotal = 0;

                    foreach (var reserva in grupo)
                    {
                        if (reserva.HoraInicio.HasValue &&
                            reserva.HoraFin.HasValue &&
                            reserva.Instalaciones != null &&
                            reserva.Instalaciones.PrecioHora.HasValue)
                        {
                            double horas = (reserva.HoraFin.Value
                                          - reserva.HoraInicio.Value).TotalHours;

                            importeTotal += (decimal)horas
                                           * reserva.Instalaciones.PrecioHora.Value;
                        }
                    }

                    // Solo generar cuota si el importe es mayor que 0
                    if (importeTotal > 0)
                    {
                        db.Cuotas.Add(new Cuotas
                        {
                            IdSocio = idSocio,
                            Mes = (int?)mes,
                            Año = (int?)anyo,
                            Importe = importeTotal,
                            Pagado = false
                        });
                        cuotasGeneradas++;
                    }
                }

                db.SaveChanges();
            }

            return cuotasGeneradas;
        }
    }
}