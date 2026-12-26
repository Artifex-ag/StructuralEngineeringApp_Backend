using Dapper;

namespace DataContext.Dapper
{
	public static class DapperConfiguration
	{
		public static void Configure()
		{
			// used for mapping snake_case to PascalCase
			DefaultTypeMap.MatchNamesWithUnderscores = true;
		}
	}
}
