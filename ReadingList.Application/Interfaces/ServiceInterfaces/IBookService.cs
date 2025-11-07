using ReadingList.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReadingList.Application.Interfaces.ServiceInterfaces
{
    public interface IBookService
    {
        Book AddBook(Book book);
        Book UpdateBook(Book book);
        bool DeleteBook(Guid id);
        void MarkFinished(Guid id);
        void SetRating(Guid id, double rating);
    }
}
