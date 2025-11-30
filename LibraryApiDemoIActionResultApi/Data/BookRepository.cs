namespace LibraryApiDemoIActionResultApi.Data
{
    using LibraryApiDemoIActionResultApi.Models;

    public static class BookRepository
    {
        public static List<Book> Books { get; } = new List<Book>
        {
            new Book { Id = 1, Title = "1984", Author = "George Orwell", Year = 1949 },
            new Book { Id = 2, Title = "To Kill a Mockingbird", Author = "Harper Lee", Year = 1960 }
        };
    }
}
