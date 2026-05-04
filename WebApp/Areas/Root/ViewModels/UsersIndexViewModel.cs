using System.Collections.Generic;
using App.Domain.Identity;

namespace WebApp.Areas.Root.ViewModels;

public class UsersIndexViewModel
{
    public IEnumerable<AppUser> Users { get; set; } = new List<AppUser>();
    public string? Search { get; set; }
}