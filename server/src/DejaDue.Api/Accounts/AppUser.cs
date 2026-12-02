using Microsoft.AspNetCore.Identity;

namespace DejaDue.Api.Accounts;

public class AppUser : IdentityUser<Guid>   // KEY를 STRING 대신 UUID로
{

}
