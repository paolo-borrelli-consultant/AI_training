using Library.ApplicationCore;
using Microsoft.Extensions.Configuration;
using NSubstitute;

namespace Library.UnitTests.Infrastructure.JsonLoanRepository;

public class GetLoanTest
{
	private readonly ILoanRepository _mockLoanRepository;
	private readonly Library.Infrastructure.Data.JsonLoanRepository _jsonLoanRepository;
	private readonly IConfiguration _configuration;
	private readonly Library.Infrastructure.Data.JsonData _jsonData;

	public GetLoanTest()
	{
		_mockLoanRepository = Substitute.For<ILoanRepository>();

		_configuration = new ConfigurationBuilder()
			.AddInMemoryCollection(new Dictionary<string, string?>
			{
				["JsonPaths:Authors"] = Path.Combine("Json", "Authors.json"),
				["JsonPaths:Books"] = Path.Combine("Json", "Books.json"),
				["JsonPaths:BookItems"] = Path.Combine("Json", "BookItems.json"),
				["JsonPaths:Patrons"] = Path.Combine("Json", "Patrons.json"),
				["JsonPaths:Loans"] = Path.Combine("Json", "Loans.json")
			})
			.Build();

		_jsonData = new Library.Infrastructure.Data.JsonData(_configuration);
		_jsonLoanRepository = new Library.Infrastructure.Data.JsonLoanRepository(_jsonData);
	}
}