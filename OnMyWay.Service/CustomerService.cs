using System.Linq;
using Microsoft.EntityFrameworkCore;
using OnMyWay.Data;
using OnMyWay.Data.Entities;
using OnMyWay.Service.Exceptions;

namespace OnMyWay.Service;

public class CustomerService : ICustomerService
{
    private readonly AppDbContext _context;

    public CustomerService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<int> AddCustomer(SaveCustomerDto dto)
    {
        var phoneTaken = await _context.Users
            .IgnoreQueryFilters()
            .AnyAsync(u => u.PhoneNumber == dto.PhoneNumber);
        if (phoneTaken)
            throw new ConflictException($"Another customer has the phone {dto.PhoneNumber}.");

        if (dto.Email is not null)
        {
            var emailTaken = await _context.Users
                .IgnoreQueryFilters()
                .AnyAsync(u => u.Email == dto.Email);
            if (emailTaken)
                throw new ConflictException($"Another customer has the email {dto.Email}.");
        }

        var user = new User
        {
            PhoneNumber = dto.PhoneNumber,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Gender = dto.Gender,
            Email = dto.Email,
            IsDeleted = false
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return user.Id;
    }

    public async Task<CustomerDto> GetCustomer(int customerId)
    {
        var user = await _context.Users
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Id == customerId);
        if (user is null)
            throw new NotFoundException($"Customer {customerId} was not found.");

        return new CustomerDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNumber = user.PhoneNumber,
            Email = user.Email,
            Gender = user.Gender.ToString()
        };
    }

    public async Task ChangeCustomer(int customerId, SaveCustomerDto dto)
    {
        var user = await _context.Users
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Id == customerId);
        if (user is null)
            throw new NotFoundException($"Customer {customerId} was not found.");

        var phoneTaken = await _context.Users
            .IgnoreQueryFilters()
            .AnyAsync(u => u.Id != customerId && u.PhoneNumber == dto.PhoneNumber);
        if (phoneTaken)
            throw new ConflictException($"Another customer has the phone {dto.PhoneNumber}.");

        if (dto.Email is not null)
        {
            var emailTaken = await _context.Users
                .IgnoreQueryFilters()
                .AnyAsync(u => u.Id != customerId && u.Email == dto.Email);
            if (emailTaken)
                throw new ConflictException($"Another customer has the email {dto.Email}.");
        }

        user.PhoneNumber = dto.PhoneNumber;
        user.FirstName = dto.FirstName;
        user.LastName = dto.LastName;
        user.Gender = dto.Gender;
        user.Email = dto.Email;

        await _context.SaveChangesAsync();
    }
}
