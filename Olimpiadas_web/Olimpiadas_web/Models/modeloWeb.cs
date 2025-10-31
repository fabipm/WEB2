using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace Olimpiadas_web.Models
{
    public partial class modeloWeb : DbContext
    {
        public modeloWeb()
            : base("name=modeloWeb")
        {
        }

        public virtual DbSet<Carreras> Carreras { get; set; }
        public virtual DbSet<Delegados> Delegados { get; set; }
        public virtual DbSet<Deportes> Deportes { get; set; }
        public virtual DbSet<Deportistas> Deportistas { get; set; }
        public virtual DbSet<Equipo_Detalle> Equipo_Detalle { get; set; }
        public virtual DbSet<Equipos> Equipos { get; set; }
        public virtual DbSet<Eventos_Deportivos> Eventos_Deportivos { get; set; }
        public virtual DbSet<Facultades> Facultades { get; set; }
        public virtual DbSet<Resultados> Resultados { get; set; }
        public virtual DbSet<Roles> Roles { get; set; }
        public virtual DbSet<Sanciones> Sanciones { get; set; }
        public virtual DbSet<Usuarios> Usuarios { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Carreras>()
                .Property(e => e.nombre_carrera)
                .IsUnicode(false);

            modelBuilder.Entity<Carreras>()
                .Property(e => e.descripcion)
                .IsUnicode(false);

            modelBuilder.Entity<Deportes>()
                .Property(e => e.nombre_deporte)
                .IsUnicode(false);

            modelBuilder.Entity<Deportes>()
                .Property(e => e.tipo)
                .IsUnicode(false);

            modelBuilder.Entity<Deportes>()
                .Property(e => e.genero)
                .IsUnicode(false);

            modelBuilder.Entity<Deportes>()
                .Property(e => e.descripcion)
                .IsUnicode(false);

            modelBuilder.Entity<Deportes>()
                .HasMany(e => e.Delegados)
                .WithRequired(e => e.Deportes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Deportes>()
                .HasMany(e => e.Deportistas)
                .WithRequired(e => e.Deportes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Deportes>()
                .HasMany(e => e.Equipos)
                .WithRequired(e => e.Deportes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Deportes>()
                .HasMany(e => e.Eventos_Deportivos)
                .WithRequired(e => e.Deportes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Deportistas>()
                .Property(e => e.categoria)
                .IsUnicode(false);

            modelBuilder.Entity<Deportistas>()
                .Property(e => e.codigo_estudiante)
                .IsUnicode(false);

            modelBuilder.Entity<Deportistas>()
                .Property(e => e.seguro)
                .IsUnicode(false);

            modelBuilder.Entity<Deportistas>()
                .Property(e => e.estado)
                .IsUnicode(false);

            modelBuilder.Entity<Deportistas>()
                .HasMany(e => e.Equipo_Detalle)
                .WithRequired(e => e.Deportistas)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Equipo_Detalle>()
                .Property(e => e.posicion)
                .IsUnicode(false);

            modelBuilder.Entity<Equipos>()
                .Property(e => e.nombre_equipo)
                .IsUnicode(false);

            modelBuilder.Entity<Equipos>()
                .Property(e => e.genero)
                .IsUnicode(false);

            modelBuilder.Entity<Equipos>()
                .HasMany(e => e.Equipo_Detalle)
                .WithRequired(e => e.Equipos)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Eventos_Deportivos>()
                .Property(e => e.lugar)
                .IsUnicode(false);

            modelBuilder.Entity<Eventos_Deportivos>()
                .Property(e => e.tipo_evento)
                .IsUnicode(false);

            modelBuilder.Entity<Eventos_Deportivos>()
                .HasMany(e => e.Resultados)
                .WithRequired(e => e.Eventos_Deportivos)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Facultades>()
                .Property(e => e.nombre_facultad)
                .IsUnicode(false);

            modelBuilder.Entity<Facultades>()
                .Property(e => e.color_distintivo)
                .IsUnicode(false);

            modelBuilder.Entity<Facultades>()
                .Property(e => e.abreviacion)
                .IsUnicode(false);

            modelBuilder.Entity<Facultades>()
                .HasMany(e => e.Carreras)
                .WithRequired(e => e.Facultades)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Facultades>()
                .HasMany(e => e.Delegados)
                .WithRequired(e => e.Facultades)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Facultades>()
                .HasMany(e => e.Equipos)
                .WithRequired(e => e.Facultades)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Facultades>()
                .HasMany(e => e.Resultados)
                .WithRequired(e => e.Facultades)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Facultades>()
                .HasMany(e => e.Sanciones)
                .WithRequired(e => e.Facultades)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Roles>()
                .Property(e => e.nombre_rol)
                .IsUnicode(false);

            modelBuilder.Entity<Roles>()
                .Property(e => e.descripcion)
                .IsUnicode(false);

            modelBuilder.Entity<Roles>()
                .HasMany(e => e.Usuarios)
                .WithRequired(e => e.Roles)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Sanciones>()
                .Property(e => e.descripcion)
                .IsUnicode(false);

            modelBuilder.Entity<Usuarios>()
                .Property(e => e.codigo)
                .IsUnicode(false);

            modelBuilder.Entity<Usuarios>()
                .Property(e => e.nombre)
                .IsUnicode(false);

            modelBuilder.Entity<Usuarios>()
                .Property(e => e.apellido)
                .IsUnicode(false);

            modelBuilder.Entity<Usuarios>()
                .Property(e => e.dni)
                .IsFixedLength()
                .IsUnicode(false);

            modelBuilder.Entity<Usuarios>()
                .Property(e => e.correo)
                .IsUnicode(false);

            modelBuilder.Entity<Usuarios>()
                .Property(e => e.telefono)
                .IsUnicode(false);

            modelBuilder.Entity<Usuarios>()
                .Property(e => e.contrasena)
                .IsUnicode(false);

            modelBuilder.Entity<Usuarios>()
                .HasMany(e => e.Delegados)
                .WithRequired(e => e.Usuarios)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Usuarios>()
                .HasMany(e => e.Deportistas)
                .WithRequired(e => e.Usuarios)
                .WillCascadeOnDelete(false);
        }
    }
}
