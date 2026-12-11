using Library.Core.Domain;
using Library.Core.Dto;
using Library.Core.ServiceInterface;
using Library.Data;

namespace Libraytest
{
    public class LibraryTests : TestBase
    {
        [Fact]
        public async Task Should_AddBook()
        {
            BookDto dto = new()
            {
                Title = "Tarkvara testimine",
                Author = "Mari Tamm",
                IsAvailable = true

            };
            var result = await Svc<IBookServices>().Create(dto);

            Assert.NotNull(result);
            Assert.Equal(true, result.IsAvailable);

        }
        [Fact]
        public async Task Should_GetBooksByYear_WhenYearIs2020()
        {
            BookDto dtoA = new()
            {
                Title = "A",
                Author = "Autor A",
                PublishedYear = 2020
            };

            BookDto dtoB = new()
            {
                Title = "B",
                Author = "Autor B",
                PublishedYear = 2019
            };

            BookDto dtoC = new()
            {
                Title = "C",
                Author = "Autor C",
                PublishedYear = 2020
            };

            var result1 = await Svc<IBookServices>().Create(dtoA);
            var result2 = await Svc<IBookServices>().Create(dtoB);
            var result3 = await Svc<IBookServices>().Create(dtoC);

            

            Assert.Equal(2020, result1.PublishedYear);
            Assert.Equal(2020, result2.PublishedYear);
            Assert.Equal(2020, result3.PublishedYear);
            
        }
        [Fact]
        public async Task Should_GetBookByTitle()
        {
            BookDto dto = new()
            {
                Title = "Andmebaasi alused",
                Author = "Jaan Kask",
                IsAvailable = false

            };

            var result = await Svc<IBookServices>().Create(dto);
              

            Assert.NotNull(result);
            Assert.Equal("Andmebaaside alused", result.Title);


        }
        [Fact]
        public async Task Should_GetLoansByReturnDate()
        {
            LoanDto dto = new()
            {
                LoanDate = null

            };
            var result = await Svc<ILoanServices>().Create(dto);

            Assert.Null(result);
        }
        [Fact]
        public async Task Should_UpdateByBookTitle()
        {
            BookDto dto = new ()
            {
            Title = "Andmebaasi alused",
                Author = "Jaan Kask",
                IsAvailable = false

            };
            var createdBook = await Svc<IBookServices>().Create(dto);

            BookDto updateDto = new()
            {
                Id = createdBook.Id,
                Title = "Veebirakendused",
                Author = createdBook.Author,
                PublishedYear = createdBook.PublishedYear
            };
            var result = await Svc<IBookServices>().Update(updateDto);
        }
        [Fact]
        public async Task Should_ReturnBook_WhenBookReturn()
        {
           
            BookDto bookDto = new()
            {
                Title = "Tagastatav raamat",
                Author = "Testautor",
                PublishedYear = 2020
            };

            ReaderDto readerDto = new()
            {
                FullName = "Mari Mets",
                Email = "mari2@test.ee"
            };

            var book = await Svc<IBookServices>().Create(bookDto);
            var reader = await Svc<IReaderServices>().Create(readerDto);

            LoanDto loanDto = new()
            {
                BookId = book.Id,
                ReaderId = reader.Id,
                LoanDate = DateTime.Now,
                ReturnDate = null
            };

            var loan = await Svc<IBookServices>().Create(loanDto);

         
            LoanDto returnDto = new()
            {
                Id = loan.Id
            };

            var result = await Svc<ILoanServices>().BookReturn(returnDto);

            var updatedBook = await Svc<LibraryContext>()
                .Books.FirstOrDefaultAsync(x => x.Id == book.Id);

            Assert.NotNull(result);
            Assert.NotNull(result.ReturnDate);
            Assert.NotNull(updatedBook);
            Assert.True(updatedBook.IsAvailable);
        }

        

        [Fact]
        public async Task Should_CreateReader_WhenReturnResult()
        {
            ReaderDto dto = new()
            {
                FullName = "Kati Kask",
                Email = "kati.kask@example.test"
            };

            var result = await Svc<IReaderServices>().Create(dto);


            Assert.NotNull(result);
            Assert.Equal("Mari Mets", result.FullName);
            Assert.Equal("mari3@test.ee", result.Email);
        }
    }
}
