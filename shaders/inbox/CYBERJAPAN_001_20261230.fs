/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Batch 19 Hero: Neo-Tokyo cyber Japan with perspective Asanoha geometric floor grid and sweeping vertical neon laser pillars (v3 compliant).",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CYBERJAPAN", "NEO_JAPAN", "LAYER4"],
  "INPUTS": [
    {
      "NAME": "uScrollSpeed",
      "LABEL": "Scroll Speed",
      "TYPE": "float",
      "DEFAULT": 1.3,
      "MIN": 0.1,
      "MAX": 4.0
    },
    {
      "NAME": "uLaserGain",
      "LABEL": "Laser Gain",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 2.5
    },
    {
      "NAME": "uGridScale",
      "LABEL": "Grid Scale",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.2
    },
    {
      "NAME": "uAudioBass",
      "LABEL": "Audio Bass",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/


float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}


// Geometric Asanoha (hemp leaf) star-grid line field
float asanohaGrid(vec2 p) {
  vec2 g = fract(p) - 0.5;
  vec2 a = abs(g);
  float dOrtho = min(0.5 - a.x, 0.5 - a.y);
  float dCross = min(a.x, a.y);
  float dDiag = min(abs(g.x - g.y), abs(g.x + g.y)) * 0.7071;
  float dDiamond = abs(a.x + a.y - 0.5) * 0.7071;
  float dMin = min(min(dOrtho, dCross), min(dDiag, dDiamond));
  return exp(-dMin * 32.0);
}


void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;


  vec3 neonCyan = vec3(0.10, 0.95, 1.35);
  vec3 neonMagenta = vec3(1.42, 0.16, 0.78);
  vec3 vermilionGold = vec3(1.45, 0.52, 0.14);


  float horizonY = 0.02;
  vec3 col = mix(vec3(0.05, 0.02, 0.12), vec3(0.16, 0.03, 0.18), 1.0 - smoothstep(0.0, 0.85, abs(uv.y - horizonY)));


  // Lower perspective Asanoha geometric floor grid
  if (uv.y < horizonY) {
    float z = 0.45 / max(horizonY - uv.y, 0.008);
    vec2 floorP = vec2(uv.x * z, z - TIME * (2.6 * uScrollSpeed + uAudioBass * 0.8));
    floorP *= (0.85 * uGridScale);


    float lines = asanohaGrid(floorP);
    float distFade = exp(-z * 0.09);
    vec3 gridCol = mix(neonCyan, neonMagenta, 0.5 + 0.5 * sin(floorP.y * 0.35 - TIME * 1.5));
    col += gridCol * lines * distFade * (1.25 + uAudioBass * 0.75);
  } else {
    // Upper cyber sky: vertical neon laser pillars spanning full 16:9 width
    for (int i = 0; i < 6; i++) {
      float fi = float(i);
      float xPos = (fi - 2.5) * 0.58 + sin(TIME * 0.3 + fi * 1.9) * 0.12;
      float rnd = hash11(fi + 11.7);
      float width = 0.04 + rnd * 0.05;
      float dCol = abs(uv.x - xPos);
      float beam = exp(-dCol / max(width, 0.015));


      float scan = 0.65 + 0.35 * sin(uv.y * (18.0 + fi * 4.0) - TIME * (3.5 + rnd * 3.0));
      vec3 pillarCol = mix(neonMagenta, neonCyan, smoothstep(0.25, 0.75, rnd));
      if (fi == 2.0 || fi == 3.0) {
        pillarCol = mix(pillarCol, vermilionGold, 0.55);
      }
      col += pillarCol * beam * scan * 0.42 * uLaserGain * (0.85 + uAudioBass * 0.55);
    }
  }


  // Horizon cyber pulse line across full 16:9 edges
  float hGlow = exp(-abs(uv.y - horizonY) * 14.0) * (0.9 + uAudioBass * 0.85) * uLaserGain;
  col += mix(vermilionGold, neonMagenta, 0.45) * hGlow * 0.75;


  // Crisp subtle scanlines for neo-tokyo atmosphere
  float scanline = 0.9 + 0.1 * sin(gl_FragCoord.y * 1.4);
  col *= scanline;


  col = 1.0 - exp(-col * 1.28);


  gl_FragColor = vec4(col, 1.0);
}