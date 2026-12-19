using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ScooterServiceCRM.Models;

public interface IRecord { int Id { get; set; } }

public enum ScooterStatus
{
    [Display(Name = "Готовий")] Available = 0,
    [Display(Name = "У ремонті")] InRepair = 1,
    [Display(Name = "Виданий")] Returned = 2
}

public enum RequestStatus
{
    [Display(Name = "Нова")] New = 0,
    [Display(Name = "У роботі")] InProgress = 1,
    [Display(Name = "Виконана")] Completed = 2,
    [Display(Name = "Скасована")] Cancelled = 3
}

public sealed class Client : IRecord
{
    [BindNever] public int Id { get; set; }
    [Display(Name = "Ім’я та прізвище"), Required(ErrorMessage = "Вкажіть ім’я клієнта."), StringLength(100, ErrorMessage = "Не більше 100 символів.")]
    public string Name { get; set; } = "";
    [Display(Name = "Телефон"), StringLength(30, ErrorMessage = "Не більше 30 символів."), Phone(ErrorMessage = "Перевірте номер телефону.")]
    public string? Phone { get; set; }
    [Display(Name = "Електронна пошта"), StringLength(120, ErrorMessage = "Не більше 120 символів."), EmailAddress(ErrorMessage = "Перевірте адресу пошти.")]
    public string? Email { get; set; }
    [BindNever] public ICollection<Scooter> Scooters { get; set; } = [];
}

public sealed class Scooter : IRecord
{
    [BindNever] public int Id { get; set; }
    [Display(Name = "Модель"), Required(ErrorMessage = "Вкажіть модель."), StringLength(100, ErrorMessage = "Не більше 100 символів.")]
    public string Model { get; set; } = "";
    [Display(Name = "Серійний номер"), Required(ErrorMessage = "Вкажіть серійний номер."), StringLength(48, ErrorMessage = "Не більше 48 символів.")]
    public string Serial { get; set; } = "";
    [Display(Name = "Власник"), Range(1, int.MaxValue, ErrorMessage = "Оберіть власника.")]
    public int ClientId { get; set; }
    [BindNever] public Client? Client { get; set; }
    [Display(Name = "Статус самоката"), EnumDataType(typeof(ScooterStatus), ErrorMessage = "Невідомий статус.")]
    public ScooterStatus Status { get; set; }
    [BindNever] public ICollection<ServiceRequest> Requests { get; set; } = [];
}

public sealed class ServiceRequest : IRecord
{
    [BindNever] public int Id { get; set; }
    [Display(Name = "Самокат"), Range(1, int.MaxValue, ErrorMessage = "Оберіть самокат.")]
    public int ScooterId { get; set; }
    [BindNever] public Scooter? Scooter { get; set; }
    [Display(Name = "Роботи"), Required(ErrorMessage = "Опишіть роботи."), StringLength(240, ErrorMessage = "Не більше 240 символів.")]
    public string Description { get; set; } = "";
    [Display(Name = "Ціна, грн"), Range(typeof(decimal), "0", "9999999.99", ErrorMessage = "Вкажіть ціну від 0 до 9 999 999,99 грн.")]
    public decimal Price { get; set; }
    [Display(Name = "Статус заявки"), EnumDataType(typeof(RequestStatus), ErrorMessage = "Невідомий статус.")]
    public RequestStatus Status { get; set; }
}
