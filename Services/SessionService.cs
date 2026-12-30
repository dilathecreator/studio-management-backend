using System.ComponentModel.DataAnnotations;
using System.Globalization;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Programı filtreler, yeni oturumun tarihini ve ilişkili kayıtlarını doğrular.
public class SessionService(IStudioRepository repository, StudioClock clock)
{
    public IReadOnlyList<TodaySessionDto> GetToday()
    {
        return repository.GetSessions(clock.Today)
            .Select(ToDto)
            .Select(x => new TodaySessionDto(x.Id, x.Time, x.Lesson, x.Room, x.Trainer))
            .ToArray();
    }

    public IReadOnlyList<SessionDto> GetSessions(DateOnly? date, int? roomId)
    {
        if (roomId.HasValue && roomId <= 0)
            throw new ValidationException("Salon kimliği pozitif olmalıdır.");
        if (roomId.HasValue && !repository.GetRooms().Any(x => x.Id == roomId))
            throw new KeyNotFoundException("Salon bulunamadı.");
        return repository.GetSessions(date, roomId).Select(ToDto).ToArray();
    }

    public SessionDto GetById(int id) => ToDto(repository.GetSession(id)
        ?? throw new KeyNotFoundException("Oturum bulunamadı."));

    public SessionDto Create(SessionRequest request)
    {
        var session = ValidateAndMap(0, request);
        return ToDto(repository.AddSession(session));
    }

    public SessionDto Update(int id, SessionRequest request)
    {
        if (repository.GetSession(id) is null) throw new KeyNotFoundException("Oturum bulunamadı.");
        var session = ValidateAndMap(id, request);
        repository.UpdateSession(session);
        return ToDto(session);
    }

    public void Delete(int id)
    {
        if (repository.GetSession(id) is null) throw new KeyNotFoundException("Oturum bulunamadı.");
        repository.DeleteSession(id);
    }

    // ---- Üye–oturum kayıtları
    public IReadOnlyList<LookupDto> GetSessionMembers(int sessionId)
    {
        RequireSession(sessionId);
        var names = repository.GetMembers().ToDictionary(x => x.Id, x => x.Name);
        return repository.GetSessionBookings(sessionId).Select(x => new LookupDto(x.MemberId, names[x.MemberId])).ToArray();
    }

    public IReadOnlyList<LookupDto> AddSessionMember(int sessionId, SessionMemberRequest request)
    {
        RequireSession(sessionId);
        if (repository.GetMember(request.MemberId) is null) throw new ValidationException("Seçilen üye mevcut değil.");
        if (repository.GetSessionBookings(sessionId).Any(x => x.MemberId == request.MemberId))
            throw new ValidationException("Bu üye zaten bu oturuma kayıtlı.");
        repository.AddSessionBooking(new SessionBooking(sessionId, request.MemberId));
        return GetSessionMembers(sessionId);
    }

    // Yalnızca kayıt kaldırılır: üye ve oturum silinmez.
    public void RemoveSessionMember(int sessionId, int memberId)
    {
        RequireSession(sessionId);
        if (!repository.GetSessionBookings(sessionId).Any(x => x.MemberId == memberId))
            throw new KeyNotFoundException("Bu üye bu oturuma kayıtlı değil.");
        repository.DeleteSessionBooking(sessionId, memberId);
    }

    // Üyenin kayıtlı olduğu oturumlar (tarih ve saate göre).
    public IReadOnlyList<SessionDto> GetMemberSessions(int memberId)
    {
        if (repository.GetMember(memberId) is null) throw new KeyNotFoundException("Üye bulunamadı.");
        var ids = repository.GetMemberBookings(memberId).Select(x => x.SessionId).ToHashSet();
        return repository.GetSessions().Where(x => ids.Contains(x.Id)).Select(ToDto).ToArray();
    }

    private void RequireSession(int id)
    {
        if (repository.GetSession(id) is null) throw new KeyNotFoundException("Oturum bulunamadı.");
    }

    private Session ValidateAndMap(int id, SessionRequest request)
    {
        if (request.Date is null || request.Date == DateOnly.MinValue)
            throw new ValidationException("Geçerli bir tarih girin (yyyy-MM-dd).");
        if (!TimeOnly.TryParseExact(request.Time, "HH.mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var time))
            throw new ValidationException("Saat HH.mm biçiminde olmalıdır; örnek: 17.00.");
        var lesson = repository.GetLessonTypes().FirstOrDefault(x => x.Id == request.LessonTypeId)
            ?? throw new ValidationException("Seçilen ders türü mevcut değil.");
        var room = repository.GetRooms().FirstOrDefault(x => x.Id == request.RoomId)
            ?? throw new ValidationException("Seçilen salon mevcut değil.");
        CheckRoomFitsLesson(room, lesson);
        if (repository.GetTrainer(request.TrainerId) is null)
            throw new ValidationException("Seçilen eğitmen mevcut değil.");
        return new Session(id, request.Date.Value, time, request.LessonTypeId, request.RoomId, request.TrainerId);
    }

    // Ders türleri. Örnek: "Yin Yoga" dersinin türü "yoga"dır.
    private static readonly string[] LessonKinds = ["reformer", "pilates", "yoga", "meditasyon", "reiki"];

    // Salon–ders uyumu: dersin türü salonun adında geçmiyorsa o salonda oturum açılamaz.
    // Örnek: "Mat Pilates" yalnızca adında "pilates" geçen salonda açılabilir.
    // Adında hiçbir tür geçmeyen salon (ör. "Salon 1") genel salondur, her derse açıktır.
    private void CheckRoomFitsLesson(Room room, LessonType lesson)
    {
        var lessonKinds = LessonKinds.Where(kind => NameContains(lesson.Name, kind)).ToArray();
        var roomHasKind = LessonKinds.Any(kind => NameContains(room.Name, kind));
        if (lessonKinds.Length == 0 || !roomHasKind || lessonKinds.Any(kind => NameContains(room.Name, kind)))
            return;

        var suitableRooms = repository.GetRooms()
            .Where(x => lessonKinds.Any(kind => NameContains(x.Name, kind)))
            .Select(x => x.Name)
            .ToArray();
        var hint = suitableRooms.Length > 0 ? $" Uygun salon: {string.Join(", ", suitableRooms)}." : "";
        throw new ValidationException($"Hata: {room.Name} salonunda {lesson.Name} oturumu açılamaz.{hint}");
    }

    // Büyük-küçük harf farkını Türkçe kurallarına göre yok sayar ("PİLATES" = "pilates").
    private static bool NameContains(string name, string word) =>
        CultureInfo.GetCultureInfo("tr-TR").CompareInfo.IndexOf(name, word, CompareOptions.IgnoreCase) >= 0;

    private SessionDto ToDto(Session session)
    {
        // Oturum kimliklerle saklanır; ekranda ders, salon ve eğitmen adları da gerekir.
        var lesson = repository.GetLessonTypes().Single(x => x.Id == session.LessonTypeId);
        var room = repository.GetRooms().Single(x => x.Id == session.RoomId);
        var trainer = repository.GetTrainer(session.TrainerId)!;
        return new SessionDto(session.Id, session.Date, session.Time.ToString("HH.mm", CultureInfo.InvariantCulture),
            lesson.Id, lesson.Name, room.Id, room.Name, trainer.Id, trainer.Name);
    }
}
