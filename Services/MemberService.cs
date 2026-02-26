using BookHive.Data;
using BookHive.Models;
using BookHive.DTOs;
using Microsoft.EntityFrameworkCore;

namespace BookHive.Services;

public class MemberService : IMemberService
{
    private readonly BookHiveContext _bookHiveContext;
    public MemberService(BookHiveContext bookHiveContext)
    {
        _bookHiveContext = bookHiveContext;
    }
    public async Task<Member> CreateMember(Member member)
    {
        await _bookHiveContext.Members.AddAsync(member);
        await _bookHiveContext.SaveChangesAsync();
        return member;
    }

    public async Task<bool> DeleteMember(int id)
    {
        var rowsAffected = await _bookHiveContext.Members.Where(m => m.Id == id).ExecuteDeleteAsync();
        return rowsAffected > 0;
    }

    public async Task<IEnumerable<MemberResponse>> GetAllMembers()
    {
        return await _bookHiveContext.Members.Select(m => new MemberResponse
        {
            Id = m.Id,
            Name = m.Name,
            Email = m.Email,
            MembershipDate = m.MembershipDate
        }).ToListAsync();        
    }

    public async Task<MemberResponse> GetById(int id)
    {
        var member = await _bookHiveContext.Members.FindAsync(id);
        if (member == null) return null;
        return new MemberResponse
        {
            Id = member.Id,
            Name = member.Name,
            Email = member.Email,
            MembershipDate = member.MembershipDate
    };
    }
    public async Task<bool> UpdateMember(int id, Member updatedMember)
    {
         var existingMember = await _bookHiveContext.Members.FindAsync(id);
        if (existingMember is null) return false;

        existingMember.Name = updatedMember.Name;
        existingMember.Email = updatedMember.Email;

        await _bookHiveContext.SaveChangesAsync();
        return true;
    }
}