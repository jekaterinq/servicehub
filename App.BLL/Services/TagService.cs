using System.Text.RegularExpressions;
using App.Domain;
using Contracts.DAL;
using Microsoft.EntityFrameworkCore;

namespace App.BLL.Services;

public class TagService
{
    private readonly IUnitOfWork _uow;

    private static readonly Regex TagRegex = new(@"#(\w+)", RegexOptions.Compiled);

    public TagService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public static IEnumerable<string> ExtractTags(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return Enumerable.Empty<string>();

        return TagRegex.Matches(text)
            .Select(m => m.Groups[1].Value.ToLowerInvariant())
            .Distinct()
            .Take(10);
    }

    public async Task<List<ServiceTag>> ProcessTagsAsync(string text, Guid serviceId)
    {
        var tagTitles = ExtractTags(text).ToList();
        if (!tagTitles.Any()) return new List<ServiceTag>();

        // 🔥 1. Забираем ВСЕ нужные теги одним запросом
        var existingTags = await _uow.Tags.Query()
            .Where(t => tagTitles.Contains(t.Title))
            .ToListAsync();

        var existingTitles = existingTags.Select(t => t.Title).ToHashSet();

        // 🔥 2. Создаём только недостающие
        var newTags = tagTitles
            .Where(t => !existingTitles.Contains(t))
            .Select(t => new Tag
            {
                Id = Guid.NewGuid(),
                Title = t
            })
            .ToList();

        if (newTags.Any())
        {
            await _uow.Tags.AddRangeAsync(newTags);
            await _uow.SaveChangesAsync();
        }

        // 🔥 3. Объединяем
        var allTags = existingTags.Concat(newTags).ToList();

        // 🔥 4. Создаём связи
        return allTags.Select(tag => new ServiceTag
        {
            ServiceId = serviceId,
            TagId = tag.Id
        }).ToList();
    }

    public async Task<IEnumerable<Tag>> GetAllTagsAsync()
    {
        return await _uow.Tags.GetAllAsync();
    }

    public async Task<IEnumerable<Tag>> GetTagsForServiceAsync(Guid serviceId)
    {
        return await _uow.Tags.Query()
            .Where(t => t.ServiceTags!.Any(st => st.ServiceId == serviceId))
            .ToListAsync();
    }

    public async Task RemoveAllTagsFromServiceAsync(Guid serviceId)
    {
        var tags = await _uow.ServiceTags.Query()
            .Where(st => st.ServiceId == serviceId)
            .ToListAsync();

        if (!tags.Any()) return;

        _uow.ServiceTags.RemoveRange(tags);
        await _uow.SaveChangesAsync();
    }

    public async Task<string> GetTagsStringForServiceAsync(Guid serviceId)
    {
        var tags = await GetTagsForServiceAsync(serviceId);
        return string.Join(" ", tags.Select(t => $"#{t.Title}"));
    }
}