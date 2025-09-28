using AutoMapper;
using Common.Dto;
using Repository.Entities;
using Repository.Interfaces;
using Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Service.services
{
    public class BookService : IBookService
    {
        private readonly IBooKRepository IRepositoryInjection;
        private readonly IMapper mapper;
        private readonly ICurrentUserService currentUserService; // Inject a service to get current user information

        public BookService(IBooKRepository repository, IMapper mapper, ICurrentUserService currentUserService)
        {
            this.IRepositoryInjection = repository;
            this.mapper = mapper;
            this.currentUserService = currentUserService; // Initialize the current user service
        }

        public async Task<BookDto> AddItem(BookDto item)
        {
            if (!currentUserService.IsAdmin())
            {
                item.AuthorId = currentUserService.GetUserId(); // Set the user ID if not an admin
            }

            var addedBook = await IRepositoryInjection.AddItem(mapper.Map<BookDto, Book>(item));
            return mapper.Map<Book, BookDto>(addedBook);
        }

        public async Task DeleteItem(int id)
        {
            var book = await IRepositoryInjection.GetById(id);
            if (book == null)
                throw new Exception($"Book with ID {id} not found.");

            // Check if the user has permission to delete the book
            if (!(currentUserService.IsAdmin() || book.AuthorId == currentUserService.GetUserId()))
                throw new UnauthorizedAccessException("You do not have permission to delete this book.");

            await IRepositoryInjection.DeleteItem(id);
        }

        public async Task<List<BookDto>> GetAll()
        {
            var books = await IRepositoryInjection.GetAll();
            return mapper.Map<List<Book>, List<BookDto>>(books);
        }

        public async Task<BookDto> GetById(int id)
        {
            var book = await IRepositoryInjection.GetById(id);
            if (book == null)
                throw new Exception($"Book with ID {id} not found.");

            // Additional checks could be performed here if necessary
            return mapper.Map<Book, BookDto>(book);
        }

        public async Task UpdateItem(int id, BookDto item)
        {
            var existingBook = await IRepositoryInjection.GetById(id);
            if (existingBook == null)
                throw new Exception($"Book with ID {id} not found.");

            // Check if the user has permission to update the book
            if (!(currentUserService.IsAdmin() || existingBook.AuthorId == currentUserService.GetUserId()))
                throw new UnauthorizedAccessException("You do not have permission to update this book.");

            await IRepositoryInjection.UpdateItem(id, mapper.Map<BookDto, Book>(item));
        }

      
        public async Task<List<BookDto>> GetByAuthor(int authorId)
        {
            var books = await IRepositoryInjection.GetByAuthor(authorId);
            return mapper.Map<List<Book>, List<BookDto>>(books);
        }
        public async Task<List<BookDto>> GetByNumPages(int numPages1)
        {
            var books = await IRepositoryInjection.GetByNumPages(numPages1);
            return mapper.Map<List<Book>, List<BookDto>>(books);
        }

        
    }
}