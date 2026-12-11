using System;
using System.Collections.Generic;
using API_CINESENAI.Models;
using Microsoft.EntityFrameworkCore;

namespace API_CINESENAI.Contexts;

public partial class ConcessionariaContext : DbContext
{
    public ConcessionariaContext(DbContextOptions<ConcessionariaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Assentos> Assentos { get; set; }

    public virtual DbSet<Avaliacoes> Avaliacoes { get; set; }

    public virtual DbSet<Filmes> Filmes { get; set; }

    public virtual DbSet<Reservas> Reservas { get; set; }

    public virtual DbSet<Salas> Salas { get; set; }

    public virtual DbSet<Sessoes> Sessoes { get; set; }

    public virtual DbSet<Usuarios> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Assentos>(entity =>
        {
            entity.ToTable("assentos", "CineSenai");

            entity.HasIndex(e => new { e.SalaId, e.Fileira, e.Numero }, "UQ_assentos_sala_fileira_numero").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
            entity.Property(e => e.Fileira)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("fileira");
            entity.Property(e => e.Numero).HasColumnName("numero");
            entity.Property(e => e.SalaId).HasColumnName("sala_id");

            entity.HasOne(d => d.Sala).WithMany(p => p.Assentos)
                .HasForeignKey(d => d.SalaId)
                .HasConstraintName("FK_assentos_salas");
        });

        modelBuilder.Entity<Avaliacoes>(entity =>
        {
            entity.ToTable("avaliacoes", "CineSenai");

            entity.HasIndex(e => new { e.UsuarioId, e.FilmeId }, "UQ_avaliacoes_usuario_filme").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
            entity.Property(e => e.Comentario)
                .HasMaxLength(1000)
                .HasColumnName("comentario");
            entity.Property(e => e.CriadoEm)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("criado_em");
            entity.Property(e => e.FilmeId).HasColumnName("filme_id");
            entity.Property(e => e.Nota).HasColumnName("nota");
            entity.Property(e => e.UsuarioId).HasColumnName("usuario_id");

            entity.HasOne(d => d.Filme).WithMany(p => p.Avaliacoes)
                .HasForeignKey(d => d.FilmeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_avaliacoes_filmes");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Avaliacoes)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_avaliacoes_usuarios");
        });

        modelBuilder.Entity<Filmes>(entity =>
        {
            entity.ToTable("filmes", "CineSenai");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
            entity.Property(e => e.Classificacao)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("classificacao");
            entity.Property(e => e.Descricao)
                .HasMaxLength(2000)
                .HasColumnName("descricao");
            entity.Property(e => e.Diretor)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("diretor");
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
            entity.ToTable("reservas", "CineSenai", tb => tb.HasTrigger("TR_reservas_congela_preco"));

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
            entity.Property(e => e.CriadoEm)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())")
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
                .HasConstraintName("FK_reservas_sessoes");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Reservas)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_reservas_usuarios");

            entity.HasMany(d => d.Assento).WithMany(p => p.Reserva)
                .UsingEntity<Dictionary<string, object>>(
                    "ReservaAssentos",
                    r => r.HasOne<Assentos>().WithMany()
                        .HasForeignKey("AssentoId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_reserva_assentos_assentos"),
                    l => l.HasOne<Reservas>().WithMany()
                        .HasForeignKey("ReservaId")
                        .HasConstraintName("FK_reserva_assentos_reservas"),
                    j =>
                    {
                        j.HasKey("ReservaId", "AssentoId");
                        j.ToTable("reserva_assentos", "CineSenai", tb => tb.HasTrigger("TR_reserva_assentos_mesma_sala"));
                        j.IndexerProperty<Guid>("ReservaId").HasColumnName("reserva_id");
                        j.IndexerProperty<Guid>("AssentoId").HasColumnName("assento_id");
                    });
        });

        modelBuilder.Entity<Salas>(entity =>
        {
            entity.ToTable("salas", "CineSenai");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
            entity.Property(e => e.AssentosPorFileira).HasColumnName("assentos_por_fileira");
            entity.Property(e => e.Fileiras).HasColumnName("fileiras");
            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .HasColumnName("nome");
            entity.Property(e => e.TotalAssentos)
                .HasComputedColumnSql("([fileiras]*[assentos_por_fileira])", true)
                .HasColumnName("total_assentos");
        });

        modelBuilder.Entity<Sessoes>(entity =>
        {
            entity.ToTable("sessoes", "CineSenai", tb =>
                {
                    tb.HasTrigger("TR_sessoes_historico_preco");
                    tb.HasTrigger("TR_sessoes_sem_sobreposicao");
                });

            entity.HasIndex(e => new { e.SalaId, e.Inicio }, "UQ_sessoes_sala_inicio").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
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
            entity.ToTable("usuarios", "CineSenai", tb => tb.HasTrigger("TR_usuarios_auditoria"));

            entity.HasIndex(e => e.Email, "UQ_usuarios_email").IsUnique();

            entity.HasIndex(e => e.Cpf, "Uk_CPF").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
            entity.Property(e => e.Cargo)
                .HasMaxLength(254)
                .IsUnicode(false)
                .HasDefaultValue("USUARIO")
                .HasColumnName("cargo");
            entity.Property(e => e.Cpf)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CPF");
            entity.Property(e => e.CriadoEm)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("criado_em");
            entity.Property(e => e.Email)
                .HasMaxLength(254)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Idade).HasColumnName("idade");
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nome");
            entity.Property(e => e.Senha)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("senha");
            entity.Property(e => e.Tipo)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("tipo");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
