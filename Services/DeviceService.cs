using System.ComponentModel.DataAnnotations;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Salonlardaki cihazları listeler, ekler ve siler; her cihazın var olan bir salona bağlı olmasını sağlar.
public class DeviceService(IStudioRepository repository)
{
    public IReadOnlyList<DeviceDto> GetDevices(int? roomId)
    {
        var rooms = repository.GetRooms().ToDictionary(x => x.Id, x => x.Name);
        if (roomId.HasValue && !rooms.ContainsKey(roomId.Value)) throw new KeyNotFoundException("Salon bulunamadı.");
        return repository.GetDevices(roomId)
            .Select(x => new DeviceDto(x.Id, x.Name, x.RoomId, rooms[x.RoomId], x.Quantity))
            .ToArray();
    }

    public DeviceDto Create(DeviceRequest request)
    {
        var name = InputRules.Name(request.Name, "Cihaz adı");
        var room = repository.GetRooms().FirstOrDefault(x => x.Id == request.RoomId)
            ?? throw new ValidationException("Seçilen salon mevcut değil.");
        if (request.Quantity < 1 || request.Quantity > 1000)
            throw new ValidationException("Adet 1 ile 1000 arasında olmalıdır.");
        var device = repository.AddDevice(new Device(0, name, room.Id, request.Quantity));
        return new DeviceDto(device.Id, device.Name, room.Id, room.Name, device.Quantity);
    }

    public void Delete(int id)
    {
        if (!repository.GetDevices().Any(x => x.Id == id)) throw new KeyNotFoundException("Cihaz bulunamadı.");
        repository.DeleteDevice(id);
    }
}
