namespace forum.DomainEntities.DomainHashService;
public interface IHashProvider
{
    string Secure(string rawPassword);
    bool Verify(string rawPassword, string hashedPassword);
}








