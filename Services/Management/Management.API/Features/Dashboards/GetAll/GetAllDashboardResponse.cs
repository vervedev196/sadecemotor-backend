namespace Management.API.Features.Dashboards.GetAll;

public class GetAllDashboardResponse
{
    public GetAllDashboardResponseClassified Classified { get; set; }
    public GetAllDashboardResponseAccelerate Accelerate { get; set; }
    public GetAllDashboardResponseUser User { get; set; }
    public GetAllDashboardResponseGender Gender { get; set; }
    public GetAllDashboardResponseCommunity Community { get; set; }

    public GetAllDashboardResponse Clone()
    {
        return (GetAllDashboardResponse)this.MemberwiseClone();
    }
}

public class GetAllDashboardResponseClassified
{
    // Aktif ilan sayısı
    public int TotalCount { get; set; }

    // Bu hafta oluşturulan ilan sayısı
    public int WeekCount { get; set; }

    // Bu hafta oluşturulan ilan sayısının geçen hafta sayısına oranı
    public int WeekPercentage { get; set; }

    // Aylık oluşturulan ilan sayıları
    public List<int> MonthlyCount { get; set; }
}

public class GetAllDashboardResponseUser
{
    // Kayıtlı aktif kullanıcı sayısı
    public int TotalCount { get; set; }

    // Bu hafta kayıt olan kullanıcı sayısı
    public int WeekCount { get; set; }

    // Bu hafta kayıt olan kullanıcı sayısının geçen hafta sayısına oranı
    public int WeekPercentage { get; set; }

    // Aylık kayıt olan kullanıcı sayıları
    public List<int> MonthlyCount { get; set; }
}

public class GetAllDashboardResponseGender
{
    // Aylık kayıt olan erkek kullanıcı sayısı
    public List<int> MaleMonthlyCount { get; set; }

    // Aylık kayıt olan kadın kullanıcı sayısı
    public List<int> FemaleMonthlyCount { get; set; }
}

public class GetAllDashboardResponseAccelerate
{
    // Satın alınmış paket sayısı
    public int TotalCount { get; set; }

    // Bu hafta satın alınan paket sayısı
    public int WeekCount { get; set; }

    // Bu hafta satın alınan paket sayısının geçen hafta sayısına oranı
    public int WeekPercentage { get; set; }
}

public class GetAllDashboardResponseCommunity
{
    // Toplam topluluk sayısı
    public int TotalCount { get; set; }

    // Bu hafta oluşturulan topluluk sayısı
    public int WeekCount { get; set; }

    // Bu hafta oluşturulan topluluk sayısının geçen hafta sayısına oranı
    public int WeekPercentage { get; set; }
}

public class GetAllDashboardResponseCommunityDTO
{
    public GetAllDashboardResponseCommunity Data { get; set; }
}