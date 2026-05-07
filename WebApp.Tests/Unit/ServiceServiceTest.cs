using App.Application.Interfaces;
using App.Application.Services;
using App.Domain;
using App.Domain.Entities;
using Moq;
using Xunit;

namespace WebApp.Tests.Unit;

public class ServicesServiceTests
{
    [Fact]
    public async Task CreateServiceAsync_ShouldAddService_AndSave()
    {
        // Arrange
        var service = new Service
        {
            Id = Guid.NewGuid(),
            ProviderId = Guid.NewGuid(),
            Title = "Test",
            Price = 100
        };

        var servicesRepo = new Mock<IRepository<Service>>();
        var serviceTagsRepo = new Mock<IRepository<ServiceTag>>();

        var uow = new Mock<IUnitOfWork>();
        uow.Setup(x => x.Services).Returns(servicesRepo.Object);
        uow.Setup(x => x.ServiceTags).Returns(serviceTagsRepo.Object);
        uow.Setup(x => x.SaveChangesAsync()).ReturnsAsync(1);
        
        var tagService = new TagService(uow.Object);

        var serviceService = new MyServicesService(uow.Object, tagService);
        
        await serviceService.CreateServiceAsync(service);

        servicesRepo.Verify(x => x.AddAsync(service), Times.Once);
        uow.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteServiceAsync_ShouldDelete_WhenOwner()
    {
        var serviceId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        var service = new Service
        {
            Id = serviceId,
            ProviderId = userId
        };

        var servicesRepo = new Mock<IRepository<Service>>();
        servicesRepo.Setup(x => x.FirstOrDefaultAsync(
                It.IsAny<System.Linq.Expressions.Expression<Func<Service, bool>>>(),
                It.IsAny<System.Linq.Expressions.Expression<Func<Service, object>>[]>()))
            .ReturnsAsync(service);

        var serviceTagsRepo = new Mock<IRepository<ServiceTag>>();
        serviceTagsRepo.Setup(x => x.FindAsync(
                It.IsAny<System.Linq.Expressions.Expression<Func<ServiceTag, bool>>>()))
            .ReturnsAsync(new List<ServiceTag>());

        var uow = new Mock<IUnitOfWork>();
        uow.Setup(x => x.Services).Returns(servicesRepo.Object);
        uow.Setup(x => x.ServiceTags).Returns(serviceTagsRepo.Object);
        uow.Setup(x => x.SaveChangesAsync()).ReturnsAsync(1);

        var tagService = new TagService(uow.Object);

        var serviceService = new MyServicesService(uow.Object, tagService);

        var result = await serviceService.DeleteServiceAsync(serviceId, userId);

        Assert.True(result);
        servicesRepo.Verify(x => x.Remove(service), Times.Once);
        serviceTagsRepo.Verify(x => x.RemoveRange(It.IsAny<IEnumerable<ServiceTag>>()), Times.Once);
        uow.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteServiceAsync_ShouldReturnFalse_WhenNotOwner()
    {
        var serviceId = Guid.NewGuid();
        var otherUser = Guid.NewGuid();

        var servicesRepo = new Mock<IRepository<Service>>();
        servicesRepo.Setup(x => x.FirstOrDefaultAsync(
                It.IsAny<System.Linq.Expressions.Expression<Func<Service, bool>>>(),
                It.IsAny<System.Linq.Expressions.Expression<Func<Service, object>>[]>()))
            .ReturnsAsync((Service?)null);

        var serviceTagsRepo = new Mock<IRepository<ServiceTag>>();

        var uow = new Mock<IUnitOfWork>();
        uow.Setup(x => x.Services).Returns(servicesRepo.Object);
        uow.Setup(x => x.ServiceTags).Returns(serviceTagsRepo.Object);

        var tagService = new TagService(uow.Object);

        var serviceService = new MyServicesService(uow.Object, tagService);
        
        var result = await serviceService.DeleteServiceAsync(serviceId, otherUser);

        Assert.False(result);
        servicesRepo.Verify(x => x.Remove(It.IsAny<Service>()), Times.Never);
        serviceTagsRepo.Verify(x => x.RemoveRange(It.IsAny<IEnumerable<ServiceTag>>()), Times.Never);
    }
    
    
    //slots for services
    
    [Fact]
    public async Task CreateAvailabilitySlotAsync_ShouldCreateSlot_AndSetEndTime()
    {
        // Arrange
        var serviceId = Guid.NewGuid();
        var providerId = Guid.NewGuid();

        var service = new Service
        {
            Id = serviceId,
            ProviderId = providerId,
            DurationMinutes = 60
        };

        var slot = new AvailabilitySlot
        {
            Id = Guid.NewGuid(),
            StartTime = DateTime.UtcNow
        };

        var servicesRepo = new Mock<IRepository<Service>>();
        servicesRepo.Setup(x => x.FirstOrDefaultAsync(
                It.IsAny<System.Linq.Expressions.Expression<Func<Service, bool>>>(),
                It.IsAny<System.Linq.Expressions.Expression<Func<Service, object>>[]>()))
            .ReturnsAsync(service);

        var slotsRepo = new Mock<IRepository<AvailabilitySlot>>();

        var uow = new Mock<IUnitOfWork>();
        uow.Setup(x => x.Services).Returns(servicesRepo.Object);
        uow.Setup(x => x.AvailabilitySlots).Returns(slotsRepo.Object);
        uow.Setup(x => x.SaveChangesAsync()).ReturnsAsync(1);

        var tagService = new TagService(uow.Object);

        var serviceService = new MyServicesService(uow.Object, tagService);

        // Act
        var result = await serviceService.CreateAvailabilitySlotAsync(
            serviceId,
            providerId,
            slot);

        // Assert
        Assert.Equal(serviceId, result.ServiceId);
        Assert.Equal(providerId, result.ProviderId);

        Assert.Equal(
            result.StartTime.AddMinutes(60),
            result.EndTime);

        slotsRepo.Verify(x => x.AddAsync(slot), Times.Once);
        uow.Verify(x => x.SaveChangesAsync(), Times.Once);
    }
    
    [Fact]
    public async Task DeleteAvailabilitySlotAsync_ShouldDeleteSlot()
    {
        // Arrange
        var slotId = Guid.NewGuid();
        var serviceId = Guid.NewGuid();
        var providerId = Guid.NewGuid();

        var slot = new AvailabilitySlot
        {
            Id = slotId,
            ServiceId = serviceId,
            ProviderId = providerId
        };

        var slotsRepo = new Mock<IRepository<AvailabilitySlot>>();

        slotsRepo.Setup(x => x.FirstOrDefaultAsync(
                It.IsAny<System.Linq.Expressions.Expression<Func<AvailabilitySlot, bool>>>(),
                It.IsAny<System.Linq.Expressions.Expression<Func<AvailabilitySlot, object>>[]>()))
            .ReturnsAsync(slot);

        var uow = new Mock<IUnitOfWork>();
        uow.Setup(x => x.AvailabilitySlots).Returns(slotsRepo.Object);
        uow.Setup(x => x.SaveChangesAsync()).ReturnsAsync(1);

        var tagService = new TagService(uow.Object);

        var serviceService = new MyServicesService(uow.Object, tagService);

        // Act
        await serviceService.DeleteAvailabilitySlotAsync(
            slotId,
            serviceId,
            providerId);

        // Assert
        slotsRepo.Verify(x => x.Remove(slot), Times.Once);
        uow.Verify(x => x.SaveChangesAsync(), Times.Once);
    }
}