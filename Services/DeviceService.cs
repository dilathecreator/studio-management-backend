using System.ComponentModel.DataAnnotations;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Salonlardaki cihazları listeler, ekler, günceller ve siler; her cihazın var olan bir salona bağlı olmasını sağlar.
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
        var (device, roomName) = ValidateAndMap(0, request);
        var saved = repository.AddDevice(device);
        return new DeviceDto(saved.Id, saved.Name, saved.RoomId, roomName, saved.Quantity);
    }

    // Cihazın adı, adedi ve bulunduğu salon değiştirilebilir (ör. başka salona taşımak).
    public DeviceDto Update(int id, DeviceRequest request)
    {
        if (!repository.GetDevices().Any(x => x.Id == id)) throw new KeyNotFoundException("Cihaz bulunamadı.");
        var (device, roomName) = ValidateAndMap(id, request);
        repository.UpdateDevice(device);
        return new DeviceDto(device.Id, device.Name, device.RoomId, roomName, device.Quantity);
    }

    private (Device Device, string RoomName) ValidateAndMap(int id, DeviceRequest request)
    {
        var name = InputRules.Name(request.Name, "Cihaz adı");
        var room = repository.GetRooms().FirstOrDefault(x => x.Id == request.RoomId)
            ?? throw new ValidationException("Seçilen salon mevcut değil.");
        if (request.Quantity < 1 || request.Quantity > 1000)
            throw new ValidationException("Adet 1 ile 1000 arasında olmalıdır.");
        return (new Device(id, name, room.Id, request.Quantity), room.Name);
    }

    public void Delete(int id)
    {
        if (!repository.GetDevices().Any(x => x.Id == id)) throw new KeyNotFoundException("Cihaz bulunamadı.");
        repository.DeleteDevice(id);
    }
}
