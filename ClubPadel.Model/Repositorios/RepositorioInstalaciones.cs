using System;
using System.Collections.Generic;
using System.Linq;

namespace ClubPadel.Model.Repositorios
{
    /// <summary>
    /// Repositorio para operaciones CRUD sobre la tabla Instalaciones.
    /// </summary>
    public class RepositorioInstalaciones
    {
        /// <summary>
        /// Obtiene todas las instalaciones activas
        /// </summary>
        public List<Instalaciones> ObtenerTodas()
        {
            using (var db = new ClubPadelEntities())
            {
                return db.Instalaciones.Where(i => i.Activa == true).ToList();
            }
        }

        /// <summary>
        /// Obtiene todas las instalaciones incluyendo las inactivas
        /// </summary>
        public List<Instalaciones> ObtenerTodasConInactivas()
        {
            using (var db = new ClubPadelEntities())
            {
                return db.Instalaciones.ToList();
            }
        }

        /// <summary>
        /// Busca una instalación por su ID
        /// </summary>
        public Instalaciones ObtenerPorId(int id)
        {
            using (var db = new ClubPadelEntities())
            {
                return db.Instalaciones.Find(id);
            }
        }

        /// <summary>
        /// Inserta una nueva instalación
        /// </summary>
        public void Insertar(Instalaciones instalacion)
        {
            using (var db = new ClubPadelEntities())
            {
                instalacion.Activa = true;
                db.Instalaciones.Add(instalacion);
                db.SaveChanges();
            }
        }

        /// <summary>
        /// Actualiza los datos de una instalación existente
        /// </summary>
        public void Actualizar(Instalaciones instalacion)
        {
            using (var db = new ClubPadelEntities())
            {
                var existente = db.Instalaciones.Find(instalacion.IdInstalacion);
                if (existente == null) return;

                existente.Nombre = instalacion.Nombre;
                existente.Tipo = instalacion.Tipo;
                existente.PrecioHora = instalacion.PrecioHora;
                existente.Activa = instalacion.Activa;
                db.SaveChanges();
            }
        }

        /// <summary>
        /// Desactiva una instalación (SoftDelete)
        /// </summary>
        public void Desactivar(int id)
        {
            using (var db = new ClubPadelEntities())
            {
                var instalacion = db.Instalaciones.Find(id);
                if (instalacion == null) return;

                instalacion.Activa = false;
                db.SaveChanges();
            }
        }

        /// <summary>
        /// Comprueba si la instalación tiene reservas futuras activas.
        /// Se usa antes de desactivarla para evitar inconsistencias.
        /// </summary>
        public bool TieneReservasFuturas(int idInstalacion)
        {
            using (var db = new ClubPadelEntities())
            {
                var hoy = DateTime.Today;
                return db.Reservas.Any(r =>
                    r.IdInstalacion == idInstalacion &&
                    r.Fecha >= hoy &&
                    r.Estado != "Cancelada");
            }
        }
    }
}
