using BookHive.Models;
using BookHive.Services;
using Microsoft.AspNetCore.Mvc;


[ApiController]
[Route("api/[controller]")]
public class MemberController : ControllerBase
{
    private readonly IMemberService _memberService;

    //Dependency Injection
    public MemberController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Member member)
    {
        var createdMember = await _memberService.CreateMember(member);
        return CreatedAtAction(nameof(GetById), new { id = createdMember.Id }, createdMember);
    }

    [HttpGet]
    public async Task<IActionResult> GetMembers()
    {
        var Members = await _memberService.GetAllMembers();
        return Ok(Members);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var Member = await _memberService.GetById(id);
        return Member is not null ? Ok(Member) : NotFound("Member not found");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Member member)
    {
        if (id != member.Id) return BadRequest("ID mismatch");
        var result = await _memberService.UpdateMember(id, member);
        if (!result) return NotFound("Member not found");
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _memberService.DeleteMember(id);
        if(result == false) return BadRequest("No Member found with the provided ID");
        return NoContent();
    }


}