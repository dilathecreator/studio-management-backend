using Npgsql;
using StudioManagement.Models;

namespace StudioManagement.Repositories;

// Kayıtları kalıcı saklamak için aynı veri işlemlerini PostgreSQL’de yürütür.
// Aynı sözleşme ve modeller: Controller / Service / DTO katmanları değişmez.
public class PostgresStudioRepository(NpgsqlDataSource dataSource) : IStudioRepository
{
    public void CheckConnection()
    {
        using var command = dataSource.CreateCommand("""
            SELECT id, name FROM studio.rooms LIMIT 0;
            SELECT id, name, hourly_fee FROM studio.trainers LIMIT 0;
            SELECT id, name FROM studio.lesson_types LIMIT 0;
            SELECT id, session_date, start_time, lesson_type_id, room_id, trainer_id FROM studio.sessions LIMIT 0;
            SELECT id, name, monthly_fee FROM studio.members LIMIT 0;
            SELECT member_id, lesson_type_id FROM studio.enrollments LIMIT 0;
            SELECT member_id, period, amount, is_paid, paid_at FROM studio.membership_dues LIMIT 0;
            SELECT session_id, member_id FROM studio.session_bookings LIMIT 0;
            SELECT id, name, room_id, quantity FROM studio.devices LIMIT 0;
            SELECT id, entry_date, title, kind, amount FROM studio.finance_entries LIMIT 0;
            """);
        command.ExecuteNonQuery();
    }

    // Salon, eğitmen ve ders türü
    public IReadOnlyList<Room> GetRooms() => Query("SELECT id, name FROM studio.rooms ORDER BY id", ReadRoom);
    public Room AddRoom(string name) => Query("INSERT INTO studio.rooms (name) VALUES (@name) RETURNING id, name",
        ReadRoom, ("name", name)).Single();
    public void UpdateRoom(Room room) => Update("UPDATE studio.rooms SET name = @name WHERE id = @id",
        ("name", room.Name), ("id", room.Id));
    public void DeleteRoom(int id) => Update("DELETE FROM studio.rooms WHERE id = @id", ("id", id));
    public IReadOnlyList<Trainer> GetTrainers() => Query("SELECT id, name, hourly_fee FROM studio.trainers ORDER BY id", ReadTrainer);
    public Trainer? GetTrainer(int id) => Query("SELECT id, name, hourly_fee FROM studio.trainers WHERE id = @id",
        ReadTrainer, ("id", id)).SingleOrDefault();
    public Trainer AddTrainer(string name, decimal hourlyFee) => Query("""
        INSERT INTO studio.trainers (name, hourly_fee) VALUES (@name, @fee)
        RETURNING id, name, hourly_fee
        """, ReadTrainer, ("name", name), ("fee", hourlyFee)).Single();
    public void UpdateTrainer(Trainer trainer) => Update("UPDATE studio.trainers SET name = @name, hourly_fee = @fee WHERE id = @id",
        ("name", trainer.Name), ("fee", trainer.HourlyFee), ("id", trainer.Id));
    public void DeleteTrainer(int id) => Update("DELETE FROM studio.trainers WHERE id = @id", ("id", id));
    public IReadOnlyList<LessonType> GetLessonTypes() => Query("SELECT id, name FROM studio.lesson_types ORDER BY id", ReadLessonType);
    public LessonType AddLessonType(string name) => Query("INSERT INTO studio.lesson_types (name) VALUES (@name) RETURNING id, name",
        ReadLessonType, ("name", name)).Single();

    public void UpdateLessonType(LessonType lessonType) => Update("UPDATE studio.lesson_types SET name = @name WHERE id = @id",
        ("name", lessonType.Name), ("id", lessonType.Id));

    // Üyelerin bu derse kayıtları ve dersin kendisi tek işlemde silinir: ya ikisi de silinir ya hiçbiri.
    public void DeleteLessonType(int id)
    {
        using var connection = dataSource.OpenConnection();
        using var transaction = connection.BeginTransaction();
        using var enrollments = new NpgsqlCommand("DELETE FROM studio.enrollments WHERE lesson_type_id = @id", connection, transaction);
        enrollments.Parameters.AddWithValue("id", id);
        enrollments.ExecuteNonQuery();
        using var lessonType = new NpgsqlCommand("DELETE FROM studio.lesson_types WHERE id = @id", connection, transaction);
        lessonType.Parameters.AddWithValue("id", id);
        if (lessonType.ExecuteNonQuery() == 0) throw new KeyNotFoundException("Ders türü bulunamadı.");
        transaction.Commit();
    }

    // Salonlardaki cihazlar
    public IReadOnlyList<Device> GetDevices(int? roomId = null) => roomId.HasValue
        ? Query("SELECT id, name, room_id, quantity FROM studio.devices WHERE room_id = @room ORDER BY room_id, id",
            ReadDevice, ("room", roomId.Value))
        : Query("SELECT id, name, room_id, quantity FROM studio.devices ORDER BY room_id, id", ReadDevice);
    public Device AddDevice(Device device) => Query("""
        INSERT INTO studio.devices (name, room_id, quantity) VALUES (@name, @room, @quantity)
        RETURNING id, name, room_id, quantity
        """, ReadDevice, ("name", device.Name), ("room", device.RoomId), ("quantity", device.Quantity)).Single();
    public void UpdateDevice(Device device) => Update(
        "UPDATE studio.devices SET name = @name, room_id = @room, quantity = @quantity WHERE id = @id",
        ("name", device.Name), ("room", device.RoomId), ("quantity", device.Quantity), ("id", device.Id));
    public void DeleteDevice(int id) => Update("DELETE FROM studio.devices WHERE id = @id", ("id", id));

    // Ders programı
    public IReadOnlyList<Session> GetSessions(DateOnly? date = null, int? roomId = null)
    {
        var sql = "SELECT id, session_date, start_time, lesson_type_id, room_id, trainer_id FROM studio.sessions WHERE true";
        var parameters = new List<(string, object)>();
        if (date.HasValue) { sql += " AND session_date = @date"; parameters.Add(("date", date.Value)); }
        if (roomId.HasValue) { sql += " AND room_id = @room"; parameters.Add(("room", roomId.Value)); }
        return Query(sql + " ORDER BY session_date, start_time, id", ReadSession, parameters.ToArray());
    }
    public Session? GetSession(int id) => Query("""
        SELECT id, session_date, start_time, lesson_type_id, room_id, trainer_id
        FROM studio.sessions WHERE id = @id
        """, ReadSession, ("id", id)).SingleOrDefault();
    public Session AddSession(Session session) => Query("""
        INSERT INTO studio.sessions (session_date, start_time, lesson_type_id, room_id, trainer_id)
        VALUES (@date, @time, @lesson, @room, @trainer)
        RETURNING id, session_date, start_time, lesson_type_id, room_id, trainer_id
        """, ReadSession, ("date", session.Date), ("time", session.Time), ("lesson", session.LessonTypeId),
        ("room", session.RoomId), ("trainer", session.TrainerId)).Single();
    public void UpdateSession(Session session) => Update("""
        UPDATE studio.sessions SET session_date = @date, start_time = @time,
        lesson_type_id = @lesson, room_id = @room, trainer_id = @trainer WHERE id = @id
        """, ("date", session.Date), ("time", session.Time), ("lesson", session.LessonTypeId),
        ("room", session.RoomId), ("trainer", session.TrainerId), ("id", session.Id));
    // Oturuma yapılmış üye kayıtları ve oturum tek işlemde silinir.
    public void DeleteSession(int id) => InTransaction(id, "Oturum bulunamadı.",
        "DELETE FROM studio.session_bookings WHERE session_id = @id",
        "DELETE FROM studio.sessions WHERE id = @id");

    // Üye–oturum kayıtları
    public IReadOnlyList<SessionBooking> GetSessionBookings(int sessionId) => Query(
        "SELECT session_id, member_id FROM studio.session_bookings WHERE session_id = @id ORDER BY member_id",
        ReadBooking, ("id", sessionId));
    public IReadOnlyList<SessionBooking> GetMemberBookings(int memberId) => Query(
        "SELECT session_id, member_id FROM studio.session_bookings WHERE member_id = @id",
        ReadBooking, ("id", memberId));
    public void AddSessionBooking(SessionBooking booking) => Update(
        "INSERT INTO studio.session_bookings (session_id, member_id) VALUES (@session, @member)",
        ("session", booking.SessionId), ("member", booking.MemberId));
    public void DeleteSessionBooking(int sessionId, int memberId) => Update(
        "DELETE FROM studio.session_bookings WHERE session_id = @session AND member_id = @member",
        ("session", sessionId), ("member", memberId));

    // Üye ve aylık aidat tutarı
    public IReadOnlyList<Member> GetMembers() => Query("SELECT id, name, monthly_fee FROM studio.members ORDER BY id", ReadMember);
    public Member? GetMember(int id) => Query("SELECT id, name, monthly_fee FROM studio.members WHERE id = @id",
        ReadMember, ("id", id)).SingleOrDefault();
    public Member AddMember(string name) => Query("""
        INSERT INTO studio.members (name, monthly_fee) VALUES (@name, 0)
        RETURNING id, name, monthly_fee
        """, ReadMember, ("name", name)).Single();
    public void UpdateMemberName(int id, string name) => Update("UPDATE studio.members SET name = @name WHERE id = @id",
        ("name", name), ("id", id));
    public void UpdateMonthlyFee(int id, decimal amount) => Update("UPDATE studio.members SET monthly_fee = @amount WHERE id = @id",
        ("amount", amount), ("id", id));

    // Üyenin ders ve ödeme kayıtları üyeyle birlikte tek işlemde (transaction) silinir:
    // ya hepsi silinir ya hiçbiri.
    public void DeleteMember(int id)
    {
        using var connection = dataSource.OpenConnection();
        using var transaction = connection.BeginTransaction();
        foreach (var sql in new[] {
            "DELETE FROM studio.enrollments WHERE member_id = @id",
            "DELETE FROM studio.session_bookings WHERE member_id = @id",
            "DELETE FROM studio.membership_dues WHERE member_id = @id" })
        {
            using var related = new NpgsqlCommand(sql, connection, transaction);
            related.Parameters.AddWithValue("id", id);
            related.ExecuteNonQuery();
        }
        using var member = new NpgsqlCommand("DELETE FROM studio.members WHERE id = @id", connection, transaction);
        member.Parameters.AddWithValue("id", id);
        if (member.ExecuteNonQuery() == 0) throw new KeyNotFoundException("Üye bulunamadı.");
        transaction.Commit();
    }

    // Üye ders kayıtları
    public IReadOnlyList<Enrollment> GetEnrollments(int memberId) => Query("""
        SELECT member_id, lesson_type_id FROM studio.enrollments WHERE member_id = @id ORDER BY lesson_type_id
        """, row => new Enrollment(row.GetInt32(0), row.GetInt32(1)), ("id", memberId));

    public void ReplaceEnrollments(int memberId, IReadOnlyList<int> lessonTypeIds)
    {
        using var connection = dataSource.OpenConnection();
        using var transaction = connection.BeginTransaction();
        // Aynı üyenin iki eşzamanlı değişikliği birbirinin derslerini karıştırmaz.
        using var memberLock = new NpgsqlCommand("SELECT id FROM studio.members WHERE id = @id FOR UPDATE", connection, transaction);
        memberLock.Parameters.AddWithValue("id", memberId);
        if (memberLock.ExecuteScalar() is null) throw new KeyNotFoundException("Üye bulunamadı.");
        using var delete = new NpgsqlCommand("DELETE FROM studio.enrollments WHERE member_id = @id", connection, transaction);
        delete.Parameters.AddWithValue("id", memberId);
        delete.ExecuteNonQuery();
        foreach (var lessonId in lessonTypeIds)
        {
            using var insert = new NpgsqlCommand("INSERT INTO studio.enrollments (member_id, lesson_type_id) VALUES (@member, @lesson)", connection, transaction);
            insert.Parameters.AddWithValue("member", memberId);
            insert.Parameters.AddWithValue("lesson", lessonId);
            insert.ExecuteNonQuery();
        }
        transaction.Commit();
    }

    // Aylık ödeme kayıtları
    private const string DueColumns = "member_id, period, amount, is_paid, paid_at";
    public MembershipDue? GetDue(int memberId, string period) => Query(
        $"SELECT {DueColumns} FROM studio.membership_dues WHERE member_id = @id AND period = @period",
        ReadDue, ("id", memberId), ("period", period)).SingleOrDefault();
    public IReadOnlyList<MembershipDue> GetDues(string period) => Query(
        $"SELECT {DueColumns} FROM studio.membership_dues WHERE period = @period ORDER BY member_id",
        ReadDue, ("period", period));
    public IReadOnlyList<MembershipDue> GetMemberDues(int memberId) => Query(
        $"SELECT {DueColumns} FROM studio.membership_dues WHERE member_id = @id ORDER BY period DESC",
        ReadDue, ("id", memberId));
    public void SaveDue(MembershipDue due) => Update("""
        INSERT INTO studio.membership_dues (member_id, period, amount, is_paid, paid_at) VALUES (@id, @period, @amount, @paid, @paidAt)
        ON CONFLICT (member_id, period) DO UPDATE SET amount = EXCLUDED.amount, is_paid = EXCLUDED.is_paid, paid_at = EXCLUDED.paid_at
        """, ("id", due.MemberId), ("period", due.Period), ("amount", due.Amount), ("paid", due.IsPaid),
        ("paidAt", due.PaidAt.HasValue ? due.PaidAt.Value : DBNull.Value));
    public void DeleteDue(int memberId, string period) => Update(
        "DELETE FROM studio.membership_dues WHERE member_id = @id AND period = @period", ("id", memberId), ("period", period));

    // ---- Rapor toplamları: her biri tek bir SQL sorgusu. Kayıtlar C#'a taşınıp tek tek toplanmaz.
    public DueTotals GetDueTotals(string period) => Query("""
        SELECT COALESCE(SUM(amount) FILTER (WHERE is_paid), 0),
               COALESCE(SUM(amount) FILTER (WHERE NOT is_paid), 0),
               COUNT(*) FILTER (WHERE is_paid),
               COUNT(*) FILTER (WHERE NOT is_paid)
        FROM studio.membership_dues WHERE period = @period
        """, row => new DueTotals(row.GetDecimal(0), row.GetDecimal(1), (int)row.GetInt64(2), (int)row.GetInt64(3)),
        ("period", period)).Single();
    public PaymentTotals GetPaymentsBetween(DateOnly from, DateOnly to) => Query("""
        SELECT COALESCE(SUM(amount), 0), COUNT(*) FROM studio.membership_dues
        WHERE is_paid AND paid_at BETWEEN @from AND @to
        """, row => new PaymentTotals(row.GetDecimal(0), (int)row.GetInt64(1)), ("from", from), ("to", to)).Single();
    public IReadOnlyList<TrainerCost> GetTrainerCosts(DateOnly from, DateOnly to) => Query("""
        SELECT t.id, t.name, COUNT(s.id), COUNT(s.id) * t.hourly_fee AS total
        FROM studio.trainers t
        LEFT JOIN studio.sessions s ON s.trainer_id = t.id AND s.session_date BETWEEN @from AND @to
        GROUP BY t.id, t.name, t.hourly_fee
        ORDER BY total DESC, t.id
        """, row => new TrainerCost(row.GetInt32(0), row.GetString(1), (int)row.GetInt64(2), row.GetDecimal(3)),
        ("from", from), ("to", to));

    // Gelir-gider kayıtları; period verilirse ("2026-12") yalnızca o ay döner.
    public IReadOnlyList<FinanceEntry> GetFinanceEntries(string? period = null) => period is null
        ? Query("SELECT id, entry_date, title, kind, amount FROM studio.finance_entries ORDER BY entry_date, id", ReadFinanceEntry)
        : Query("""
            SELECT id, entry_date, title, kind, amount FROM studio.finance_entries
            WHERE to_char(entry_date, 'YYYY-MM') = @period ORDER BY entry_date, id
            """, ReadFinanceEntry, ("period", period));
    public FinanceEntry AddFinanceEntry(FinanceEntry entry) => Query("""
        INSERT INTO studio.finance_entries (entry_date, title, kind, amount) VALUES (@date, @title, @kind, @amount)
        RETURNING id, entry_date, title, kind, amount
        """, ReadFinanceEntry, ("date", entry.Date), ("title", entry.Title), ("kind", entry.Kind), ("amount", entry.Amount)).Single();
    public void UpdateFinanceEntry(FinanceEntry entry) => Update("""
        UPDATE studio.finance_entries SET entry_date = @date, title = @title, kind = @kind, amount = @amount WHERE id = @id
        """, ("date", entry.Date), ("title", entry.Title), ("kind", entry.Kind), ("amount", entry.Amount), ("id", entry.Id));
    public void DeleteFinanceEntry(int id) => Update("DELETE FROM studio.finance_entries WHERE id = @id", ("id", id));

    private List<T> Query<T>(string sql, Func<NpgsqlDataReader, T> map, params (string Name, object Value)[] parameters)
    {
        using var command = CreateCommand(sql, parameters);
        using var reader = command.ExecuteReader();
        var results = new List<T>();
        while (reader.Read()) results.Add(map(reader));
        return results;
    }
    private void Update(string sql, params (string Name, object Value)[] parameters)
    {
        using var command = CreateCommand(sql, parameters);
        if (command.ExecuteNonQuery() == 0) throw new KeyNotFoundException("Kayıt bulunamadı.");
    }
    private NpgsqlCommand CreateCommand(string sql, (string Name, object Value)[] parameters)
    {
        var command = dataSource.CreateCommand(sql);
        foreach (var parameter in parameters) command.Parameters.AddWithValue(parameter.Name, parameter.Value);
        return command;
    }
    // Birden çok silmeyi tek işlemde yapar; son komut hiçbir satır etkilemezse kayıt yok demektir (404).
    private void InTransaction(int id, string notFound, params string[] commands)
    {
        using var connection = dataSource.OpenConnection();
        using var transaction = connection.BeginTransaction();
        for (var i = 0; i < commands.Length; i++)
        {
            using var command = new NpgsqlCommand(commands[i], connection, transaction);
            command.Parameters.AddWithValue("id", id);
            if (command.ExecuteNonQuery() == 0 && i == commands.Length - 1) throw new KeyNotFoundException(notFound);
        }
        transaction.Commit();
    }
    private static MembershipDue ReadDue(NpgsqlDataReader row) => new(row.GetInt32(0), row.GetString(1), row.GetDecimal(2),
        row.GetBoolean(3), row.IsDBNull(4) ? null : row.GetFieldValue<DateOnly>(4));
    private static SessionBooking ReadBooking(NpgsqlDataReader row) => new(row.GetInt32(0), row.GetInt32(1));
    private static LessonType ReadLessonType(NpgsqlDataReader row) => new(row.GetInt32(0), row.GetString(1));
    private static Room ReadRoom(NpgsqlDataReader row) => new(row.GetInt32(0), row.GetString(1));
    private static Device ReadDevice(NpgsqlDataReader row) => new(row.GetInt32(0), row.GetString(1), row.GetInt32(2), row.GetInt32(3));
    private static FinanceEntry ReadFinanceEntry(NpgsqlDataReader row) => new(row.GetInt32(0), row.GetFieldValue<DateOnly>(1),
        row.GetString(2), row.GetString(3), row.GetDecimal(4));
    private static Trainer ReadTrainer(NpgsqlDataReader row) => new(row.GetInt32(0), row.GetString(1), row.GetDecimal(2));
    private static Member ReadMember(NpgsqlDataReader row) => new(row.GetInt32(0), row.GetString(1), row.GetDecimal(2));
    private static Session ReadSession(NpgsqlDataReader row) => new(row.GetInt32(0), row.GetFieldValue<DateOnly>(1),
        row.GetFieldValue<TimeOnly>(2), row.GetInt32(3), row.GetInt32(4), row.GetInt32(5));
}
