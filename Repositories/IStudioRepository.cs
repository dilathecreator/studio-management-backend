using StudioManagement.Models;

namespace StudioManagement.Repositories;

// Veri okumak veya yazmak için hangi metotların kullanılacağını tanımlar.
// Servis aynı metotları çağırır; verinin bellekten mi veritabanından mı geldiğini bilmez.
public interface IStudioRepository
{
    // Salon, eğitmen ve ders türü
    IReadOnlyList<Room> GetRooms();
    Room AddRoom(string name);
    void UpdateRoom(Room room);
    void DeleteRoom(int id);
    IReadOnlyList<Trainer> GetTrainers();
    Trainer? GetTrainer(int id);
    Trainer AddTrainer(string name, decimal hourlyFee);
    void UpdateTrainer(Trainer trainer);
    void DeleteTrainer(int id);
    IReadOnlyList<LessonType> GetLessonTypes();
    LessonType AddLessonType(string name);
    void UpdateLessonType(LessonType lessonType);
    // Ders türüyle birlikte üyelerin o derse kayıtları da silinir.
    void DeleteLessonType(int id);

    // Salonlardaki cihazlar
    IReadOnlyList<Device> GetDevices(int? roomId = null);
    Device AddDevice(Device device);
    void UpdateDevice(Device device);
    void DeleteDevice(int id);

    // Ders programı
    IReadOnlyList<Session> GetSessions(DateOnly? date = null, int? roomId = null);
    Session? GetSession(int id);
    Session AddSession(Session session);
    void UpdateSession(Session session);
    // Oturumla birlikte o oturuma yapılmış üye kayıtları da silinir.
    void DeleteSession(int id);

    // Üye–oturum kayıtları
    IReadOnlyList<SessionBooking> GetSessionBookings(int sessionId);
    IReadOnlyList<SessionBooking> GetMemberBookings(int memberId);
    void AddSessionBooking(SessionBooking booking);
    void DeleteSessionBooking(int sessionId, int memberId);

    // Üye ve aylık aidat tutarı
    IReadOnlyList<Member> GetMembers();
    Member? GetMember(int id);
    Member AddMember(string name);
    void UpdateMemberName(int id, string name);
    void UpdateMonthlyFee(int id, decimal amount);
    // Üyeyle birlikte ders kayıtları, oturum kayıtları ve ödeme kayıtları da silinir.
    void DeleteMember(int id);

    // Üye ders kayıtları
    IReadOnlyList<Enrollment> GetEnrollments(int memberId);
    void ReplaceEnrollments(int memberId, IReadOnlyList<int> lessonTypeIds);

    // Aylık ödeme kayıtları
    MembershipDue? GetDue(int memberId, string period);
    IReadOnlyList<MembershipDue> GetDues(string period);
    IReadOnlyList<MembershipDue> GetMemberDues(int memberId);
    void SaveDue(MembershipDue due);
    void DeleteDue(int memberId, string period);

    // Rapor toplamları (veritabanında hesaplanır)
    DueTotals GetDueTotals(string period);
    PaymentTotals GetPaymentsBetween(DateOnly from, DateOnly to);
    IReadOnlyList<TrainerCost> GetTrainerCosts(DateOnly from, DateOnly to);

    // Aidat ve eğitmen ücreti dışındaki gelir-gider kayıtları
    IReadOnlyList<FinanceEntry> GetFinanceEntries(string? period = null);
    FinanceEntry AddFinanceEntry(FinanceEntry entry);
    void UpdateFinanceEntry(FinanceEntry entry);
    void DeleteFinanceEntry(int id);
}
