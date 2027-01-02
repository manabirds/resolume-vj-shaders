/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Twin bilateral ILDA galvanometer laser wings snap across open black space in razor-sharp geometric loops punctuated by intensely overdriven white vertex dwell points.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.8 },
    { "NAME": "uDwell", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float layer3Alpha(vec3 col, float floorLow, float floorHigh) {
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  return smoothstep(floorLow, floorHigh, lum);
}

float shapedFft(float rawFft, float timeVal, float freqHz) {
  float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853);
  return clamp(max(rawFft, idleLfo), 0.0, 1.0);
}

float sdSegmentDwell(vec2 p, vec2 a, vec2 b, out float dwell) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  dwell = exp(-length(p - a) * 32.0) + exp(-length(p - b) * 32.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 p = vec2(abs(uv.x), uv.y);

  float tLoop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float bass = shapedFft(audioBass, TIME, 0.7) * uAudioGain;
  float med = shapedFft(audioMed, TIME, 1.4) * uAudioGain;
  float high = shapedFft(audioHigh, TIME, 2.8) * uAudioGain;

  vec3 col = vec3(0.0);
  vec3 cyan = vec3(0.05, 0.85, 1.0);
  vec3 magenta = vec3(1.0, 0.1, 0.85);

  const int SEGMENTS = 12;
  for (int i = 0; i < SEGMENTS; i++) {
    float fi = float(i);
    float a1 = tLoop + fi * 0.5236;
    float a2 = tLoop + (fi + 1.0) * 0.5236;
    float rad1 = (0.28 + 0.22 * sin(fi * 1.5 + tLoop * 2.0)) * uSpread;
    float rad2 = (0.28 + 0.22 * sin((fi + 1.0) * 1.5 + tLoop * 2.0)) * uSpread;
    
    vec2 p1 = vec2(0.18 + rad1 * abs(cos(a1)), sin(a1 * 1.5 + med * 0.5) * rad1 * 0.8);
    vec2 p2 = vec2(0.18 + rad2 * abs(cos(a2)), sin(a2 * 1.5 + med * 0.5) * rad2 * 0.8);

    float dwell;
    float d = sdSegmentDwell(p, p1, p2, dwell);
    float lineW = max(fwidth(d), 0.0016);
    float lineCore = exp(-pow(d / lineW, 1.6) * 1.2);
    float glow = exp(-d * 30.0) * uGlow * (0.8 + 0.6 * bass);

    vec3 segCol = mix(cyan, magenta, fract(fi * 0.35 + high * 0.4));
    col += segCol * (lineCore + glow) * (0.7 + 0.3 * sin(fi + tLoop));
    col += vec3(1.0, 0.95, 0.9) * dwell * uDwell * (1.0 + 1.5 * bass);
  }

  float centerMask = smoothstep(0.12, 0.25, length(uv));
  col *= centerMask;
  col = acesApprox(col);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  alpha *= layer3Alpha(col, 0.02, 0.08);

  gl_FragColor = vec4(col, alpha);
}
