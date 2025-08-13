using CompanyEmployees.Models;

namespace CompanyEmployees.Services
{
    public class BetterPlayerGenerator : IPlayerGenerator
    {
        // Campos
        private readonly string[] _maleNames = { "John", "Roger" };
        private readonly string[] _femaleNames = { "Imoen", "Jaheira" };

        // Métodos

        public Player CreateNewPlayer()
        {
            string playerName;
            var random = new Random();
            var playerNameIndex = random.Next(0, _maleNames.Length);
            var playerHairColor = random.Next(7);
            var playerGenderIndex = random.Next(2);
            var playerAge = random.Next(18, 100);
            var strength = random.Next(8, 18);

            if (playerNameIndex == 0)
            {
                playerName = _maleNames[playerNameIndex];
            }
            else
            {
                playerName = _femaleNames[playerNameIndex];
            };

            return new Player()
            {
                Name = $"Better - {playerName}",
                Gender = (Gender)playerGenderIndex,
                HairColor = (HairColor)playerHairColor,
                Age = playerAge,
                Strength = strength,
                Race = "Better - Human"
            };
        }
    }
}
