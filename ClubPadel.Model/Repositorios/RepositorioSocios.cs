using System;
using System.Collections.Generic;
using System.Linq;

namespace ClubPadel.Model.Repositorios
{
    /// <summary>
    /// Repositorio para operaciones CRUD sobre la tabla Socios.
    /// </summary>
    public class RepositorioSocios
    {
        /// <summary>
        /// Obtiene todos los socios activos
        /// </summary>
        public List<Socios> ObtenerTodos()
        {
            using (var db = new ClubPadelEntities())
            {
                return db.Socios.Where(s => s.Activo == true).ToList();
            }
        }

        /// <summary>
        /// Obtiene todos los socios incluyendo los dados de baja
        /// </summary>
        public List<Socios> ObtenerTodosConInactivos()
        {
            using (var db = new ClubPadelEntities())
            {
                return db.Socios.ToList();
            }
        }

        /// <summary>
        /// Busca un socio por su ID
        /// </summary>
        public Socios ObtenerPorId(int id)
        {
            using (var db = new ClubPadelEntities())
            {
                return db.Socios.Find(id);
            }
        }

        /// <summary>
        /// Inserta un nuevo socio en la base de datos
        /// </summary>
        public void Insertar(Socios socio)
        {
            using (var db = new ClubPadelEntities())
            {
                socio.FechaAlta = DateTime.Now;
                socio.Activo = true;
                db.Socios.Add(socio);
                db.SaveChanges();
            }
        }

        /// <summary>
        /// Actualiza los datos de un socio existente
        /// </summary>
        public void Actualizar(Socios socio)
        {
            using (var db = new ClubPadelEntities())
            {
                var existente = db.Socios.Find(socio.IdSocio);
                if (existente == null) return;

                existente.Nombre = socio.Nombre;
                existente.Apellidos = socio.Apellidos;
                existente.DNI = socio.DNI;
                existente.Telefono = socio.Telefono;
                existente.Email = socio.Email;
                existente.Activo = socio.Activo;
                db.SaveChanges();
            }
        }

        /// <summary>
        /// Da de baja a un socio (SoftDelete)
        /// </summary>
        public void Desactivar(int id)
        {
            using (var db = new ClubPadelEntities())
            {
                var socio = db.Socios.Find(id);
                if (socio == null) return;

                socio.Activo = false;
                db.SaveChanges();
            }
        }

        /// <summary>
        /// Comprueba si un socio tiene todas las cuotas pagadas
        /// </summary>
        public bool TieneCuotasAlDia(int idSocio)
        {
            using (var db = new ClubPadelEntities())
            {
                return !db.Cuotas.Any(c => c.IdSocio == idSocio && c.Pagado == false);
            }
        }

        /// <summary>
        /// Comprueba si el socio tiene reservas futuras activas.
        /// Se usa antes de darle de baja para evitar inconsistencias.
        /// </summary>
        public bool TieneReservasFuturas(int idSocio)
        {
            using (var db = new ClubPadelEntities())
            {
                var hoy = DateTime.Today;
                return db.Reservas.Any(r =>
                    r.IdSocio == idSocio &&
                    r.Fecha >= hoy &&
                    r.Estado != "Cancelada");
            }
        }
    }
}
