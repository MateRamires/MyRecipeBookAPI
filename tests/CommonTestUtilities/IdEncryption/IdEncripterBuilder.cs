using Sqids;

namespace CommonTestUtilities.IdEncryption;

public class IdEncripterBuilder
{
    public static SqidsEncoder<long> Build() 
    {
        return new SqidsEncoder<long>(new()
        {
            MinLength = 3,
            Alphabet = "i3SH6Gd7zOv8ubk5eUNw9JjnhsxBQyMaFml1gtYoEVAqf0rPKpLD2WXTIcC4ZR"
        });
    }
}
