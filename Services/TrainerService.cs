using System.ComponentModel.DataAnnotations;
using StudioManagement.DTOs;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Eğitmen listesini, saatlik ücretini, eğitmen eklemeyi ve silmeyi yönetir.
public class TrainerService(IStudioRepository repository)
{
    public IReadOnlyList<LookupDto> GetTrainers()
    {
        return repository.GetTrainers()
            .Select(x => new LookupDto(x.Id, x.Name))
            .ToArray();
    }

    public TrainerFeeDto GetTrainerFee(int id)
    {
        var trainer = repository.GetTrainer(id) ?? throw new KeyNotFoundException("Eğitmen bulunamadı.");
        return new TrainerFeeDto(trainer.Id, trainer.HourlyFee, "TRY");
    }

    public TrainerFeeDto UpdateTrainerFee(int id, TrainerFeeRequest request)
    {
        var trainer = repository.GetTrainer(id) ?? throw new KeyNotFoundException("Eğitmen bulunamadı.");
        var amount = InputRules.Money(request.HourlyFee, "Saatlik ücret");
        repository.UpdateTrainer(trainer with { HourlyFee = amount });
        return GetTrainerFee(id);
    }

    public LookupDto Create(TrainerRequest request)
    {
        var name = InputRules.Name(request.Name, "Eğitmen adı");
        var fee = InputRules.Money(request.HourlyFee, "Saatlik ücret");
        var trainer = repository.AddTrainer(name, fee);
        return new LookupDto(trainer.Id, trainer.Name);
    }

    // Eğitmenin adını ve saatlik ücretini birlikte günceller.
    public LookupDto Update(int id, TrainerRequest request)
    {
        var trainer = repository.GetTrainer(id) ?? throw new KeyNotFoundException("Eğitmen bulunamadı.");
        var updated = trainer with
        {
            Name = InputRules.Name(request.Name, "Eğitmen adı"),
            HourlyFee = InputRules.Money(request.HourlyFee, "Saatlik ücret")
        };
        repository.UpdateTrainer(updated);
        return new LookupDto(updated.Id, updated.Name);
    }

    // Kural: dersi olan eğitmen silinemez; önce dersleri başka eğitmene verilmeli veya silinmeli.
    public void Delete(int id)
    {
        if (repository.GetTrainer(id) is null) throw new KeyNotFoundException("Eğitmen bulunamadı.");
        var sessionCount = repository.GetSessions().Count(x => x.TrainerId == id);
        if (sessionCount > 0)
            throw new ValidationException($"Bu eğitmenin {sessionCount} dersi var. Önce dersleri başka eğitmene verin veya silin.");
        repository.DeleteTrainer(id);
    }
}
