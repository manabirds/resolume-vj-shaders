/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sheer anisotropic curtains of northern light ripple gracefully across the full sky canopy, glowing with vertical geomagnetic striations that shift fluidly in atmospheric altitude.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash21(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float vNoise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x),
             mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}

vec3 auroraSpectrum(float alt) {
  vec3 emerald = vec3(0.05, 0.95, 0.45);
  vec3 cyan = vec3(0.08, 0.85, 0.95);
  vec3 violet = vec3(0.65, 0.15, 0.95);
  return mix(emerald, mix(cyan, violet, alt), alt);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float midAudio = shapeAudio(uAudioMid);

  vec3 col = vec3(0.0);
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float tOffset = loopT + fi * 1.57;
    float xCoord = uv.x * uScale + fi * 1.8;

    float baseLine = -0.3 + fi * 0.15 + sin(xCoord * 0.8 + tOffset) * uHeight;
    baseLine += vNoise(vec2(xCoord * 1.2, tOffset * 0.5)) * 0.2;

    float rayDist = uv.y - baseLine;
    if (rayDist > 0.0) {
      float striation = vNoise(vec2(xCoord * 8.0, uv.y * 0.5 - tOffset * 1.2));
      float decay = exp(-rayDist * (2.8 - fi * 0.3));
      float alt = clamp(rayDist * 1.6, 0.0, 1.0);

      vec3 curtainCol = auroraSpectrum(alt + hueShift);
      float brightness = decay * (0.6 + striation * 0.6) * (1.0 + midAudio * 1.5);
      col += curtainCol * brightness * uIntensity * 0.45;
    }
  }

  col = col / (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
