/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Precision geometric optical iris shutter with DMX-style perimeter pixel chase, multi-layer bloom, and center logo safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.2 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uBlades", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uOpenAmount", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.35, "MAX": 0.90 },
    { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float bladeCellHash(float id) {
  return fract(sin(id * 127.1 + 19.3) * 43758.5453123);
}

vec2 rotIris(vec2 p, float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c) * p;
}

float irisBladeLine(vec2 p, float openR, float bladeTilt) {
  vec2 rp = rotIris(p, bladeTilt);
  float edge = abs(rp.x - openR);
  float span = smoothstep(openR * 2.2, openR * 0.65, abs(rp.y));
  return edge + (1.0 - span) * 0.4;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float kick = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
  float mid = pow(clamp(max(audioMed, uAudioMid), 0.0, 1.0), 2.2);
  float high = pow(clamp(max(audioHigh, uAudioHigh), 0.0, 1.0), 2.2);

  float t = (TIME * 0.78539816339 + phase * 6.28318530718) * max(uSpeed, 0.0);
  vec2 p = uv * uScale;
  float r = length(p);
  float ang = atan(p.y, p.x);

  float blades = floor(clamp(uBlades, 4.0, 16.0) + 0.5);
  float sector = 6.28318530718 / blades;
  float openR = max(uOpenAmount, 0.35) + 0.045 * sin(t * 2.0) + 0.075 * kick;
  float bladeTilt = 0.42 + 0.16 * sin(t + mid * 1.4);

  float rotAng = ang + t * 0.35;
  float baseIdx = floor(rotAng / sector);
  float minBladeDist = 10.0;

  const int NEIGHBORS = 3;
  for (int i = -1; i <= 1; i++) {
    float idx = baseIdx + float(i);
    float sectorAng = (idx + 0.5) * sector;
    vec2 localP = rotIris(p, -(sectorAng - t * 0.35));
    float d = irisBladeLine(localP, openR, bladeTilt);
    minBladeDist = min(minBladeDist, d);
  }

  float fwB = max(fwidth(minBladeDist), 1e-4);
  float bladeCore = smoothstep(0.011 + fwB * 1.4, 0.0, minBladeDist);
  float bladeHalo = exp(-minBladeDist * 28.0);

  float tickCount = floor(clamp(uTickDensity, 8.0, 64.0) + 0.5);
  float tickStep = 6.28318530718 / tickCount;
  float cellId = floor(mod(ang + 3.14159265, 6.28318530718) / tickStep);
  float cellFract = abs(mod(ang + 3.14159265, tickStep) - 0.5 * tickStep);
  float cHash = bladeCellHash(cellId);

  float railR = openR + 0.18;
  float outerR = openR + 0.27;
  float tickBand = smoothstep(0.035, 0.0, abs(r - railR)) * smoothstep(tickStep * 0.18, 0.0, cellFract);
  float outerRing = smoothstep(0.012 + max(fwidth(r), 1e-4), 0.0, abs(r - outerR));

  float chaseWave = pow(max(0.0, sin(cellId * 0.52 - t * 4.0 + cHash * 2.4)), 6.0);
  float dmxChase = smoothstep(0.025, 0.0, abs(r - (openR + 0.225))) * smoothstep(tickStep * 0.38, 0.0, cellFract) * (0.2 + 1.1 * chaseWave + 0.8 * kick);

  float safeMask = smoothstep(openR - 0.015, openR + 0.02, r);
  vec3 iceBlue = vec3(0.22, 0.84, 1.00);
  vec3 sapphire = vec3(0.12, 0.32, 0.92);
  vec3 coolWhite = vec3(0.92, 0.98, 1.00);

  vec3 col = mix(sapphire, iceBlue, bladeCore) * (bladeCore * 1.1 + bladeHalo * 0.65);
  col += coolWhite * bladeCore * (0.4 + 0.6 * kick);
  col += mix(iceBlue, coolWhite, chaseWave) * (dmxChase * 1.2 + tickBand * (0.45 + 0.65 * high) + outerRing * 0.6);
  col *= safeMask * (0.7 + 0.65 * uGlow);

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  alpha = mix(1.0, alpha, clamp(uAlphaMode, 0.0, 1.0));
  gl_FragColor = vec4(col, alpha);
}
