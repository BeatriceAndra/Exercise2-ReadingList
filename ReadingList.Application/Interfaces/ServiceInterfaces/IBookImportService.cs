using ReadingList.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReadingList.Application.Interfaces.ServiceInterfaces
{
    public interface IBookImportService
    {
        Task<IEnumerable<BookResult>> ImportBooksAsync(IEnumerable<string> filePaths);
    }
}
