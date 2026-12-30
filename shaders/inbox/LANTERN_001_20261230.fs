/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Batch 19 Hero: Floating Japanese paper lantern (chochin) 3D array with mirror water reflections and warm-to-cyber-pink glow (v3 compliant).",
  "ISFVSN": "2.0",
  "CATEGORIES": ["LANTERN", "NEO_JAPAN", "LAYER4"],
  "INPUTS": [
    {
      "NAME": "uFloatSpeed",
      "LABEL": "Float Speed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.1,
      "MAX": 3.0
    },
    {
      "NAME": "uLanternDensity",
      "LABEL": "Lantern Density",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.4,
      "MAX": 1.8
    },
    {
      "NAME": "uWarmth",
      "LABEL": "Warmth Blend",
      "TYPE": "float",
      "DEFAULT": 0.65,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioMid",
      "LABEL": "Audio Mid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/


const float PI = 3.14159265359;


float hash21(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}


mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}


// Single paper lantern (chochin) SDF with subtle vertical ribs
float sdLantern(vec3 p, float ribFreq) {
  vec3 q = p;
  q.y *= 0.82;
  float body = length(q) - 0.32;
  float ribs = sin(p.y * ribFreq) * 0.012;
  return body + ribs;
}


void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;


  // Horizon slightly below center for mirror water reflection
  float horizonY = -0.06;
  bool isWater = (uv.y < horizonY);
  vec2 reflUv = uv;
  float waveAmp = 0.0;


  if (isWater) {
    float depth = horizonY - uv.y;
    waveAmp = exp(-depth * 3.5) * 0.018;
    float wave = sin(uv.x * 22.0 + TIME * 2.4) * sin(1.0 / (depth + 0.08) * 1.4 - TIME * 3.2);
    reflUv.y = horizonY + depth * 1.02 + wave * waveAmp;
    reflUv.x += wave * waveAmp * 1.6;
  }


  vec3 warmCol = vec3(1.45, 0.58, 0.16);
  vec3 cyberPink = vec3(1.35, 0.18, 0.72);
  vec3 lanternTint = mix(cyberPink, warmCol, uWarmth);
  vec3 nightSky = mix(vec3(0.05, 0.03, 0.11), vec3(0.16, 0.05, 0.12), 1.0 - smoothstep(0.0, 0.85, abs(reflUv.y - horizonY)));
  vec3 cyanAccent = vec3(0.08, 0.65, 0.95);


  vec3 col = nightSky;
  float travelZ = TIME * (0.9 * uFloatSpeed);


  // Layered 3D-projected lantern array filling full 16:9 width
  for (int layer = 0; layer < 4; layer++) {
    float lf = float(layer);
    float depthScale = 0.85 + lf * 0.55;
    float layerAlpha = exp(-lf * 0.35);


    vec2 gridUv = reflUv * (3.2 * depthScale * uLanternDensity);
    gridUv.x += sin(TIME * 0.25 + lf * 1.7) * 0.45;
    gridUv.y -= travelZ * 0.35 + lf * 1.13;


    vec2 cellId = floor(gridUv);
    vec2 cellLocal = fract(gridUv) - 0.5;


    float rnd = hash21(cellId + lf * 31.7);
    float sway = sin(TIME * (1.2 + rnd) * uFloatSpeed + rnd * 6.2831) * 0.12;
    vec2 offset = vec2(sway, (rnd - 0.5) * 0.24);
    vec2 p2 = cellLocal - offset;


    // Lantern oval body & ribs
    vec2 bodyP = vec2(p2.x * 1.15, p2.y * 0.85);
    float d = length(bodyP);
    float coreMask = (1.0 - smoothstep(0.12, 0.23, d));
    float ribMod = 0.82 + 0.18 * sin(p2.y * 42.0);
    float capMask = (1.0 - smoothstep(0.08, 0.12, abs(p2.x))) * (1.0 - smoothstep(0.21, 0.26, abs(p2.y)));


    float flicker = 0.8 + 0.2 * sin(TIME * (3.5 + rnd * 3.0) + rnd * 12.0) + uAudioMid * 0.55;
    vec3 thisTint = mix(lanternTint, cyanAccent, smoothstep(0.72, 0.95, rnd) * 0.45);
    float halo = exp(-d * 6.2) * (0.55 + uAudioMid * 0.45);


    vec3 lanternLight = thisTint * (coreMask * ribMod * 1.35 + halo * 0.85) * flicker;
    lanternLight *= (1.0 - capMask * 0.65);


    col += lanternLight * layerAlpha * 0.72;
  }


  // Horizon shimmer band across full 16:9 width
  float horizonGlow = exp(-abs(uv.y - horizonY) * 8.5) * (0.65 + uAudioMid * 0.45);
  col += mix(cyanAccent, lanternTint, uWarmth) * horizonGlow * 0.45;


  if (isWater) {
    float waterDepth = horizonY - uv.y;
    col *= mix(0.88, 0.58, smoothstep(0.0, 0.55, waterDepth));
    col += mix(lanternTint, cyanAccent, 0.35) * exp(-waterDepth * 6.0) * 0.18;
  }


  // Exponential tone mapping (k = 1.28), no Reinhard
  col = 1.0 - exp(-col * 1.28);


  gl_FragColor = vec4(col, 1.0);
}