namespace BarbieFashionDesigner
{
    /// <summary>
    /// Abstraction for voice-over playback.
    /// Implemented by BFDVOManager. Consumers will use this interface
    /// via DI injection instead of accessing BFDVOManager.instance directly.
    /// </summary>
    public interface IBFDVOService
    {
        void Play_VoiceOver(VO_Enum voType, int index = -1);
        int Get_Random_VoiceOver_Index(VO_Enum voType);
        float Get_VoiceOver_Length(VO_Enum voType, int index = 0);
        void PlayRandomEncouragementVO();
        void PlayRandomEncouragementVO_NonFrequent();
        VO_Enum Get_Random_Encouragement_VO();
        void LoadAll_AudioClips();
    }
}
