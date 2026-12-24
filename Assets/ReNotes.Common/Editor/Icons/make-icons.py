"""ReNotes app icons, drawn the way the ReSekai ones are: the app's code in its colour on the apps' dark ground, a soft glow of the colour behind it, and a small
letter-spaced RENOTES under it (the family the app belongs to).
Writes, for every app, into this script's folder (FullBuild.SetIcons uses them):
  <Code>.png        rounded square with a thin outline in the colour: default, Windows and Android legacy/round icon
  <Code>-back.png   Android adaptive background: the ground and the glow, full bleed
  <Code>-front.png  Android adaptive foreground: the text alone, inside the 66/108 safe circle
Usage: python3 make-icons.py   (needs Pillow)
"""
import os
from PIL import Image, ImageDraw, ImageFilter, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
FONT = os.path.join(HERE, '..', '..', 'Resources', 'renotes', 'SpaceGrotesk-Bold.ttf')
# Code and colour as in ReNotesApp.All; ground and dim text as on the ReSekai icons.
APPS = [('SL', 0xFF5C8A)]
GROUND = (0x0B, 0x0D, 0x12)
DIM = (0xA7, 0xB0, 0xBF)
SIZE = 1024
S = 4  # drawn at 4x, then scaled down
W = SIZE * S
INSET = 0.04
RADIUS = 10 / 36  # the start page's mark: 10 px corners on 36 px


def rgb(h):
    return ((h >> 16) & 255, (h >> 8) & 255, h & 255)


def ground(accent):
    img = Image.new('RGBA', (W, W), GROUND + (255,))
    glow = Image.new('RGBA', (W, W), (0, 0, 0, 0))
    ImageDraw.Draw(glow).ellipse([W * 0.15, W * 0.05, W * 0.85, W * 0.75], fill=rgb(accent) + (70,))
    return Image.alpha_composite(img, glow.filter(ImageFilter.GaussianBlur(W * 0.12)))


def centred(d, s, size, cx, cy, fill, spacing=0.0):
    font = ImageFont.truetype(FONT, round(W * size))
    bb = d.textbbox((0, 0), s, font=font)
    widths = [d.textbbox((0, 0), ch, font=font)[2] for ch in s] if spacing else None
    if not spacing:
        d.text((cx - (bb[0] + bb[2]) / 2, cy - (bb[1] + bb[3]) / 2), s, font=font, fill=fill)
        return
    x = cx - (sum(widths) + spacing * W * (len(s) - 1)) / 2
    for ch, w in zip(s, widths):
        d.text((x, cy - (bb[1] + bb[3]) / 2), ch, font=font, fill=fill)
        x += w + spacing * W


def text(img, code, accent, scale=1.0):
    """The code and RENOTES around the centre; scale shrinks both towards it (Android's safe circle)."""
    d = ImageDraw.Draw(img)
    c = W / 2
    centred(d, code, 0.36 * scale, c, c + (0.46 - 0.5) * W * scale, rgb(accent) + (255,))
    centred(d, 'RENOTES', 0.07 * scale, c, c + (0.74 - 0.5) * W * scale, DIM + (255,), spacing=0.012 * scale)


def save(img, name):
    img.resize((SIZE, SIZE), Image.LANCZOS).save(os.path.join(HERE, name), optimize=True)


for code, accent in APPS:
    i = round(W * INSET)
    box = [i, i, W - i, W - i]
    radius = round(W * (1 - 2 * INSET) * RADIUS)
    mask = Image.new('L', (W, W), 0)
    ImageDraw.Draw(mask).rounded_rectangle(box, radius=radius, fill=255)
    icon = Image.new('RGBA', (W, W), (0, 0, 0, 0))
    icon.paste(ground(accent), (0, 0), mask)
    ImageDraw.Draw(icon).rounded_rectangle(box, radius=radius, outline=rgb(accent) + (90,), width=round(W * 0.012))
    text(icon, code, accent)
    save(icon, f'{code}.png')
    save(ground(accent), f'{code}-back.png')
    front = Image.new('RGBA', (W, W), (0, 0, 0, 0))
    text(front, code, accent, scale=0.66)
    save(front, f'{code}-front.png')
print('icons written to', HERE)
