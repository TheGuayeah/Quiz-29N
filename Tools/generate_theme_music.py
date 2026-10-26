"""Renders the Quiz 29N theme music as 16-bit stereo WAV files. Pure Python (no numpy); the output is
deterministic (fixed random seed), so regenerating gives the same files.

The motif asks the game's question ("¿De quién es la propuesta?") over C - F - G, hangs on D over G
(unresolved), then answers and lands on C with the same C6-E6-G6 arpeggio as UiSound.Hit.

Usage: python3 Tools/generate_theme_music.py [out_dir] [name filter...]
Default out_dir: Assets/_Project/Resources/Audio/Music, where MusicPlayer loads them.

- sintonia_principal: full theme, plays once when the app opens.
- sintonia_corta: stinger when a game starts.
- sintonia_resultados: fanfare on the Clásico, Por tema and Hipocresía summaries.
- sintonia_menu_bucle: seamless loop under the menus, quieter than the rest.
"""
import math
import os
import random
import struct
import sys
import wave

SR = 44100
TAU = 2 * math.pi
rng = random.Random(29)

NOTE_INDEX = {'C': 0, 'D': 2, 'E': 4, 'F': 5, 'G': 7, 'A': 9, 'B': 11}


def hz(name):
    """'C5', 'F#4', 'Bb3' -> frequency in Hz (A4 = 440)."""
    letter, rest = name[0], name[1:]
    semis = NOTE_INDEX[letter]
    while rest and rest[0] in '#b':
        semis += 1 if rest[0] == '#' else -1
        rest = rest[1:]
    midi = 12 * (int(rest) + 1) + semis
    return 440.0 * 2 ** ((midi - 69) / 12)


CHORDS = {
    'C': ['C4', 'E4', 'G4'],
    'Am': ['A3', 'C4', 'E4'],
    'F': ['A3', 'C4', 'F4'],
    'G': ['B3', 'D4', 'G4'],
    'Gsus': ['C4', 'D4', 'G4'],
}
ROOTS = {'C': 'C2', 'Am': 'A1', 'F': 'F2', 'G': 'G2', 'Gsus': 'G2'}


# ---------------------------------------------------------------- envelopes and filters

def adsr(n, a, d, s, r, held):
    """Per-sample gain. held = seconds before release starts."""
    out = [0.0] * n
    a_n, d_n, h_n, r_n = int(a * SR) or 1, int(d * SR) or 1, int(held * SR), int(r * SR) or 1
    rel_from = None
    for i in range(n):
        if i < h_n:
            if i < a_n:
                g = i / a_n
            elif i < a_n + d_n:
                g = 1 - (1 - s) * (i - a_n) / d_n
            else:
                g = s
            rel_from = g
        else:
            k = i - h_n
            g = (rel_from or 0) * max(0.0, 1 - k / r_n)
        out[i] = g
    return out


def highpass(x, a=0.9):
    y, prev_x, prev_y = [0.0] * len(x), 0.0, 0.0
    for i, v in enumerate(x):
        prev_y = a * (prev_y + v - prev_x)
        prev_x = v
        y[i] = prev_y
    return y


def lowpass(x, a):
    y, s = [0.0] * len(x), 0.0
    for i, v in enumerate(x):
        s += a * (v - s)
        y[i] = s
    return y


def noise(n):
    return [rng.uniform(-1, 1) for _ in range(n)]


# ---------------------------------------------------------------- instruments (mono float lists)

def lead(freq, dur, detune_cents=0.0, harmonics=10, bright=1.2, swell=True):
    """Brass-like saw: band-limited harmonics, a filter-like brightness swell on the attack, delayed vibrato."""
    f0 = freq * 2 ** (detune_cents / 1200)
    rel = 0.12
    n = int((dur + rel) * SR)
    env = adsr(n, 0.012, 0.12, 0.72, rel, dur)
    h_max = max(1, min(harmonics, int(SR / 2 / f0) - 1))
    amps = [1 / h ** bright for h in range(1, h_max + 1)]
    out, phase = [0.0] * n, 0.0
    for i in range(n):
        t = i / SR
        vib = 1 + 0.004 * min(1.0, max(0.0, (t - 0.18) / 0.2)) * math.sin(TAU * 5.5 * t)
        phase += TAU * f0 * vib / SR
        # Brightness opens in 50 ms, then settles: upper harmonics fade by bt^(h-1), like a closing filter.
        bt = (0.4 + 0.5 * min(1.0, t / 0.05) - 0.22 * min(1.0, max(0.0, (t - 0.05) / 0.3))) if swell else 0.6
        s, w = 0.0, 1.0
        for h, a in enumerate(amps, 1):
            s += a * w * math.sin(h * phase)
            w *= bt
        out[i] = s * env[i] * 0.55
    return out


def tom(freq=98.0, length=0.9):
    """Timpani-like boom for the final hit."""
    n = int(length * SR)
    out, phase = [0.0] * n, 0.0
    for i in range(n):
        t = i / SR
        phase += TAU * freq * (1 + 0.25 * math.exp(-t / 0.04)) / SR
        out[i] = (math.sin(phase) + 0.3 * math.sin(1.5 * phase)) * math.exp(-t / 0.35)
    for i in range(min(n, 200)):
        out[i] += rng.uniform(-0.25, 0.25) * (1 - i / 200)
    return out


def bell(freq, length=1.6):
    partials = [(1.0, 1.0, 1.1), (2.0, 0.35, 0.55), (2.76, 0.22, 0.35), (5.4, 0.08, 0.15)]
    n = int(length * SR)
    out = [0.0] * n
    for ratio, amp, decay in partials:
        f = freq * ratio
        if f > SR / 2:
            continue
        for i in range(n):
            t = i / SR
            out[i] += amp * math.sin(TAU * f * t) * math.exp(-t / decay)
    for i in range(min(n, 88)):  # 2 ms attack
        out[i] *= i / 88
    return out


def mallet(freq, length=0.9):
    """Marimba-like pluck."""
    partials = [(1.0, 1.0, 0.32), (4.0, 0.22, 0.07), (9.9, 0.05, 0.025)]
    n = int(length * SR)
    out = [0.0] * n
    for ratio, amp, decay in partials:
        f = freq * ratio
        if f > SR / 2:
            continue
        for i in range(n):
            t = i / SR
            out[i] += amp * math.sin(TAU * f * t) * math.exp(-t / decay)
    for i in range(min(n, 66)):
        out[i] *= i / 66
    return out


def bass(freq, dur):
    rel = 0.06
    n = int((dur + rel) * SR)
    env = adsr(n, 0.004, 0.22, 0.55, rel, dur)
    out = [0.0] * n
    for i in range(n):
        p = TAU * freq * i / SR
        out[i] = (math.sin(p) + 0.32 * math.sin(2 * p) + 0.12 * math.sin(3 * p)) * env[i]
    return out


def pad(freqs, dur, attack=0.35, rel=0.6):
    n = int((dur + rel) * SR)
    env = adsr(n, attack, 0.3, 0.85, rel, dur)
    out = [0.0] * n
    voices = []
    for f in freqs:
        for cents in (-7, 7):
            voices.append(f * 2 ** (cents / 1200))
    scale = 1 / len(voices)
    for f in voices:
        phase0 = rng.random() * TAU
        for i in range(n):
            # Triangle via arcsin(sin): soft and hollow.
            out[i] += (2 / math.pi) * math.asin(math.sin(phase0 + TAU * f * i / SR)) * scale
    return [v * e for v, e in zip(out, env)]


def stab(freqs, length=0.32):
    n = int(length * SR)
    out = [0.0] * n
    scale = 1 / len(freqs)
    for f in freqs:
        h_max = max(1, min(7, int(SR / 2 / f) - 1))
        for i in range(n):
            t = i / SR
            p = TAU * f * t
            s = 0.0
            for h in range(1, h_max + 1):
                s += math.sin(h * p) / h
            out[i] += s * scale * math.exp(-t / 0.09)
    for i in range(min(n, 44)):
        out[i] *= i / 44
    return out


def kick(length=0.42):
    n = int(length * SR)
    out, phase = [0.0] * n, 0.0
    for i in range(n):
        t = i / SR
        phase += TAU * (46 + 115 * math.exp(-t / 0.035)) / SR
        out[i] = math.sin(phase) * math.exp(-t / 0.22)
    for i in range(min(n, 120)):
        out[i] += rng.uniform(-0.3, 0.3) * (1 - i / 120)
    return out


def snare(length=0.28):
    n = int(length * SR)
    nz = highpass(noise(n), 0.75)
    return [0.75 * nz[i] * math.exp(-i / SR / 0.1) + 0.45 * math.sin(TAU * 188 * i / SR) * math.exp(-i / SR / 0.05)
            for i in range(n)]


def clap(length=0.3):
    n = int(length * SR)
    nz = lowpass(highpass(noise(n), 0.82), 0.5)
    out = [0.0] * n
    for i in range(n):
        t = i / SR
        g = 0.0
        for k in range(3):  # three quick bursts, then the tail
            dt = t - k * 0.011
            if 0 <= dt < 0.011:
                g = max(g, math.exp(-dt / 0.004))
        g = max(g, math.exp(-max(0.0, t - 0.022) / 0.09) if t >= 0.022 else 0.0)
        out[i] = nz[i] * g
    return out


def hat(open_=False):
    length = 0.32 if open_ else 0.07
    n = int(length * SR)
    nz = highpass(highpass(noise(n), 0.6), 0.6)
    decay = 0.12 if open_ else 0.018
    return [nz[i] * math.exp(-i / SR / decay) for i in range(n)]


def crash(length=2.2):
    n = int(length * SR)
    nz = highpass(highpass(noise(n), 0.7), 0.7)
    return [nz[i] * math.exp(-i / SR / 0.7) for i in range(n)]


def riser(length):
    """Filtered noise that opens up and grows, plus a faint upward sweep."""
    n = int(length * SR)
    nz = noise(n)
    out, s, phase = [0.0] * n, 0.0, 0.0
    for i in range(n):
        p = i / n
        a = 0.02 + 0.5 * p * p
        s += a * (nz[i] - s)
        phase += TAU * (220 + 660 * p * p) / SR
        out[i] = (s * 0.9 + 0.08 * math.sin(phase)) * p * p
    return out


# ---------------------------------------------------------------- mixing

class Mix:
    def __init__(self, seconds):
        n = int(seconds * SR) + 1
        self.n = n
        self.L, self.R = [0.0] * n, [0.0] * n
        self.sL, self.sR = [0.0] * n, [0.0] * n
        # Bass and pad go to a bus that ducks under every kick, so the low end stays clean.
        self.dL, self.dR = [0.0] * n, [0.0] * n
        self.kicks = []

    def add_kick(self, start, gain):
        self.kicks.append(start)
        self.add(start, kick(), gain)

    def duck_gain(self, depth=0.5, release=0.09):
        g = [1.0] * self.n
        attack = int(0.004 * SR)
        for start in self.kicks:
            i0 = int(round(start * SR))
            for k in range(int(0.4 * SR)):
                i = i0 + k
                if i >= self.n:
                    break
                d = depth * (k / attack if k < attack else math.exp(-(k - attack) / SR / release))
                g[i] = min(g[i], 1 - d)
        return g

    def add(self, start, samples, gain=1.0, pan=0.0, send=0.0, duck=False):
        i0 = int(round(start * SR))
        gl = gain * math.cos((pan + 1) * math.pi / 4) * math.sqrt(2)
        gr = gain * math.sin((pan + 1) * math.pi / 4) * math.sqrt(2)
        L, R, sL, sR, n = (self.dL, self.dR, self.sL, self.sR, self.n) if duck else \
            (self.L, self.R, self.sL, self.sR, self.n)
        for k, v in enumerate(samples):
            i = i0 + k
            if i >= n:
                break
            if i < 0:
                continue
            L[i] += v * gl
            R[i] += v * gr
            if send:
                sL[i] += v * gl * send
                sR[i] += v * gr * send

    def render(self, wet=0.28, fade_out=0.08, loop_len=None, peak_db=-1.0):
        # High-pass the send (~200 Hz) so the reverb does not muddy the bass.
        wl = reverb(highpass(self.sL, 0.97), 0)
        wr = reverb(highpass(self.sR, 0.97), 23)
        g = self.duck_gain()
        L = [a + d * k + wet * b for a, d, k, b in zip(self.L, self.dL, g, wl)]
        R = [a + d * k + wet * b for a, d, k, b in zip(self.R, self.dR, g, wr)]
        if loop_len is not None:
            # Fold everything past the loop point back onto the start so the loop is seamless.
            m = int(round(loop_len * SR))
            for i in range(m, len(L)):
                L[i - m] += L[i]
                R[i - m] += R[i]
            L, R = L[:m], R[:m]
        peak = max(max(abs(v) for v in L), max(abs(v) for v in R)) or 1.0
        drive = 1.25
        norm = math.tanh(drive)
        L = [math.tanh(drive * v / peak) / norm for v in L]
        R = [math.tanh(drive * v / peak) / norm for v in R]
        if loop_len is None:
            # Drop the trailing silence: cut where the tail falls below -60 dB, then a short fade.
            floor = 10 ** (-60 / 20)
            last = max(i for i in range(len(L)) if abs(L[i]) > floor or abs(R[i]) > floor)
            L, R = L[:last + 1], R[:last + 1]
            fi = int(0.004 * SR)
            for i in range(fi):
                L[i] *= i / fi
                R[i] *= i / fi
            fo = int(fade_out * SR)
            for k in range(fo):
                g = 1 - k / fo
                L[-fo + k] *= g
                R[-fo + k] *= g
        target = 10 ** (peak_db / 20)
        peak = max(max(abs(v) for v in L), max(abs(v) for v in R)) or 1.0
        return [v * target / peak for v in L], [v * target / peak for v in R]


def reverb(x, offset):
    """Small Schroeder reverb: 4 damped combs in parallel, 2 allpasses in series."""
    n = len(x)
    out = [0.0] * n
    for ms in (29.7, 37.1, 41.1, 43.7):
        d = int(ms / 1000 * SR) + offset
        buf, damp, fb = [0.0] * n, 0.0, 0.82
        for i in range(n):
            y = buf[i - d] if i >= d else 0.0
            damp += 0.35 * (y - damp)
            buf[i] = x[i] + fb * damp
            out[i] += y
    for ms in (5.0, 1.7):
        d = int(ms / 1000 * SR) + offset // 3
        buf, y_out = [0.0] * n, [0.0] * n
        g = 0.7
        for i in range(n):
            delayed = buf[i - d] if i >= d else 0.0
            buf[i] = out[i] + g * delayed
            y_out[i] = delayed - g * buf[i]
        out = y_out
    return [v * 0.25 for v in out]


def write_wav(path, L, R):
    with wave.open(path, 'wb') as w:
        w.setnchannels(2)
        w.setsampwidth(2)
        w.setframerate(SR)
        frames = bytearray()
        for a, b in zip(L, R):
            frames += struct.pack('<hh', int(max(-1, min(1, a)) * 32767), int(max(-1, min(1, b)) * 32767))
        w.writeframes(bytes(frames))


# ---------------------------------------------------------------- the motif

# (beat, note, length in beats). Question: hangs on D over G. Answer: lands on C.
QUESTION = [(-0.5, 'G4', .5), (0, 'C5', .5), (.5, 'E5', .5), (1, 'G5', 1), (2, 'F5', .5), (2.5, 'E5', .5),
            (3, 'D5', 2.5)]
ANSWER = [(-0.5, 'G4', .5), (0, 'C5', .5), (.5, 'E5', .5), (1, 'G5', 1), (2, 'A5', .5), (2.5, 'G5', .5),
          (3, 'E5', .5), (3.5, 'D5', .5), (4, 'C5', 2.5)]
HIT_ARPEGGIO = ['C6', 'E6', 'G6', 'C7']


LETTERS = 'CDEFGAB'

# Harmony of the motif, relative to the question's first downbeat: question over 2 bars, answer over 2 more.
MOTIF_CHORDS = [(0, 'C'), (2, 'F'), (3, 'G'), (4, 'Gsus'), (6, 'G'), (8, 'C'), (10, 'F'), (11, 'G')]


def shift(events, offset):
    """Moves notes (beat, note, length) or chord changes (beat, chord) by offset beats."""
    return [(e[0] + offset,) + tuple(e[1:]) for e in events]


def diatonic(note, steps):
    """Moves a natural note by scale steps in C major: diatonic('E5', -2) == 'C5'."""
    i = LETTERS.index(note[0]) + steps
    return LETTERS[i % 7] + str(int(note[1:]) + i // 7)


def harmony_below(notes):
    """A third below every note but the pickup and the last one, for the fuller answer."""
    return [(b, diatonic(n, -2), d) for b, n, d in notes[1:-1]]


def play_lead(mix, beat, notes, gain=0.5, octave_bell=0.16):
    for b, n, d in notes:
        f = hz(n)
        mix.add(beat(b), lead(f, beat(d) * 0.95, -5), gain, -0.25, 0.35)
        mix.add(beat(b), lead(f, beat(d) * 0.95, 5), gain, 0.25, 0.35)
        if octave_bell:
            mix.add(beat(b), bell(f * 2, 1.0), octave_bell, 0.1, 0.4)


def play_chords(mix, beat, changes, end, pad_gain=0.22, stabs=True, bass_pattern='eighths', bass_gain=0.5):
    """changes: [(beat, chord)], each held until the next change or end."""
    bounds = changes + [(end, None)]
    for (b0, ch), (b1, _) in zip(bounds, bounds[1:]):
        freqs = [hz(n) for n in CHORDS[ch]]
        mix.add(beat(b0), pad(freqs, beat(b1 - b0)), pad_gain, 0.0, 0.5, duck=True)
        if stabs:
            mix.add(beat(b0), stab([f * 2 for f in freqs]), 0.22, 0.15, 0.3)
        root = hz(ROOTS[ch])
        if bass_pattern == 'eighths':
            k = 0
            b = b0
            while b < b1 - 1e-6:
                f = root * (2 if k % 2 else 1)
                mix.add(beat(b), bass(f, beat(0.42)), bass_gain, duck=True)
                b += 0.5
                k += 1
        elif bass_pattern == 'pulse':
            b = b0
            while b < b1 - 1e-6:
                mix.add(beat(b), bass(root, beat(0.9)), bass_gain, duck=True)
                if b + 1.5 < b1:
                    mix.add(beat(b + 1.5), bass(root, beat(0.4)), bass_gain * 0.8, duck=True)
                b += 4 if b1 - b >= 4 else (b1 - b)


def final_hit(mix, beat, b, chord='C', lead_note=None, hold=2.5):
    freqs = [hz(n) for n in CHORDS[chord]]
    mix.add_kick(beat(b), 0.8)
    mix.add(beat(b), crash(), 0.22, 0.2, 0.3)
    mix.add(beat(b), stab([f * 2 for f in freqs] + [f for f in freqs]), 0.35, 0.0, 0.4)
    mix.add(beat(b), pad(freqs + [f * 2 for f in freqs], beat(hold), attack=0.02, rel=1.2), 0.3, 0.0, 0.6)
    mix.add(beat(b), bass(hz(ROOTS[chord]), beat(hold)), 0.45)
    # Timpani "da-DUM": fifth below, then the root.
    mix.add(beat(b - 0.5), tom(hz('G2')), 0.3, -0.1, 0.3)
    mix.add(beat(b), tom(hz('C3')), 0.45, 0.0, 0.35)
    for k, n in enumerate(HIT_ARPEGGIO):
        mix.add(beat(b + 0.25 * k), bell(hz(n), 1.8), 0.22, -0.3 + 0.2 * k, 0.5)
    if lead_note:
        play_lead(mix, beat, [(b, lead_note, hold)], 0.5, 0.0)


def drums_groove(mix, beat, start, end, fill_at=None, clap_hits=True, kick_gain=0.72, hat_gain=0.2):
    b = start
    while b < end - 1e-6:
        mix.add_kick(beat(b), kick_gain)
        if clap_hits and int(round(b)) % 2 == 1:
            mix.add(beat(b), clap(), 0.42, 0.05, 0.25)
        mix.add(beat(b + 0.5), hat(open_=(fill_at is not None and abs(b + 1 - fill_at) < 1e-6)), hat_gain, 0.35)
        b += 1
    if fill_at is not None:
        for k in range(4):
            mix.add(beat(fill_at - 1 + 0.25 * k), snare(), 0.25 + 0.1 * k, -0.1, 0.2)


def snare_roll(mix, beat, start, length, step=0.25, g0=0.08, g1=0.5):
    count = int(round(length / step))
    for k in range(count):
        mix.add(beat(start + k * step), snare(), g0 + (g1 - g0) * k / max(1, count - 1), -0.1, 0.25)


# ---------------------------------------------------------------- pieces

def theme_main(bpm=128):
    """Full theme, ~10 s: intro, question (2 bars), answer (2 bars), final hit."""
    spb = 60 / bpm
    beat = lambda b: b * spb
    mix = Mix(beat(25))
    # Intro bar: sparkle, riser, snare roll.
    mix.add(0, bell(hz('G5'), 1.5), 0.18, -0.2, 0.6)
    mix.add(beat(0.5), bell(hz('C6'), 1.5), 0.14, 0.2, 0.6)
    mix.add(0, riser(beat(4)), 0.32, 0.0, 0.2)
    snare_roll(mix, beat, 2, 2)
    # Question: bars 1-2 (beats 4-12). Answer: bars 3-4 (beats 12-16), hit on 16.
    play_lead(mix, beat, shift(QUESTION, 4))
    play_lead(mix, beat, shift(ANSWER, 12))
    # The answer sounds fuller than the question: a softer second voice a third below.
    for b, n, d in shift(harmony_below(ANSWER), 12):
        mix.add(beat(b), lead(hz(n), beat(d) * 0.95, 0, harmonics=6), 0.28, 0.4, 0.35)
    play_chords(mix, beat, shift(MOTIF_CHORDS, 4), 16, bass_gain=0.38)
    # Accents after the hanging question, with a rising "¿?" on bells.
    for b in (10, 10.5):
        mix.add(beat(b), stab([hz(n) * 2 for n in CHORDS['G']]), 0.3, -0.15, 0.3)
    mix.add(beat(10), bell(hz('B5'), 1.0), 0.16, -0.3, 0.5)
    mix.add(beat(10.5), bell(hz('D6'), 1.2), 0.18, 0.3, 0.5)
    mix.add(beat(4), crash(), 0.14, -0.2, 0.3)
    drums_groove(mix, beat, 4, 16, fill_at=12)
    final_hit(mix, beat, 16, 'C', hold=3)
    return mix.render()


def theme_short(bpm=128):
    """Stinger, ~3 s: for the logo or app launch."""
    spb = 60 / bpm
    beat = lambda b: b * spb
    mix = Mix(beat(9))
    snare_roll(mix, beat, 0, 1.5, step=0.125, g0=0.05, g1=0.35)
    play_lead(mix, beat, [(0, 'C5', .5), (.5, 'E5', .5), (1, 'G5', .5)], 0.45)
    final_hit(mix, beat, 1.5, 'C', lead_note='C6', hold=2.5)
    return mix.render()


def theme_results(bpm=120):
    """Results fanfare, ~4 s: the answer's cadence (A G E D, over F and G) on a roll, then the hit on C.
    Neutral: it plays whatever the score."""
    spb = 60 / bpm
    beat = lambda b: b * spb
    mix = Mix(beat(10))
    snare_roll(mix, beat, 0, 2, step=0.125, g0=0.05, g1=0.45)
    cadence = [(0, 'A5', .5), (.5, 'G5', .5), (1, 'E5', .5), (1.5, 'D5', .5)]
    play_lead(mix, beat, cadence, 0.42)
    for b, n, d in cadence:
        mix.add(beat(b), mallet(hz(n)), 0.3, -0.3, 0.4)
    mix.add(0, pad([hz(n) for n in CHORDS['F']], beat(1), attack=0.15), 0.22, 0, 0.5)
    mix.add(beat(1), pad([hz(n) for n in CHORDS['G']], beat(1), attack=0.1), 0.22, 0, 0.5)
    final_hit(mix, beat, 2, 'C', lead_note='C6', hold=3)
    play_lead(mix, beat, [(2, 'E5', 3)], 0.3, 0.0)
    return mix.render()


def menu_loop(bpm=112):
    """Seamless 8-bar loop for the home screen, ~17 s. Softer: mallets, pad, light drums.
    Bars 1-4 carry the motif on bells over its own harmony; bars 5-8 are an interlude (C Am F G)
    that ends with a small fill back into the motif."""
    spb = 60 / bpm
    beat = lambda b: b * spb
    changes = MOTIF_CHORDS + [(12, 'C'), (16, 'C'), (20, 'Am'), (24, 'F'), (28, 'G')]
    total = 32
    mix = Mix(beat(total + 8))
    play_chords(mix, beat, changes, total, pad_gain=0.2, stabs=False, bass_pattern='pulse', bass_gain=0.32)

    def chord_at(b):
        return [ch for start, ch in changes if start <= b + 1e-6][-1]

    motif_pattern = [0, 1, 2, 3, 2, 1, 2, 3]
    interlude_pattern = [3, 2, 1, 2, 0, 1, 2, 1]
    for k in range(total * 2):
        b = 0.5 * k
        tones = [hz(n) * 2 for n in CHORDS[chord_at(b)]]
        tones.append(tones[0] * 2)
        idx = (motif_pattern if b < 16 else interlude_pattern)[k % 8]
        mix.add(beat(b), mallet(tones[idx], 0.6), 0.2 + (0.06 if k % 2 == 0 else 0), -0.35 + 0.1 * (k % 8), 0.35)
    for b in range(total):
        if b % 2 == 0:
            mix.add_kick(beat(b), 0.4)
        else:
            mix.add(beat(b), clap(), 0.18, 0.1, 0.3)
        mix.add(beat(b + 0.5), hat(open_=(b == total - 1)), 0.12, 0.4)
        if b != total - 1:
            mix.add(beat(b + 0.75), hat(), 0.07, 0.4)
    # Fill on the last beat, leading back to the top of the loop.
    for k in range(4):
        mix.add(beat(total - 1 + 0.25 * k), snare(), 0.07 + 0.05 * k, -0.1, 0.25)
    # Motif on bells, quiet: question from beat 0 (pickup dropped: the loop starts on the downbeat),
    # answer from beat 8 with its pickup.
    for b, n, d in QUESTION[1:] + shift(ANSWER, 8):
        mix.add(beat(b), bell(hz(n), 1.4), 0.17, 0.15, 0.5)
    # Quieter than the jingles: it sits under the menu, not over it.
    return mix.render(loop_len=beat(total), peak_db=-6.0)


# File names are what MusicPlayer loads from Resources/Audio/Music.
PIECES = [
    ('sintonia_principal.wav', theme_main),
    ('sintonia_corta.wav', theme_short),
    ('sintonia_resultados.wav', theme_results),
    ('sintonia_menu_bucle.wav', menu_loop),
]

DEFAULT_OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', '_Project', 'Resources', 'Audio',
                           'Music')

if __name__ == '__main__':
    out_dir = os.path.normpath(sys.argv[1] if len(sys.argv) > 1 else DEFAULT_OUT)
    os.makedirs(out_dir, exist_ok=True)
    only = sys.argv[2:]
    for name, fn in PIECES:
        if only and not any(o in name for o in only):
            continue
        L, R = fn()
        write_wav(os.path.join(out_dir, name), L, R)
        print(f'{name}: {len(L) / SR:.2f} s')
