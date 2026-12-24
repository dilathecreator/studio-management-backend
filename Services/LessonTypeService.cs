using System.ComponentModel.DataAnnotations;
using StudioManagement.DTOs;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Ders türlerini listeler, ekler, adını değiştirir ve oturumu olmayan ders türlerini siler.
public class LessonTypeService(IStudioRepository repository)
{
    public IReadOnlyList<LookupDto> GetLessonTypes()
    {
        return repository.GetLessonTypes()
            .Select(x => new LookupDto(x.Id, x.Name))
            .ToArray();
    }

    public LookupDto Create(LessonTypeRequest request)
    {
        var lessonType = repository.AddLessonType(ValidateName(request.Name, ignoreId: 0));
        return new LookupDto(lessonType.Id, lessonType.Name);
    }

    public LookupDto Update(int id, LessonTypeRequest request)
    {
        var lessonType = repository.GetLessonTypes().FirstOrDefault(x => x.Id == id)
            ?? throw new KeyNotFoundException("Ders türü bulunamadı.");
        var updated = lessonType with { Name = ValidateName(request.Name, ignoreId: id) };
        repository.UpdateLessonType(updated);
        return new LookupDto(updated.Id, updated.Name);
    }

    // Aynı adla iki ders olamaz (büyük/küçük harf fark etmez). Düzenlenen dersin kendi adı sayılmaz.
    private string ValidateName(string? value, int ignoreId)
    {
        var name = InputRules.Name(value, "Ders adı");
        if (repository.GetLessonTypes().Any(x => x.Id != ignoreId && string.Equals(x.Name, name, StringComparison.CurrentCultureIgnoreCase)))
            throw new ValidationException($"“{name}” adında bir ders zaten var.");
        return name;
    }

    // Kural: programda oturumu olan ders silinemez. Üyelerin bu derse kayıtları dersle birlikte silinir.
    public void Delete(int id)
    {
        if (!repository.GetLessonTypes().Any(x => x.Id == id)) throw new KeyNotFoundException("Ders türü bulunamadı.");
        var sessionCount = repository.GetSessions().Count(x => x.LessonTypeId == id);
        if (sessionCount > 0)
            throw new ValidationException($"Bu dersin programda {sessionCount} oturumu var. Önce oturumları silin veya başka derse çevirin.");
        repository.DeleteLessonType(id);
    }
}
