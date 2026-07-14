using System;
using System.Collections.Generic;
using System.IO;
using Exiled.API.Features;
using Exiled.API.Features.Toys;
using MEC;
using Mirror;
using NVorbis;
using UnityEngine;
using VoiceChat.Codec;
using VoiceChat.Codec.Enums;
using VoiceChat.Networking;

namespace Bodytaker
{
    internal static class RustPlayer
    {
        private static readonly Dictionary<string, float[]> clips = new Dictionary<string, float[]>();
        private static Config cfg;
        private static byte nextId = 200;

        private static string Folder
        {
            get
            {
                string f = cfg.AudioFolder;
                if (!Path.IsPathRooted(f))
                    f = Path.Combine(Paths.Configs, f);
                return f;
            }
        }

        public static void Init(Config config)
        {
            cfg = config;
            clips.Clear();

            if (!Directory.Exists(Folder))
            {
                Directory.CreateDirectory(Folder);
                Log.Warn("bodytaker: создал папку под звуки: " + Folder + " (ogg, 48000hz, mono)");
                return;
            }

            foreach (string file in Directory.GetFiles(Folder, "*.ogg"))
            {
                string key = Path.GetFileName(file);
                try
                {
                    clips[key] = Decode(file);
                }
                catch (Exception e)
                {
                    Log.Warn("rustplayer: не смог прочитать " + key + " - " + e.Message);
                }
            }

            Log.Info("rustplayer: загружено клипов: " + clips.Count);
        }

        public static void Shutdown()
        {
            cfg = null;
            clips.Clear();
        }

        private static float[] Decode(string path)
        {
            using (VorbisReader vorbis = new VorbisReader(path))
            {
                if (vorbis.SampleRate != 48000 || vorbis.Channels != 1)
                    Log.Warn("rustplayer: " + Path.GetFileName(path) + " не 48000hz mono, звук может быть кривым");

                List<float> pcm = new List<float>();
                float[] buf = new float[4800];
                int got;
                while ((got = vorbis.ReadSamples(buf, 0, buf.Length)) > 0)
                {
                    for (int i = 0; i < got; i++)
                        pcm.Add(buf[i]);
                }

                return pcm.ToArray();
            }
        }

        public static void Play(SoundEntry snd, Vector3 pos)
        {
            if (snd == null || string.IsNullOrWhiteSpace(snd.File) || snd.File == "soundname.ogg")
                return;

            if (!clips.TryGetValue(snd.File, out float[] pcm))
            {
                Log.Debug("rustplayer: нет клипа " + snd.File);
                return;
            }

            Timing.RunCoroutine(Playback(pcm, snd, pos));
        }

        public static void PlayOn(SoundEntry snd, Player target)
        {
            if (target != null)
                Play(snd, target.Position);
        }

        private static IEnumerator<float> Playback(float[] pcm, SoundEntry snd, Vector3 pos)
        {
            byte id = nextId++;
            if (nextId < 200)
                nextId = 200;

            Speaker toy = Speaker.Create(pos, Vector3.zero, Vector3.one, true);
            toy.ControllerId = id;
            toy.Volume = Mathf.Clamp01(snd.Volume);
            toy.IsSpatial = snd.Spatial;
            toy.MinDistance = 1f;
            toy.MaxDistance = snd.Range;

            OpusEncoder encoder = new OpusEncoder(OpusApplicationType.Voip);
            float[] frame = new float[480];
            byte[] wire = new byte[512];
            float speed = snd.Speed <= 0f ? 1f : snd.Speed;
            double cursor = 0;
            float budget = 0f;

            while (cursor < pcm.Length)
            {
                yield return Timing.WaitForOneFrame;
                budget += Time.deltaTime;

                while (budget >= 0.01f && cursor < pcm.Length)
                {
                    budget -= 0.01f;

                    for (int i = 0; i < 480; i++)
                    {
                        int at = (int)cursor;
                        frame[i] = at < pcm.Length ? pcm[at] * snd.Volume : 0f;
                        cursor += speed;
                    }

                    int written = encoder.Encode(frame, wire, 480);
                    AudioMessage msg = new AudioMessage(id, wire, written);

                    foreach (ReferenceHub hub in ReferenceHub.AllHubs)
                    {
                        if (hub.connectionToClient != null && !hub.isLocalPlayer)
                            hub.connectionToClient.Send(msg);
                    }
                }
            }

            encoder.Dispose();
            toy.Destroy();
        }
    }
}