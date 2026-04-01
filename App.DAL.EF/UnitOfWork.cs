using System;
using System.Threading.Tasks;
using App.DAL.EF.Repositories;
using App.Domain;
using App.Domain.Identity;
using Contracts.DAL;
using Contracts.DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    
    private IRepository<Category>? _categories;
    private IRepository<Service>? _services;
    private IRepository<AvailabilitySlot>? _availabilitySlots;
    private IRepository<Booking>? _bookings;
    private IRepository<Review>? _reviews;
    private IRepository<Profile>? _profiles;
    private IRepository<AppRefreshToken>? _refreshTokens;
    private IRepository<Tag>? _tags;
    private IRepository<ServiceTag>? _serviceTags;
    private IRepository<Report>? _reports;
    private IRepository<ReportReason>? _reportReasons;
    private IRepository<Currency>? _currencies;
    private IRepository<Country>? _countries;
    private IRepository<City>? _cities;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public IRepository<Category> Categories => 
        _categories ??= new Repository<Category>(_context);
    
    public IRepository<Service> Services => 
        _services ??= new Repository<Service>(_context);
    
    public IRepository<AvailabilitySlot> AvailabilitySlots => 
        _availabilitySlots ??= new Repository<AvailabilitySlot>(_context);
    
    public IRepository<Booking> Bookings => 
        _bookings ??= new Repository<Booking>(_context);
    
    public IRepository<Review> Reviews => 
        _reviews ??= new Repository<Review>(_context);
    
    public IRepository<Profile> Profiles => 
        _profiles ??= new Repository<Profile>(_context);

    public IRepository<AppRefreshToken> RefreshTokens =>
        _refreshTokens ??= new Repository<AppRefreshToken>(_context);
    
    public IRepository<Tag> Tags =>
        _tags ??= new Repository<Tag>(_context);
    
    public IRepository<ServiceTag> ServiceTags =>
        _serviceTags ??= new Repository<ServiceTag>(_context);
    
    public IRepository<Report> Reports =>
        _reports ??= new Repository<Report>(_context);
    
    public IRepository<ReportReason> ReportReasons =>
        _reportReasons ??= new Repository<ReportReason>(_context);
    
    public IRepository<Currency> Currencies =>
        _currencies ??= new Repository<Currency>(_context);
    
    public IRepository<Country> Countries =>
        _countries ??= new Repository<Country>(_context);
    
    public IRepository<City> Cities =>
        _cities ??= new Repository<City>(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task<int> SaveChangesAsync(System.Threading.CancellationToken cancellationToken)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
    
    public async Task<int> ExecuteSqlRawAsync(string sql, params object[] parameters)
    {
        return await _context.Database.ExecuteSqlRawAsync(sql, parameters);
    }
}