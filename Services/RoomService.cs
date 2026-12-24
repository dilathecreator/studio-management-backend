using System.ComponentModel.DataAnnotations;
using StudioManagement.DTOs;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Salonları listeler, ekler, adını değiştirir ve boş salonları siler.
public class RoomService(IStudioRepository repository)
{
    public IReadOnlyList<LookupDto> GetRooms()
    {
        return repository.GetRooms()
            .Select(x => new LookupDto(x.Id, x.Name))
            .ToArray();
    }

    public LookupDto Create(RoomRequest request)
    {
        var room = repository.AddRoom(InputRules.Name(request.Name, "Salon adı"));
        return new LookupDto(room.Id, room.Name);
    }

    public LookupDto Update(int id, RoomRequest request)
    {
        var room = repository.GetRooms().FirstOrDefault(x => x.Id == id) ?? throw new KeyNotFoundException("Salon bulunamadı.");
        var updated = room with { Name = InputRules.Name(request.Name, "Salon adı") };
        repository.UpdateRoom(updated);
        return new LookupDto(updated.Id, updated.Name);
    }

    // Kural: içinde ders veya cihaz olan salon silinemez; böylece hiçbir kayıt sahipsiz kalmaz.
    public void Delete(int id)
    {
        if (!repository.GetRooms().Any(x => x.Id == id)) throw new KeyNotFoundException("Salon bulunamadı.");
        var sessionCount = repository.GetSessions(roomId: id).Count;
        if (sessionCount > 0)
            throw new ValidationException($"Bu salonda {sessionCount} ders var. Önce dersleri silin veya başka salona taşıyın.");
        var deviceCount = repository.GetDevices(id).Count;
        if (deviceCount > 0)
            throw new ValidationException($"Bu salonda {deviceCount} cihaz kaydı var. Önce cihazları silin.");
        repository.DeleteRoom(id);
    }
}
