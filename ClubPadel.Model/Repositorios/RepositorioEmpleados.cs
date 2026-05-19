using System;
using System.Collections.Generic;
using System.Linq;

namespace ClubPadel.Model.Repositorios
{
    /// <summary>
    /// Repositorio para operaciones CRUD sobre la tabla Empleados.
    /// </summary>
    public class RepositorioEmpleados
    {
        /// <summary>
        /// Obtiene todos los empleados activos
        /// </summary>
        public List<Empleados> ObtenerTodos()
        {
            using (var db = new ClubPadelEntities())
            {
                return db.Empleados.Where(e => e.Activo == true).ToList();
            }
        }

        /// <summary>
        /// Obtiene todos los empleados incluyendo los inactivos
        /// </summary>
        public List<Empleados> ObtenerTodosConInactivos()
        {
            using (var db = new ClubPadelEntities())
            {
                return db.Empleados.ToList();
            }
        }

        /// <summary>
        /// Busca un empleado por su ID
        /// </summary>
        public Empleados ObtenerPorId(int id)
        {
            using (var db = new ClubPadelEntities())
            {
                return db.Empleados.Find(id);
            }
        }

        /// <summary>
        /// Inserta un nuevo empleado
        /// </summary>
        public void Insertar(Empleados empleado)
        {
            using (var db = new ClubPadelEntities())
            {
                empleado.Activo = true;
                db.Empleados.Add(empleado);
                db.SaveChanges();
            }
        }

        /// <summary>
        /// Actualiza los datos de un empleado existente
        /// </summary>
        public void Actualizar(Empleados empleado)
        {
            using (var db = new ClubPadelEntities())
            {
                var existente = db.Empleados.Find(empleado.IdEmpleado);
                if (existente == null) return;

                existente.Nombre = empleado.Nombre;
                existente.Usuario = empleado.Usuario;
                existente.Rol = empleado.Rol;
                existente.Activo = empleado.Activo;
                db.SaveChanges();
            }
        }

        /// <summary>
        /// Desactiva un empleado (SoftDelete)
        /// </summary>
        public void Desactivar(int id)
        {
            using (var db = new ClubPadelEntities())
            {
                var empleado = db.Empleados.Find(id);
                if (empleado == null) return;

                empleado.Activo = false;
                db.SaveChanges();
            }
        }
    }
}
