using HelpDesk.Models;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Data
{
    public class HelpDeskContext : DbContext
    {
        public HelpDeskContext(DbContextOptions<HelpDeskContext> options) : base(options)
        {}
        public DbSet<Setor> Setor { get; set; }
        public DbSet<Status> Status { get; set; }
        public DbSet<Permissao> Permissao { get; set; }
        public DbSet<Prioridade> Prioridade { get; set; }
        public DbSet<Categoria> Categoria { get; set; }
        public DbSet<AtendimentoCanal> AtendimentoCanal { get; set; }
        public DbSet<Usuario> Usuario { get; set; }
        public DbSet<Ticket> Ticket { get; set; }
        public DbSet<AtendimentoRegistro> AtendimentoRegistro { get; set; }
        public DbSet<AtendimentoBotRegistro> AtendimentoBotRegistro { get; set; }
        public DbSet<AtendimentoBotAvaliacao> AtendimentoBotAvaliacao { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Setor>(entity =>
            {
                entity.ToTable("Setor");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.DataCadastro).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.Ativo).HasDefaultValue(true);
                entity.Property(e => e.Descricao).IsRequired().HasMaxLength(30);
            });

            modelBuilder.Entity<Status>(entity =>
            {
                entity.ToTable("Status");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.DataCadastro).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.Ativo).HasDefaultValue(true);
                entity.Property(e => e.Descricao).IsRequired().HasMaxLength(30);
            });

            modelBuilder.Entity<Permissao>(entity =>
            {
                entity.ToTable("Permissao");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.DataCadastro).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.Ativo).HasDefaultValue(true);
                entity.Property(e => e.Descricao).IsRequired().HasMaxLength(50);
            });

            modelBuilder.Entity<Prioridade>(entity =>
            {
                entity.ToTable("Prioridade");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.DataCadastro).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.Ativo).HasDefaultValue(true);
                entity.Property(e => e.Descricao).IsRequired().HasMaxLength(20);
                entity.Property(e => e.NivelPrioridade).IsRequired();
            });

            modelBuilder.Entity<Categoria>(entity =>
            {
                entity.ToTable("Categoria");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.DataCadastro).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.Ativo).HasDefaultValue(true);
                entity.Property(e => e.Descricao).IsRequired().HasMaxLength(30);
            });

            modelBuilder.Entity<AtendimentoCanal>(entity =>
            {
                entity.ToTable("AtendimentoCanal");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.DataCadastro).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.Ativo).HasDefaultValue(true);
                entity.Property(e => e.Descricao).IsRequired().HasMaxLength(30);
            });

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("Usuario");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.DataCadastro).HasDefaultValueSql("GETDATE()").HasColumnType("DATE");
                entity.Property(e => e.Status).HasDefaultValue(true);
                entity.Property(e => e.Matricula).IsRequired().HasMaxLength(20);
                entity.HasIndex(e => e.Matricula).IsUnique();
                entity.Property(e => e.Nome).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Sobrenome).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Apelido).HasMaxLength(50);
                entity.Property(e => e.EmailCorporativo).IsRequired().HasMaxLength(120);
                entity.HasIndex(e => e.EmailCorporativo).IsUnique();
                entity.Property(e => e.CelularCorporativo).HasMaxLength(20);
                entity.Property(e => e.Tipo).HasMaxLength(20);
                entity.Property(e => e.Senha).IsRequired().HasMaxLength(255);

                entity.HasOne(e => e.Setor)
                    .WithMany()
                    .HasForeignKey(e => e.FK_Setor)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Permissao)
                    .WithMany()
                    .HasForeignKey(e => e.FK_Permissao)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Ticket>(entity =>
            {
                entity.ToTable("Ticket");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.DataCadastro).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.Titulo).IsRequired().HasMaxLength(60);

                entity.HasOne(e => e.UsuarioSolicitante)
                    .WithMany()
                    .HasForeignKey(e => e.FK_UsuarioSolicitante)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Status)
                    .WithMany()
                    .HasForeignKey(e => e.FK_Status)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Categoria)
                    .WithMany()
                    .HasForeignKey(e => e.FK_Categoria)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Setor)
                    .WithMany()
                    .HasForeignKey(e => e.FK_Setor)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Prioridade)
                    .WithMany()
                    .HasForeignKey(e => e.FK_Prioridade)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<AtendimentoRegistro>(entity =>
            {
                entity.ToTable("AtendimentoRegistro");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.DataCadastro).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.ResumoAtendimento).HasMaxLength(1000);
                entity.Property(e => e.DataConclusao);

                entity.HasOne(e => e.Ticket)
                    .WithMany()
                    .HasForeignKey(e => e.FK_Ticket)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Tecnico)
                    .WithMany()
                    .HasForeignKey(e => e.FK_Tecnico)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.AtendimentoCanal)
                    .WithMany()
                    .HasForeignKey(e => e.FK_AtendimentoCanal)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<AtendimentoBotRegistro>(entity =>
            {
                entity.ToTable("AtendimentoBotRegistro");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.DataCadastro).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.SolicitacaoUser).HasMaxLength(560);
                entity.Property(e => e.RespostaBot).HasMaxLength(560);

                entity.HasOne(e => e.Ticket)
                    .WithMany()
                    .HasForeignKey(e => e.FK_Ticket)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Tecnico)
                    .WithMany()
                    .HasForeignKey(e => e.FK_Tecnico)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.AtendimentoCanal)
                    .WithMany()
                    .HasForeignKey(e => e.FK_AtendimentoCanal)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<AtendimentoBotAvaliacao>(entity =>
            {
                entity.ToTable("AtendimentoBotAvaliacao");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.DataCadastro).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.Nota);

                entity.HasOne(e => e.AtendimentoBotRegistro)
                    .WithMany()
                    .HasForeignKey(e => e.FK_AtendimentoBotRegistro)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
