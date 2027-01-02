/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "NEONMECHA_002: Hex Armor Blast Door with interlocking beveled titanium hex plating breathing apart to expose blazing molten-orange reactor energy seams underneath, crisp industrial bevels, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["NEONMECHA", "MECHA", "CYBER", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Cycle Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uScale", "LABEL": "Armor Scale", "TYPE": "float", "DEFAULT": 4.2, "MIN": 2.4, "MAX": 7.5 },
    { "NAME": "uGlowGain", "LABEL": "Seam Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

float hexDist(vec2 p) {
  p = abs(p);
  return max(dot(p, normalize(vec2(1.0, 1.7320508))), p.x);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (uScale - uAudioBass * 0.45);
  vec2 r = vec2(1.0, 1.7320508);
  vec2 h = r * 0.5;
  vec2 a = mod(p, r) - h;
  vec2 b = mod(p - h, r) - h;
  vec2 ia = floor(p / r);
  vec2 ib = floor((p - h) / r);
  bool useA = dot(a, a) < dot(b, b);
  vec2 gv = useA ? a : b;
  vec2 id = useA ? ia * 2.0 : ib * 2.0 + vec2(1.0);

  float hVal = hash21(id);
  float openWave = 0.5 + 0.5 * sin(t * 2.2 - length(id) * 0.55 + hVal * 3.14);
  float gap = 0.035 + 0.075 * openWave + uAudioBass * 0.055;
  float hd = hexDist(gv);
  float plate = 1.0 - smoothstep(0.5 - gap - px * uScale, 0.5 - gap + px * uScale, hd);
  float bevel = smoothstep(0.46 - gap, 0.5 - gap, hd) * plate;

  vec3 orange = vec3(1.66, 0.58, 0.10);
  vec3 gold = vec3(1.62, 1.24, 0.28);
  vec3 titanium = vec3(0.08, 0.10, 0.13);
  float hiBoost = 1.0 + uAudioHigh * 0.88;

  // Exposed molten reactor seams underneath armor plates
  vec3 seam = mix(orange, gold, openWave) * (1.15 + 0.55 * sin(t * 6.0 + id.x * 2.0)) * hiBoost;
  vec3 armor = titanium * (0.65 + 0.55 * hVal) + vec3(0.45, 0.52, 0.62) * bevel * 1.15 * hiBoost;
  // Subtle micro dot bolt in each hex plate center
  float bolt = 1.0 - smoothstep(0.035, 0.06, length(gv));
  armor += orange * bolt * openWave * 0.75 * hiBoost;

  vec3 col = mix(seam, armor, plate);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
