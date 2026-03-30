using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using App.Domain;
using Contracts.DAL;
using Contracts.DAL.Repositories;

namespace App.BLL.Services;

public class TagService
{
    private readonly IUnitOfWork _uow;
    
    // Regex to match tags starting with # (e.g., #tag1, #cleaning)
    private static readonly Regex TagRegex = new(@"#(\w+)", RegexOptions.Compiled);

    public TagService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    /// <summary>
    /// Extracts unique tag titles from text (from #tag format)
    /// </summary>
    public static IEnumerable<string> ExtractTags(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return Enumerable.Empty<string>();

        var matches = TagRegex.Matches(text);
        return matches
            .Select(m => m.Groups[1].Value.ToLowerInvariant())
            .Distinct()
            .Take(10) // Maximum 10 tags per service
            .ToList();
    }

    /// <summary>
    /// Processes tags from text and creates/links them to a service.
    /// Returns the list of ServiceTag associations.
    /// </summary>
    public async Task<List<ServiceTag>> ProcessTagsAsync(string text, Guid serviceId)
    {
        var tagTitles = ExtractTags(text).ToList();
        var serviceTags = new List<ServiceTag>();

        foreach (var title in tagTitles)
        {
            var tag = await GetOrCreateTagAsync(title);
            serviceTags.Add(new ServiceTag
            {
                ServiceId = serviceId,
                TagId = tag.Id
            });
        }

        return serviceTags;
    }

    /// <summary>
    /// Gets existing tag by title or creates a new one if it doesn't exist
    /// </summary>
    private async Task<Tag> GetOrCreateTagAsync(string title)
    {
        // Check if tag exists
        var existingTags = await _uow.Tags.FindAsync(t => t.Title == title);
        var existingTag = existingTags.FirstOrDefault();

        if (existingTag != null)
            return existingTag;

        // Create new tag
        var newTag = new Tag
        {
            Id = Guid.NewGuid(),
            Title = title
        };
        
        await _uow.Tags.AddAsync(newTag);
        await _uow.SaveChangesAsync();
        
        return newTag;
    }

    /// <summary>
    /// Gets all tags from database
    /// </summary>
    public async Task<IEnumerable<Tag>> GetAllTagsAsync()
    {
        return await _uow.Tags.GetAllAsync();
    }

    /// <summary>
    /// Gets tags for a specific service
    /// </summary>
    public async Task<IEnumerable<Tag>> GetTagsForServiceAsync(Guid serviceId)
    {
        var serviceTags = await _uow.ServiceTags.FindAsync(st => st.ServiceId == serviceId);
        var tagIds = serviceTags.Select(st => st.TagId).ToList();
        
        var tags = await _uow.Tags.GetAllAsync();
        return tags.Where(t => tagIds.Contains(t.Id)).ToList();
    }

    /// <summary>
    /// Removes all tags from a service
    /// </summary>
    public async Task RemoveAllTagsFromServiceAsync(Guid serviceId)
    {
        var serviceTags = await _uow.ServiceTags.FindAsync(st => st.ServiceId == serviceId);
        foreach (var st in serviceTags)
        {
            _uow.ServiceTags.Remove(st);
        }
        await _uow.SaveChangesAsync();
    }

    /// <summary>
    /// Gets tags for a service as formatted string (e.g., "#tag1 #tag2")
    /// </summary>
    public async Task<string> GetTagsStringForServiceAsync(Guid serviceId)
    {
        var tags = await GetTagsForServiceAsync(serviceId);
        return string.Join(" ", tags.Select(t => $"#{t.Title}"));
    }
}