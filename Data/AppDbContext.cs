using LibraryWebAPI.Extension;
using LibraryWebAPI.Model;
using LibraryWebAPI.Model.Enum;
using Microsoft.EntityFrameworkCore;

namespace LibraryWebAPI.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
   
    public DbSet<User> Users { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Library> Libraries { get; set; }
    public DbSet<LibraryBook> LibraryBooks { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Genre> Genres { get; set; }
    public DbSet<BookGenre> BookGenres { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<AuthorBook> AuthorBooks { get; set; }
    public DbSet<Image> Images { get; set; }
    public DbSet<Publisher> Publishers { get; set; }
    public DbSet<BookPublisher> BookPublishers { get; set; }
    public DbSet<BookLoanStatus> BookLoanStatus { get; set; }
    public DbSet<BookLoan> BookLoans { get; set; }
    


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        
        /*// MANY2MANY LIBRARY <--> BOOK
        modelBuilder.Entity<Library>()
            .HasMany(l => l.Books)
            .WithMany(b => b.Libraries)
            .UsingEntity<LibraryBook>(
                i => i
                    .HasOne(lb => lb.Book)
                    .WithMany()
                    .HasForeignKey(lb => lb.BookId),
                i => i
                    .HasOne(lb => lb.Library)
                    .WithMany()
                    .HasForeignKey(lb => lb.LibraryId),
                i =>
                {
                    i.HasKey(lb => new { lb.LibraryId, lb.BookId });
                }
                );*/
        // MANY2MANY BOOK <--> GENRE    
        modelBuilder.Entity<Book>()
            .HasMany(l => l.Genres)
            .WithMany(b => b.Books)
            .UsingEntity<BookGenre>(
                i => i
                    .HasOne(lb => lb.Genre)
                    .WithMany()
                    .HasForeignKey(lb => lb.GenreId),
                i => i
                    .HasOne(lb => lb.Book)
                    .WithMany()
                    .HasForeignKey(lb => lb.BookId),
                i =>
                {
                    i.HasKey(lb => new { lb.GenreId, lb.BookId });
                }
            );
        
        // MANY2MANY BOOK <--> AUTHOR    
        modelBuilder.Entity<Book>()
            .HasMany(l => l.Authors)
            .WithMany(b => b.Books)
            .UsingEntity<AuthorBook>(
                i => i
                    .HasOne(lb => lb.Author)
                    .WithMany()
                    .HasForeignKey(lb => lb.AuthorId),
                i => i
                    .HasOne(lb => lb.Book)
                    .WithMany()
                    .HasForeignKey(lb => lb.BookId),
                i =>
                {
                    i.HasKey(lb => new { lb.AuthorId, lb.BookId });
                }
            );
        // MANY2MANY BOOK <--> PUBLISHER    
        modelBuilder.Entity<Book>()
            .HasMany(l => l.Publishers)
            .WithMany(b => b.Books)
            .UsingEntity<BookPublisher>(
                i => i
                    .HasOne(lb => lb.Publisher)
                    .WithMany()
                    .HasForeignKey(lb => lb.PublisherId),
                i => i
                    .HasOne(lb => lb.Book)
                    .WithMany()
                    .HasForeignKey(lb => lb.BookId),
                i =>
                {
                    i.HasKey(lb => new { lb.PublisherId, lb.BookId });
                }
            );
        modelBuilder.Entity<Genre>().HasData(
            Enum.GetValues<GenreEnum>()
                .Select(e => new Genre()
                {
                    Id = (long)e + 1,
                    GenreName = e.ToString(),
                    DisplayName = e.GetDescription(),
                })
                .ToArray()
        );
        
        modelBuilder.Entity<Role>().HasData(
            Enum.GetValues<TypeRoleEnum>()
                .Select(e => new Role()
                {
                    Id = (long)e + 1,
                    RoleName = e.ToString(),
                    DisplayName = e.GetDescription(), 
                })
                .ToArray()
        );
        modelBuilder.Entity<BookLoanStatus>().HasData(
            Enum.GetValues<BookLoanStatusEnum>()
                .Select(e => new BookLoanStatus()
                {
                    Id = (long)e + 1,
                    StatusName = e.ToString(),
                    DisplayName = e.GetDescription(), 
                })
                .ToArray()
        );
    }
}
