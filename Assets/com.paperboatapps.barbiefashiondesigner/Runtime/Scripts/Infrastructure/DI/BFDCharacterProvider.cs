namespace BarbieFashionDesigner
{
    /// <summary>
    /// Holder for the dynamically spawned character instance.
    /// Registered as Singleton in BFDProjectScope (survives scene transitions).
    ///
    /// BFDGameManager sets the character after Instantiate + InjectGameObject.
    /// Consumers inject this provider to access the current IBFDCharacter.
    ///
    /// The character is cleared when:
    ///   - BFDScrapbook destroys the character (entering scrapbook)
    ///   - BFDEthnicitySelection destroys the character (re-selecting ethnicity)
    /// </summary>
    public class BFDCharacterProvider
    {
        public IBFDCharacter Character { get; private set; }

        public void SetCharacter(IBFDCharacter character)
        {
            Character = character;
        }

        public void ClearCharacter()
        {
            Character = null;
        }
    }
}
