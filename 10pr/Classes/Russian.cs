using System;
using System.Collections.Generic;
using System.IO.Packaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace _10pr.Classes
{
    public class Russian : Human
    {
        private List<Phrase> Phrases {  get; set; }
        private int stepAudio;
        private int StepAudio
        {
            get { return stepAudio; }
            set
            {
                stepAudio = value;
                if (stepAudio > Phrases.Count - 1)
                    stepAudio = 0;
            }
        }
        public Russian(string Name, string Img): base(Name, Img)
        {
            this.Phrases = AllPhrases();
        }
        public override void Speak(Label Phrase)
        {
            Phrase.Content = Phrases[stepAudio]._Phraze;
            MainWindow.MediaPlayer.Play();
            StepAudio++;
        }

        public static List<Phrase> AllPhrases()
        {
            List<Phrase> allPhrases = new List<Phrase>();

            allPhrases.Add(new Phrase("Привет", @"\Voices\hello.mp3"));
            allPhrases.Add(new Phrase("Как дела?", @"\Voices\how_are_u.mp3"));
            allPhrases.Add(new Phrase("Меня зовут Егор", @"\Voices\my_name.mp3"));

            return allPhrases;
        }
    }
}
