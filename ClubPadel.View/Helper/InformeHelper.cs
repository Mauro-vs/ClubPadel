using ClubPadel.Model;
using ClubPadel.View.Informes.Dataset;
using System;
using System.Linq;

namespace ClubPadel.View.Helper
{
    /// <summary>
    /// Clase auxiliar que carga los datos de la base de datos
    /// y los prepara en DataSets tipados para los informes Crystal Reports.
    /// </summary>
    public class InformeHelper
    {
        /// <summary>
        /// Carga los socios activos para el informe de listado.
        /// </summary>
        /// <returns>DataSet tipado con los socios activos ordenados por apellido</returns>
        public DsSocios CargarSociosActivos()
        {
            var ds = new DsSocios();

            using (var db = new ClubPadelEntities())
            {
                var socios = db.Socios
                               .Where(s => s.Activo == true)
                               .OrderBy(s => s.Apellidos)
                               .ToList();

                foreach (var s in socios)
                {
                    ds.Socio.Rows.Add(
                        s.IdSocio,
                        s.Nombre,
                        s.Apellidos,
                        s.DNI,
                        s.Telefono,
                        s.Email,
                        s.FechaAlta
                    );
                }
            }

            return ds;
        }

        /// <summary>
        /// Carga las reservas agrupadas por instalación.
        /// </summary>
        /// <returns>DataSet tipado con todas las reservas ordenadas por instalación y fecha</returns>
        public DsReservasPorInstalacion CargarReservasPorInstalacion()
        {
            var ds = new DsReservasPorInstalacion();

            using (var db = new ClubPadelEntities())
            {
                var reservas = db.Reservas
                                 .Include("Socios")
                                 .Include("Instalaciones")
                                 .OrderBy(r => r.Instalaciones.Nombre)
                                 .ThenBy(r => r.Fecha)
                                 .ToList();

                foreach (var r in reservas)
                {
                    ds.ReservasPorInstalacion.Rows.Add(
                        r.IdReserva,
                        r.Instalaciones.Nombre,
                        r.Socios.Nombre + " " + r.Socios.Apellidos,
                        r.Fecha,
                        r.HoraInicio.ToString(),
                        r.HoraFin.ToString(),
                        r.Estado
                    );
                }
            }

            return ds;
        }

        /// <summary>
        /// Carga los ingresos mensuales a partir de las cuotas pagadas.
        /// Agrupa por mes y año calculando el total recaudado.
        /// </summary>
        /// <returns>DataSet tipado con los ingresos agrupados por mes y año</returns>
        public DsIngresosMensuales CargarIngresosMensuales()
        {
            var ds = new DsIngresosMensuales();

            using (var db = new ClubPadelEntities())
            {
                var ingresos = db.Cuotas
                                 .Where(c => c.Pagado == true &&
                                             c.Mes != null &&
                                             c.Año != null)
                                 .ToList()
                                 .GroupBy(c => new
                                 {
                                     Mes = c.Mes.Value,
                                     Anyo = c.Año.Value
                                 })
                                 .OrderBy(g => g.Key.Anyo)
                                 .ThenBy(g => g.Key.Mes);

                foreach (var grupo in ingresos)
                {
                    ds._DsIngresosMensuales.Rows.Add(
                        grupo.Key.Mes,
                        grupo.Key.Anyo,
                        grupo.Sum(c => c.Importe ?? 0),
                        grupo.Count()
                    );
                }
            }

            return ds;
        }

        /// <summary>
        /// Carga todas las reservas ordenadas por fecha para el informe de listado.
        /// </summary>
        /// <returns>DataSet tipado con todas las reservas ordenadas por fecha</returns>
        public DsReservasFecha CargarTodasLasReservas()
        {
            var ds = new DsReservasFecha();

            using (var db = new ClubPadelEntities())
            {
                var reservas = db.Reservas
                                 .Include("Socios")
                                 .Include("Instalaciones")
                                 .OrderBy(r => r.Fecha)
                                 .ToList();

                foreach (var r in reservas)
                {
                    ds._DsReservasFecha.Rows.Add(
                        r.IdReserva,
                        r.Socios.Nombre + " " + r.Socios.Apellidos,
                        r.Instalaciones.Nombre,
                        r.Fecha,
                        r.HoraInicio.ToString(),
                        r.HoraFin.ToString(),
                        r.Estado
                    );
                }
            }

            return ds;
        }
    }
}