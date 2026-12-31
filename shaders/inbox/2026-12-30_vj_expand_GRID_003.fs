/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Hero Expansion: 3D Audio-Reactive Terrain Wave Grid with glowing sunset wireframe horizon and dual perspective symmetry (v3 compliant).",
  "ISFVSN": "2.0",
  "CATEGORIES": ["GRID", "CYBERPUNK", "TUNNEL", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Scroll Speed", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uWaveAmp", "LABEL": "Wave Height", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.05, "MAX": 0.9 },
    { "NAME": "uGlowGain", "LABEL": "Grid Glow", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/


void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;


  vec3 col = vec3(0.02, 0.008, 0.042);
  vec3 magenta = vec3(1.50, 0.14, 0.68);
  vec3 cyan = vec3(0.08, 0.95, 1.52);
  vec3 gold = vec3(1.45, 0.82, 0.16);


  float yAbs = abs(uv.y);
  if (yAbs > 0.008) {
    float z = 0.58 / yAbs;
    float x = uv.x * z;
    float wave = sin(x * 0.65 + t * 1.4) * cos(z * 0.45 - t * 2.1) * (uWaveAmp + uAudioBass * 0.25);
    vec2 gUv = vec2(x * 1.15, z * 0.95 + t * 3.8 + wave * 2.2);
    vec2 f = abs(fract(gUv) - 0.5);


    float line = exp(-min(f.x, f.y) * 26.0);
    float fade = exp(-z * 0.12);
    vec3 gCol = uv.y < 0.0 ? mix(cyan, magenta, 0.5 + 0.5 * sin(z * 0.2 + t)) : mix(magenta, gold, 0.35 + 0.35 * sin(x * 0.25));
    col += gCol * line * fade * (0.95 + uAudioBass * 0.65) * uGlowGain;
  }


  // Blazing horizon bar & synthwave halo
  float hGlow = exp(-abs(uv.y) * 22.0);
  col += mix(magenta, gold, 0.48) * hGlow * (0.9 + uAudioBass * 0.7) * uGlowGain;


  float r = length(uv);
  float ring = exp(-abs(r - 0.32 - uAudioBass * 0.04) * 32.0);
  col += gold * ring * 0.62 * uGlowGain;
  col += magenta * exp(-r * 3.4) * 0.42;


  col = 1.0 - exp(-col * 1.28);
  gl_FragColor = vec4(col, 1.0);
}
