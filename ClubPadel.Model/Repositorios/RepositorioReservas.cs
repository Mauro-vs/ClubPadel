using System;
using System.Collections.Generic;
using System.Linq;

namespace ClubPadel.Model.Repositorios
{
    /// <summary>
    /// Repositorio para operaciones CRUD sobre la tabla Reservas.
    /// </summary>
    public class RepositorioReservas
    {
        /// <summary>
        /// Obtiene todas las reservas con sus datos relacionados
        /// </summary>
        public List<Reservas> ObtenerTodas()
        {
            using (var db = new ClubPadelEntities())
            {
                return db.Reservas
                         .Include("Socios")
                         .Include("Instalaciones")
                         .Include("Empleados")
                         .ToList();
            }
        }

        /// <summary>
        /// Obtiene las reservas de una fecha concreta
        /// </summary>
        public List<Reservas> ObtenerPorFecha(DateTime fecha)
        {
            using (var db = new ClubPadelEntities())
            {
                return db.Reservas
                         .Include("Socios")
                         .Include("Instalaciones")
                         .Where(r => r.Fecha == fecha)
                         .ToList();
            }
        }

        /// <summary>
        /// Obtiene las reservas entre dos fechas
        /// </summary>
        public List<Reservas> ObtenerPorRangoFechas(DateTime desde, DateTime hasta)
        {
            using (var db = new ClubPadelEntities())
            {
                return db.Reservas
                         .Include("Socios")
                         .Include("Instalaciones")
                         .Where(r => r.Fecha >= desde && r.Fecha <= hasta)
                         .ToList();
            }
        }

        /// <summary>
        /// Busca una reserva por su ID
        /// </summary>
        public Reservas ObtenerPorId(int id)
        {
            using (var db = new ClubPadelEntities())
            {
                return db.Reservas
                         .Include("Socios")
                         .Include("Instalaciones")
                         .FirstOrDefault(r => r.IdReserva == id);
            }
        }

        /// <summary>
        /// Inserta una nueva reserva
        /// </summary>
        public void Insertar(Reservas reserva)
        {
            using (var db = new ClubPadelEntities())
            {
                reserva.Estado = "Confirmada";
                db.Reservas.Add(reserva);
                db.SaveChanges();
            }
        }

        /// <summary>
        /// Actualiza el estado u otros datos de una reserva
        /// </summary>
        public void Actualizar(Reservas reserva)
        {
            using (var db = new ClubPadelEntities())
            {
                var existente = db.Reservas.Find(reserva.IdReserva);
                if (existente == null) return;

                existente.IdSocio = reserva.IdSocio;
                existente.IdInstalacion = reserva.IdInstalacion;
                existente.IdEmpleado = reserva.IdEmpleado;
                existente.Fecha = reserva.Fecha;
                existente.HoraInicio = reserva.HoraInicio;
                existente.HoraFin = reserva.HoraFin;
                existente.Estado = reserva.Estado;
                db.SaveChanges();
            }
        }

        /// <summary>
        /// Cancela una reserva cambiando su estado
        /// </summary>
        public void Cancelar(int id)
        {
            using (var db = new ClubPadelEntities())
            {
                var reserva = db.Reservas.Find(id);
                if (reserva == null) return;

                reserva.Estado = "Cancelada";
                db.SaveChanges();
            }
        }

        /// <summary>
        /// Comprueba si una instalación ya tiene una reserva confirmada
        /// que se solape con el horario indicado en la fecha dada.
        /// Se usa antes de insertar o actualizar una reserva.
        /// </summary>
        /// <param name="idInstalacion">Instalación a comprobar</param>
        /// <param name="fecha">Fecha de la reserva</param>
        /// <param name="horaInicio">Hora de inicio del nuevo tramo</param>
        /// <param name="horaFin">Hora de fin del nuevo tramo</param>
        /// <param name="idReservaExcluir">ID de la reserva actual al editar (0 si es nueva)</param>
        /// <returns>True si existe solapamiento, false si el horario está libre</returns>
        public bool ExisteSolapamiento(int idInstalacion, DateTime fecha,
                                       TimeSpan horaInicio, TimeSpan horaFin,
                                       int idReservaExcluir = 0)
        {
            using (var db = new ClubPadelEntities())
            {
                return db.Reservas.Any(r =>
                    r.IdInstalacion == idInstalacion &&
                    r.Fecha == fecha &&
                    r.Estado != "Cancelada" &&
                    r.IdReserva != idReservaExcluir &&
                    r.HoraInicio < horaFin &&
                    r.HoraFin > horaInicio);
            }
        }
    }
}
