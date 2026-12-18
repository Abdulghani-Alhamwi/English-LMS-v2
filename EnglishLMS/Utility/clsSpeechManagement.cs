using MicrosoftSpeech = Microsoft.Speech.Synthesis;
using SystemSpeech = System.Speech.Synthesis;
using System.Windows;

namespace EnglishLMS.Utility
{
    public class clsSpeechManagement
    {
        public enum enLagacySpeakersNames : byte { MicrosoftZiraDesktop = 0, MicrosoftDavidDesktop = 1}

        static SystemSpeech.SpeechSynthesizer _LegacyProviderSpeaker = new SystemSpeech.SpeechSynthesizer();
        static MicrosoftSpeech.SpeechSynthesizer? _ModernProviderSpeaker = null;
        public static bool isDefaultOutputSet = false;

        public static void SpeakWordUsingModernProvider(string Word)
        {
            if (string.IsNullOrEmpty(Word?.Trim()))
                return;

                try
                {
                _ModernProviderSpeaker = new MicrosoftSpeech.SpeechSynthesizer();

                if (!isDefaultOutputSet)
                {
                    _ModernProviderSpeaker.SetOutputToDefaultAudioDevice();
                    isDefaultOutputSet = true;
                    SpeakWordUsingModernProvider(Word);
                    return;
                }
                _ModernProviderSpeaker.SpeakAsync(Word);
            }
            catch
            {
                ChangeSpellVoiceUsingLegacyProvider(enLagacySpeakersNames.MicrosoftZiraDesktop);
                SpeakWordUsingLegacyProvider(Word);
            }
        }

        private static bool DoesTextContainsArabic(string text)
        {
            foreach (char c in text)
            {
                if (c >= 0x0600 && c <= 0x06FF)
                    return true;
            }
            return false;
        }

        public static void PrintAsMsgBoxInstalledVoicesMOD()
        {
            // create the synthesizer
            using (MicrosoftSpeech.SpeechSynthesizer speaker = new MicrosoftSpeech.SpeechSynthesizer())
            {
                // set output first
                speaker.SetOutputToDefaultAudioDevice();

                // iterate installed voices safely
                foreach (MicrosoftSpeech.InstalledVoice voice in speaker.GetInstalledVoices())
                {
                    MicrosoftSpeech.VoiceInfo info = voice.VoiceInfo;

                    MessageBox.Show(
                        $"Name: {info.Name}\nCulture: {info.Culture}\nGender: {info.Gender}\nID : {info.Id}",
                        "Installed Voices",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );
                }
            }
        }

        
        public static void SpeakWordUsingLegacyProvider(string Word)
        {
            if(!string.IsNullOrEmpty(Word?.Trim()))
            _LegacyProviderSpeaker.SpeakAsync(Word);
        }

        public static void PrintInstalledVoicesUnderLegacyProvider()
        {
            // create the synthesizer
            using (SystemSpeech.SpeechSynthesizer speaker = new SystemSpeech.SpeechSynthesizer())
            {
                // set output first
                speaker.SetOutputToDefaultAudioDevice();

                // iterate installed voices safely
                foreach (SystemSpeech.InstalledVoice voice in speaker.GetInstalledVoices())
                {
                    SystemSpeech.VoiceInfo info = voice.VoiceInfo;

                    MessageBox.Show(
                        $"Name: {info.Name}\nCulture: {info.Culture}\nGender: {info.Gender}",
                        "Installed Voices",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );
                }
            }
        }

        public static void ChangeSpellVoiceUsingLegacyProvider(enLagacySpeakersNames Name)
        {
            string SpeakerName = (Name == enLagacySpeakersNames.MicrosoftZiraDesktop) ? "Microsoft Zira Desktop" : "Microsoft David Desktop";

            _LegacyProviderSpeaker.SelectVoice(SpeakerName);
        }
        public static List<MicrosoftSpeech.InstalledVoice> GetAllInstalledVoicesUnderModernProvider()
        {
            MicrosoftSpeech.SpeechSynthesizer speaker = new MicrosoftSpeech.SpeechSynthesizer();

                List<MicrosoftSpeech.InstalledVoice> LInstalledVoices =new List<MicrosoftSpeech.InstalledVoice> { };
                LInstalledVoices.AddRange(speaker.GetInstalledVoices());

            return LInstalledVoices;
        }

        public static void ChangeSpellVoiceUsingModernProvider(MicrosoftSpeech.InstalledVoice Sendedvoice)
        {

            using (MicrosoftSpeech.SpeechSynthesizer speaker = new MicrosoftSpeech.SpeechSynthesizer())
            {
                _ModernProviderSpeaker = new MicrosoftSpeech.SpeechSynthesizer();

                // set output first
                speaker.SetOutputToDefaultAudioDevice();
                // iterate installed voices safely
                foreach (MicrosoftSpeech.InstalledVoice voice in speaker.GetInstalledVoices())
                {
                    if (Sendedvoice.VoiceInfo.Name == voice.VoiceInfo.Name)
                    {
                        _ModernProviderSpeaker.SelectVoice(voice.VoiceInfo.Name);
                        return;
                    }
                }
                MessageBox.Show("FAIL");

            }
        }
    }
}
