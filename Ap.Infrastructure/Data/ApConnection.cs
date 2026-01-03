using Ap.Domain.Enum;

namespace Ap.Infrastructure.Data
{
    public static class ApConnection
    {
        public static string? GetConnectionString(EnumApConnection context)
        {
            var con = default(string);

            switch (context)
            {
                case EnumApConnection.Education:
                    con = "Server=AP\\SQL25_PARKOO;Database=Education;User ID=sa;Password=Asghar707070;TrustServerCertificate=True";
                    break;

                case EnumApConnection.Education2:
                    con = "Server=AP\\SQL25_PARKOO;Database=Education2;User ID=sa;Password=Asghar707070;TrustServerCertificate=True";
                    break;
            }

            return con;
        }
    }
}
