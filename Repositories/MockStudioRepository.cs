using System.Globalization;
using StudioManagement.Models;
using StudioManagement.Services;

namespace StudioManagement.Repositories;

// Veritabanı olmadan çalışabilmek için örnek kayıtları uygulama belleğinde tutar.
public class MockStudioRepository : IStudioRepository
{
    private readonly object gate = new();
    private readonly List<Room> rooms = [new(1, "Salon 1"), new(2, "Salon 2"), new(3, "Salon 3")];
    private readonly List<Trainer> trainers = [new(1, "Ece", 600), new(2, "Deniz", 550), new(3, "Ada", 650), new(4, "Can", 500)];
    private readonly List<LessonType> lessonTypes = [new(1, "Reformer"), new(2, "Mat Pilates"), new(3, "Yoga")];
       // Örnek üyeler: 1 numaralı üye "Zeynep Arslan", 2 numaralı "Elif Kaya" ... şeklinde sırayla.
    private static readonly string[] SampleMemberNames = [
        "Zeynep Arslan", "Elif Kaya", "Selin Yıldız", "Merve Demir", "Ayşe Çelik", "Burak Şahin",
        "Ceren Öztürk", "Emre Koç", "Gizem Kurt", "Mert Özdemir", "İrem Aksoy", "Pınar Doğan"
    ];
    private readonly List<Member> members = Enumerable.Range(1, 12)
        .Select(id => new Member(id, SampleMemberNames[id - 1], 1800)).ToList();
    private readonly List<Enrollment> enrollments = Enumerable.Range(1, 12)
        .Select(id => new Enrollment(id, (id - 1) % 3 + 1)).ToList();
    private readonly List<Session> sessions;
    private readonly List<MembershipDue> dues;
    private readonly List<Device> devices = [
        new(1, "Reformer aleti", 1, 6),
        new(2, "Pilates matı", 2, 20),
        new(3, "Pilates topu", 2, 10),
        new(4, "Yoga matı", 3, 15),
        new(5, "Yoga bloğu", 3, 15)
    ];
    private readonly List<FinanceEntry> financeEntries;
    private readonly List<SessionBooking> bookings = [new(1, 1), new(1, 2), new(1, 4), new(2, 3), new(2, 5), new(3, 6)];
    private int nextSessionId = 5;
    private int nextMemberId = 13;
    private int nextRoomId = 4;
    private int nextLessonTypeId = 4;
    private int nextTrainerId = 5;
    private int nextDeviceId = 6;
    private int nextFinanceEntryId = 4;
    private readonly StudioClock clock;
    private readonly bool dailyDemoDates;
    private readonly DateOnly seedDate;

    public MockStudioRepository(StudioClock clock, bool dailyDemoDates = false)
    {
        this.clock = clock;
        this.dailyDemoDates = dailyDemoDates;
        var today = clock.Today;
        seedDate = today;
        sessions = [
            new(1, today, new TimeOnly(17, 0), 1, 1, 1),
            new(2, today, new TimeOnly(18, 0), 2, 2, 2),
            new(3, today.AddDays(1), new TimeOnly(10, 0), 3, 3, 3),
            new(4, today.AddDays(-1), new TimeOnly(16, 0), 1, 1, 4)
        ];
        var period = today.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        dues = [new(1, period, 1800, true, today), new(2, period, 1800, false)];
        var monthStart = new DateOnly(today.Year, today.Month, 1);
        financeEntries = [
            new(1, monthStart, "Salon kirası", "expense", 25000),
            new(2, monthStart.AddDays(4), "Elektrik faturası", "expense", 1800),
            new(3, monthStart.AddDays(9), "Yoga matı satışı", "income", 3200)
        ];
    }

    // Kopya listeler ve değiştirilemez record'lar, verinin dışarıdan değiştirilmesini önler.

    // Salon, eğitmen ve ders türü
    public IReadOnlyList<Room> GetRooms() { lock (gate) return rooms.ToArray(); }
    public Room AddRoom(string name)
    {
        lock (gate)
        {
            var room = new Room(nextRoomId++, name);
            rooms.Add(room);
            return room;
        }
    }
    public void UpdateRoom(Room room) { lock (gate) rooms[rooms.FindIndex(x => x.Id == room.Id)] = room; }
    public void DeleteRoom(int id) { lock (gate) rooms.RemoveAll(x => x.Id == id); }
    public IReadOnlyList<LessonType> GetLessonTypes() { lock (gate) return lessonTypes.ToArray(); }
    public LessonType AddLessonType(string name)
    {
        lock (gate)
        {
            var lessonType = new LessonType(nextLessonTypeId++, name);
            lessonTypes.Add(lessonType);
            return lessonType;
        }
    }
    public void UpdateLessonType(LessonType lessonType)
    {
        lock (gate) lessonTypes[lessonTypes.FindIndex(x => x.Id == lessonType.Id)] = lessonType;
    }
    public void DeleteLessonType(int id)
    {
        lock (gate)
        {
            enrollments.RemoveAll(x => x.LessonTypeId == id);
            lessonTypes.RemoveAll(x => x.Id == id);
        }
    }
    public IReadOnlyList<Trainer> GetTrainers() { lock (gate) return trainers.ToArray(); }
    public Trainer? GetTrainer(int id) { lock (gate) return trainers.Find(x => x.Id == id); }
    public Trainer AddTrainer(string name, decimal hourlyFee)
    {
        lock (gate)
        {
            var trainer = new Trainer(nextTrainerId++, name, hourlyFee);
            trainers.Add(trainer);
            return trainer;
        }
    }
    public void UpdateTrainer(Trainer trainer)
    {
        lock (gate) trainers[trainers.FindIndex(x => x.Id == trainer.Id)] = trainer;
    }
    public void DeleteTrainer(int id) { lock (gate) trainers.RemoveAll(x => x.Id == id); }

    // Salonlardaki cihazlar
    public IReadOnlyList<Device> GetDevices(int? roomId = null)
    {
        lock (gate) return devices.Where(x => !roomId.HasValue || x.RoomId == roomId).OrderBy(x => x.RoomId).ThenBy(x => x.Id).ToArray();
    }
    public Device AddDevice(Device device)
    {
        lock (gate)
        {
            var saved = device with { Id = nextDeviceId++ };
            devices.Add(saved);
            return saved;
        }
    }
    public void UpdateDevice(Device device) { lock (gate) devices[devices.FindIndex(x => x.Id == device.Id)] = device; }
    public void DeleteDevice(int id) { lock (gate) devices.RemoveAll(x => x.Id == id); }

    // Ders programı
    public IReadOnlyList<Session> GetSessions(DateOnly? date = null, int? roomId = null)
    {
        lock (gate) return sessions.Select(x => dailyDemoDates
            ? x with { Date = clock.Today.AddDays(x.Date.DayNumber - seedDate.DayNumber) } : x)
            .Where(x => (!date.HasValue || x.Date == date) &&
            (!roomId.HasValue || x.RoomId == roomId)).OrderBy(x => x.Date).ThenBy(x => x.Time).ThenBy(x => x.Id).ToArray();
    }
    public Session? GetSession(int id) { lock (gate) return sessions.Find(x => x.Id == id); }
    public Session AddSession(Session session)
    {
        lock (gate)
        {
            var saved = session with { Id = nextSessionId++ };
            sessions.Add(saved);
            return saved;
        }
    }
    public void UpdateSession(Session session)
    {
        lock (gate) sessions[sessions.FindIndex(x => x.Id == session.Id)] = session;
    }
    public void DeleteSession(int id)
    {
        lock (gate)
        {
            bookings.RemoveAll(x => x.SessionId == id);
            sessions.RemoveAll(x => x.Id == id);
        }
    }

    // Üye–oturum kayıtları
    public IReadOnlyList<SessionBooking> GetSessionBookings(int sessionId)
    {
        lock (gate) return bookings.Where(x => x.SessionId == sessionId).OrderBy(x => x.MemberId).ToArray();
    }
    public IReadOnlyList<SessionBooking> GetMemberBookings(int memberId)
    {
        lock (gate) return bookings.Where(x => x.MemberId == memberId).ToArray();
    }
    public void AddSessionBooking(SessionBooking booking) { lock (gate) bookings.Add(booking); }
    public void DeleteSessionBooking(int sessionId, int memberId)
    {
        lock (gate) bookings.RemoveAll(x => x.SessionId == sessionId && x.MemberId == memberId);
    }

    // Üye ve aylık aidat tutarı
    public IReadOnlyList<Member> GetMembers() { lock (gate) return members.ToArray(); }
    public Member? GetMember(int id) { lock (gate) return members.Find(x => x.Id == id); }
    public Member AddMember(string name)
    {
        lock (gate)
        {
            var member = new Member(nextMemberId++, name, 0);
            members.Add(member);
            return member;
        }
    }
    public void UpdateMemberName(int id, string name)
    {
        lock (gate)
        {
            var index = members.FindIndex(x => x.Id == id);
            members[index] = members[index] with { Name = name };
        }
    }
    public void UpdateMonthlyFee(int id, decimal amount)
    {
        lock (gate)
        {
            var index = members.FindIndex(x => x.Id == id);
            members[index] = members[index] with { MonthlyFee = amount };
        }
    }
    public void DeleteMember(int id)
    {
        lock (gate)
        {
            enrollments.RemoveAll(x => x.MemberId == id);
            bookings.RemoveAll(x => x.MemberId == id);
            dues.RemoveAll(x => x.MemberId == id);
            members.RemoveAll(x => x.Id == id);
        }
    }

    // Üye ders kayıtları
    public IReadOnlyList<Enrollment> GetEnrollments(int memberId)
    {
        lock (gate) return enrollments.Where(x => x.MemberId == memberId).ToArray();
    }
    public void ReplaceEnrollments(int memberId, IReadOnlyList<int> lessonTypeIds)
    {
        lock (gate)
        {
            enrollments.RemoveAll(x => x.MemberId == memberId);
            enrollments.AddRange(lessonTypeIds.Select(id => new Enrollment(memberId, id)));
        }
    }

    // Aylık ödeme kayıtları
    public MembershipDue? GetDue(int memberId, string period)
    {
        lock (gate) return dues.Find(x => x.MemberId == memberId && x.Period == period);
    }
    public IReadOnlyList<MembershipDue> GetDues(string period)
    {
        lock (gate) return dues.Where(x => x.Period == period).OrderBy(x => x.MemberId).ToArray();
    }
    public IReadOnlyList<MembershipDue> GetMemberDues(int memberId)
    {
        lock (gate) return dues.Where(x => x.MemberId == memberId).OrderByDescending(x => x.Period).ToArray();
    }
    public void DeleteDue(int memberId, string period)
    {
        lock (gate) dues.RemoveAll(x => x.MemberId == memberId && x.Period == period);
    }

    // Rapor toplamları: PostgreSQL'de SUM/COUNT ile yapılan hesabın bellekteki karşılığı.
    public DueTotals GetDueTotals(string period)
    {
        lock (gate)
        {
            var list = dues.Where(x => x.Period == period).ToArray();
            return new DueTotals(
                list.Where(x => x.IsPaid).Sum(x => x.Amount), list.Where(x => !x.IsPaid).Sum(x => x.Amount),
                list.Count(x => x.IsPaid), list.Count(x => !x.IsPaid));
        }
    }
    public PaymentTotals GetPaymentsBetween(DateOnly from, DateOnly to)
    {
        lock (gate)
        {
            var paid = dues.Where(x => x.IsPaid && x.PaidAt >= from && x.PaidAt <= to).ToArray();
            return new PaymentTotals(paid.Sum(x => x.Amount), paid.Length);
        }
    }
    public IReadOnlyList<TrainerCost> GetTrainerCosts(DateOnly from, DateOnly to)
    {
        var inRange = GetSessions().Where(x => x.Date >= from && x.Date <= to).ToArray();
        lock (gate) return trainers
            .Select(t => { var count = inRange.Count(s => s.TrainerId == t.Id); return new TrainerCost(t.Id, t.Name, count, count * t.HourlyFee); })
            .OrderByDescending(x => x.Total).ThenBy(x => x.TrainerId).ToArray();
    }

    public void SaveDue(MembershipDue due)
    {
        lock (gate)
        {
            dues.RemoveAll(x => x.MemberId == due.MemberId && x.Period == due.Period);
            dues.Add(due);
        }
    }

    // Gelir-gider kayıtları; period verilirse ("2026-12") yalnızca o ay döner.
    public IReadOnlyList<FinanceEntry> GetFinanceEntries(string? period = null)
    {
        lock (gate) return financeEntries
            .Where(x => period is null || x.Date.ToString("yyyy-MM", CultureInfo.InvariantCulture) == period)
            .OrderBy(x => x.Date).ThenBy(x => x.Id).ToArray();
    }
    public FinanceEntry AddFinanceEntry(FinanceEntry entry)
    {
        lock (gate)
        {
            var saved = entry with { Id = nextFinanceEntryId++ };
            financeEntries.Add(saved);
            return saved;
        }
    }
    public void UpdateFinanceEntry(FinanceEntry entry)
    {
        lock (gate) financeEntries[financeEntries.FindIndex(x => x.Id == entry.Id)] = entry;
    }
    public void DeleteFinanceEntry(int id) { lock (gate) financeEntries.RemoveAll(x => x.Id == id); }
}
