using System.Threading;
using System.Threading.Tasks;
using Serpapi.Core.Models;

namespace Serpapi.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
