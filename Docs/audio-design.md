# Sound and game-feel pass

## References
- Kenney Casino Audio: https://kenney.nl/assets/casino-audio (CC0, included source license)
- Kenney Interface Sounds: https://kenney.nl/assets/interface-sounds (CC0, included source license)
- Kenney Music Jingles: https://kenney.nl/assets/music-jingles (CC0, included source license)
- Martin Jonasson and Petri Purho, Juice It or Lose It, GDC: https://www.gdcvault.com/play/1016789/Juice-It-or-Lose

## Applied direction
Immediate click feedback; a mechanical pull and separate bottom latch; reel ticks tied to real symbol travel; a motor that changes level as reels stop; three rising reveal accents; brief cabinet/reel compression and settling; count-up ticks and a distinct coin-collection finish. No spoken voice and no reward cues for a loss. Fair outcomes and exact accounting are independent of this presentation.

The original simple sine-tone effects were replaced with processed recordings and musical stingers. `Tools/build_audio.py` reproduces the mixed WAVs from the included source OGGs. All third-party source licenses are retained under Assets/Sounds/Kenney. New cues peak below full scale. Master volume and mute apply to the complete mix; speaker loudness also depends on browser and device settings.

## Railway lounge chimes

The refreshed entry and win cues use pitched layers of the included CC0 glass recording to suggest a short station chime. The entry peaks at 0.6 and the win at 0.75. The existing reel, latch, tick and collection cues retain the mechanical feedback. Rebuild with `python Tools/build_audio.py`.
