/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "SLIMEACID_001: Toxic Drip Curtain with glossy radioactive neon-lime viscous slime tendrils oozing downward over pitch-black steel grating, wet specular highlights, rising bubbles, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SLIMEACID", "HORROR", "ACID", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Drip Speed", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uVisc", "LABEL": "Drip Length", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.3, "MAX": 1.6 },
    { "NAME": "uGlowGain", "LABEL": "Toxic Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  // Dark steel background grate
  vec2 g = abs(fract(uv * 16.0) - 0.5);
  float grate = 1.0 - smoothstep(0.0, 0.08, min(g.x, g.y));
  vec3 col = vec3(0.014, 0.018, 0.014) + vec3(0.032, 0.045, 0.032) * grate;

  // Viscous dripping slime height curve from top edge
  float dWave = sin(uv.x * 9.0 + t * 0.7) * 0.14
              + sin(uv.x * 21.0 - t * 1.1) * 0.08
              + sin(uv.x * 38.0 + t * 0.4) * 0.04;
  float dripY = 0.24 + (dWave - 0.22 * pow(max(sin(uv.x * 6.0 - t * 0.5), 0.0), 3.0)) * uVisc - uAudioBass * 0.08;
  float inSlime = smoothstep(dripY - px * 3.0, dripY + px * 3.0, uv.y);

  // Wet glowing edge & internal toxic shimmer
  float edgeDist = max(uv.y - dripY, 0.0);
  float innerShade = 0.55 + 0.45 * sin(uv.x * 16.0 + uv.y * 8.0 + t * 1.8);
  vec3 slimeDark = vec3(0.08, 0.42, 0.04);
  vec3 toxicLime = vec3(0.58, 1.62, 0.14);
  vec3 specWhite = vec3(1.58, 1.65, 1.32);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  vec3 slimeCol = mix(slimeDark, toxicLime, innerShade * 0.68 + exp(-edgeDist * 14.0) * 0.55);
  slimeCol += specWhite * exp(-abs(edgeDist - 0.035) * 48.0) * 0.72 * hiBoost;
  col = mix(col, slimeCol, inSlime);

  // Falling slime droplets
  for (int i = 0; i < 8; i++) {
    float fi = float(i);
    float dx = (hash21(vec2(fi, 2.7)) - 0.5) * 1.45;
    float dy = 0.45 - fract(t * (0.35 + 0.22 * hash21(vec2(fi, 9.1))) + fi * 0.13) * 1.1;
    vec2 dp = (uv - vec2(dx, dy)) * vec2(1.4, 0.78);
    float dDrop = length(dp) - 0.026;
    col += toxicLime * smoothstep(0.01, -0.008, dDrop) * hiBoost;
  }

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
