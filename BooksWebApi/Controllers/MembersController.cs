using BooksWebApi.Data;
using BooksWebApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class MembersController : ControllerBase
{
    private readonly AppDbContext _context;

    public MembersController(AppDbContext context)
    {
        _context = context;
    }

    // POST api/members → Add New Member
    [HttpPost]
    public async Task<IActionResult> AddMember([FromBody] AddMemberDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (await _context.Members.AnyAsync(m => m.Email == dto.Email))
            return BadRequest("Email already exists.");

        var member = new Member
        {
            Name = dto.Name,
            Email = dto.Email,
            Phone = dto.Phone,
            JoinDate = DateTime.Now
        };

        _context.Members.Add(member);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetMember), new { id = member.MemberId }, member);
    }

    // GET api/members/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetMember(int id)
    {
        var member = await _context.Members.FindAsync(id);
        if (member == null)
            return NotFound("Member not found.");

        return Ok(member);
    }

    // GET api/members
    [HttpGet]
    public async Task<IActionResult> GetAllMembers()
    {
        var members = await _context.Members.ToListAsync();
        return Ok(members);
    }

    // PUT api/members/{id} → UPDATE MEMBER
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMember(int id, [FromBody] UpdateMemberDto dto)
    {
        var member = await _context.Members.FindAsync(id);

        if (member == null)
            return NotFound("Member not found.");

        // Check email unique (except this member)
        if (await _context.Members.AnyAsync(m => m.Email == dto.Email && m.MemberId != id))
            return BadRequest("Email already exists.");

        member.Name = dto.Name;
        member.Email = dto.Email;
        member.Phone = dto.Phone;

        await _context.SaveChangesAsync();
        return Ok(member);
    }

    // DELETE api/members/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMember(int id)
    {
        var member = await _context.Members.FindAsync(id);
        if (member == null)
            return NotFound("Member not found.");

      


        _context.Members.Remove(member);
        await _context.SaveChangesAsync();

        return Ok("Member deleted successfully.");
    }
}
