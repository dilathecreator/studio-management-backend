using System.ComponentModel.DataAnnotations;
using StudioManagement.DTOs;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Ders türlerini listeler, yeni ders türü ekler ve oturumu olmayan ders türlerini siler.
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
        var name = InputRules.Name(request.Name, "Ders adı");
        if (repository.GetLessonTypes().Any(x => string.Equals(x.Name, name, StringComparison.CurrentCultureIgnoreCase)))
            throw new ValidationException($"“{name}” adında bir ders zaten var.");
        var lessonType = repository.AddLessonType(name);
        return new LookupDto(lessonType.Id, lessonType.Name);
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
