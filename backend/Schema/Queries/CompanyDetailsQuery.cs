using backend.Model.Configuration;
using Microsoft.Extensions.Options;

namespace backend.Schema.Queries
{
    [ExtendObjectType(typeof(Query))]
    public class CompanyDetailsQuery
    {
        private readonly CompanySettings _settings;
        public CompanyDetailsQuery(IOptions<CompanySettings> options)
        {
            _settings = options.Value;
        }

        public CompanySettings GetCompanyDetails() => _settings;
    }
}
