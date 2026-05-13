using System;
using System.Threading;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using System.Collections.Generic;
using System.Linq;

namespace NotesOOP_new
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //        var sine20Seconds = new SignalGenerator()
            //        {
            //            Gain = 0.2,
            //            Frequency = 523,
            //            Type = SignalGeneratorType.Pink
            //        }
            //.Take(TimeSpan.FromSeconds(20));
            //        using (var wo = new WaveOutEvent())
            //        {
            //            wo.Init(sine20Seconds);
            //            wo.Play();
            //            while (wo.PlaybackState == PlaybackState.Playing)
            //            {
            //                Thread.Sleep(500);
            //            }
            //        }

            Scale Pentatonic = new Scale("A Minor Pentatonic", new int[] { 440, 523, 587, 660, 784 }, "Am");
            List<int> frequencies = Pentatonic.generateNotes(30);
            Pentatonic.playMelody(frequencies);

        }
       
    }

}

// Parent Class
internal class Scale

{
    // Atributes
    public string name { get; set; }
    public int[] notes { get; set; }
    public string key { get; set; }

    // Constructor 
    public Scale(string scalelName, int[] scaleNotes, string scaleKey)
    {
        name = scalelName;
        notes = scaleNotes;
        key = scaleKey;
    }

    // Methods
    // Generate Melody 
     public List<int> generateNotes(int anountofnotes) {
        // New list to hold melody
        List<int> newmelody = new List<int> { };

        // Random object
        Random rnd = new Random();

        for (int i = 0; i < anountofnotes; i++)
        {
            // Get random index
            int index = rnd.Next(notes.Length);
            // Add to list
            newmelody.Add(notes[index]);
        }

        for (int i = 0; i < newmelody.Count; i++)
        {
            Console.WriteLine(newmelody[i]);
        }

        return newmelody;
    }


    // Play Melody
    public void playMelody(List<int> frequencies)
    {
        Console.WriteLine($"Playing {name}");

        for(int i = 0; i < frequencies.Count; i++)
        {
            Console.Beep(frequencies[i], 500);
        }
    }
    
   
}