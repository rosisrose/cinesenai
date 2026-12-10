using System;
using System.Collections.Generic;
using API_CINESENAI.Models;
using Microsoft.EntityFrameworkCore;

namespace API_CINESENAI.Contexts;

public partial class CineSenaiContext : DbContext
{
    public CineSenaiContext(DbContextOptions<CineSenaiContext> options)
        : base(options)
    {
    }

   


    public virtual DbSet<Avaliacoes> Avaliacoes { get; set; }

    public virtual DbSet<Filmes> Filmes { get; set; }

    public virtual DbSet<Reservas> Reservas { get; set; }

    public virtual DbSet<Salas> Salas { get; set; }

    public virtual DbSet<Sessoes> Sessoes { get; set; }

    public virtual DbSet<Usuarios> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        

            

        modelBuilder.Entity<Avaliacoes>(entity =>
        {
            entity.ToTable("avaliacoes");

            entity.HasIndex(e => new { e.FilmeId, e.UsuarioId }, "UQ_avaliacoes_filme_usuario").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Comentario)
                .HasMaxLength(1000)
                .HasColumnName("comentario");
            entity.Property(e => e.CriadoEm)
                .HasPrecision(0)
                .HasColumnName("criado_em");
            entity.Property(e => e.FilmeId).HasColumnName("filme_id");
            entity.Property(e => e.Nota).HasColumnName("nota");
            entity.Property(e => e.UsuarioId).HasColumnName("usuario_id");

            entity.HasOne(d => d.Filme).WithMany(p => p.Avaliacoes)
                .HasForeignKey(d => d.FilmeId)
                .HasConstraintName("FK_avaliacoes_filmes");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Avaliacoes)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_avaliacoes_usuarios");
        });

        modelBuilder.Entity<Filmes>(entity =>
        {
            entity.ToTable("filmes");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Descricao)
                .HasMaxLength(2000)
                .HasColumnName("descricao");
            entity.Property(e => e.DuracaoMinutos).HasColumnName("duracao_minutos");
            entity.Property(e => e.Genero)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("genero");
            entity.Property(e => e.Titulo)
                .HasMaxLength(200)
                .HasColumnName("titulo");
            entity.Property(e => e.UrlPoster)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("url_poster");
        });

        modelBuilder.Entity<Reservas>(entity =>
        {
            entity.ToTable("reservas");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CriadoEm)
                .HasPrecision(0)
                .HasColumnName("criado_em");
            entity.Property(e => e.PrecoUnitario)
                .HasColumnType("decimal(8, 2)")
                .HasColumnName("preco_unitario");
            entity.Property(e => e.SessaoId).HasColumnName("sessao_id");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("status");
            entity.Property(e => e.UsuarioId).HasColumnName("usuario_id");

            entity.HasOne(d => d.Sessao).WithMany(p => p.Reservas)
                .HasForeignKey(d => d.SessaoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_reservas_sessoes");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Reservas)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_reservas_usuarios");

            
        });

        modelBuilder.Entity<Salas>(entity =>
        {
            entity.ToTable("salas");

            entity.HasIndex(e => e.Nome, "UQ_salas_nome").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.AssentosPorFileira).HasColumnName("assentos_por_fileira");
            entity.Property(e => e.Fileiras).HasColumnName("fileiras");
            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .HasColumnName("nome");
            entity.Property(e => e.TotalAssentos).HasColumnName("total_assentos");
        });

        modelBuilder.Entity<Sessoes>(entity =>
        {
            entity.ToTable("sessoes");

            entity.HasIndex(e => new { e.SalaId, e.Inicio }, "UQ_sessoes_sala_inicio").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.FilmeId).HasColumnName("filme_id");
            entity.Property(e => e.Fim)
                .HasPrecision(0)
                .HasColumnName("fim");
            entity.Property(e => e.Inicio)
                .HasPrecision(0)
                .HasColumnName("inicio");
            entity.Property(e => e.Preco)
                .HasColumnType("decimal(8, 2)")
                .HasColumnName("preco");
            entity.Property(e => e.SalaId).HasColumnName("sala_id");

            entity.HasOne(d => d.Filme).WithMany(p => p.Sessoes)
                .HasForeignKey(d => d.FilmeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_sessoes_filmes");

            entity.HasOne(d => d.Sala).WithMany(p => p.Sessoes)
                .HasForeignKey(d => d.SalaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_sessoes_salas");
        });

        modelBuilder.Entity<Usuarios>(entity =>
        {
            entity.ToTable("usuarios");

            entity.HasIndex(e => e.Email, "UQ_usuarios_email").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Cargo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("cargo");
            entity.Property(e => e.CriadoEm)
                .HasPrecision(0)
                .HasColumnName("criado_em");
            entity.Property(e => e.Email)
                .HasMaxLength(254)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .HasColumnName("nome");
            entity.Property(e => e.SenhaHash)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("senha_hash");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
