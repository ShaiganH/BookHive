using BookHive.DTOs;
using BookHive.Models;

namespace BookHive.Services;

public interface IMemberService
{
    public Task<Member> CreateMember(Member member);
    public Task<IEnumerable<MemberResponse>> GetAllMembers();
    public Task<MemberResponse> GetById(int id);
    public Task<bool> UpdateMember(int id, Member updatedMember);
    public Task<bool> DeleteMember(int id);
}