import math
import random
import struct
import wave

RATE = 44100
DURATION = 0.07
N = int(RATE * DURATION)

random.seed(7)

samples = []
for i in range(N):
    t = i / RATE

    # Sharp noise transient (the "snap" of the type bar striking).
    attack = math.exp(-t / 0.004)
    noise = random.uniform(-1.0, 1.0) * attack * 0.9

    # Low wooden thump of the carriage.
    thump = math.sin(2 * math.pi * 130 * t) * math.exp(-t / 0.011) * 0.55
    thump += math.sin(2 * math.pi * 90 * t) * math.exp(-t / 0.014) * 0.30

    # Slight metallic ring.
    ring = (math.sin(2 * math.pi * 2500 * t) * math.exp(-t / 0.005) * 0.12
            + math.sin(2 * math.pi * 3700 * t) * math.exp(-t / 0.004) * 0.07)

    samples.append(noise + thump + ring)

peak = max(abs(s) for s in samples)
scale = 0.85 / peak
frames = b"".join(struct.pack("<h", int(max(-1.0, min(1.0, s * scale)) * 32767)) for s in samples)

with wave.open("Resources/typewriter.wav", "wb") as f:
    f.setnchannels(1)
    f.setsampwidth(2)
    f.setframerate(RATE)
    f.writeframes(frames)

print("wrote Resources/typewriter.wav")
