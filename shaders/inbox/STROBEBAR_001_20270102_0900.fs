/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Angled overhead truss rigs packed with segmented DMX stage blinder tubes fire sequential capacitor-decay strobe bursts across an open pitch-black stage.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uBarAngle", "TYPE": "float", "DEFAULT": 0.52, "MIN": 0.2, "MAX": 1.0 },
    { "NAME": "uDotDensity", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 30.0 },
    { "NAME": "uStrobeDuty", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.45 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float sdSegment(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv.x = abs(uv.x); // Mirror symmetry
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float treble = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);
  const int NUM_BARS = 8;
  for (int i = 0; i < NUM_BARS; i++) {
    float fi = float(i);
    float barIdx = fi / float(NUM_BARS);
    vec2 pA = vec2(0.18 + fi * 0.075 * uScale, -0.45 + fi * 0.08);
    vec2 dir = vec2(sin(uBarAngle), cos(uBarAngle));
    vec2 pB = pA + dir * 0.42 * uScale;

    float dist = sdSegment(uv, pA, pB);
    vec2 ba = pB - pA;
    float proj = clamp(dot(uv - pA, ba) / dot(ba, ba), 0.0, 1.0);

    // Quantize into DMX LED pixels
    float cellId = floor(proj * uDotDensity);
    float cellHash = fract(sin(cellId * 127.1 + fi * 311.7) * 43758.5453);
    float strobePhase = fract(t * 1.5 + cellHash + barIdx * 0.5);
    float strobe = step(1.0 - uStrobeDuty, strobePhase) * (1.0 + kick * 1.5);

    float core = exp(-dist * 110.0) * strobe;
    float halo = exp(-dist * 18.0) * uGlow * strobe;

    vec3 lightCol = mix(vec3(0.1, 0.6, 1.0), vec3(1.0, 0.95, 0.8), core * 0.8);
    lightCol = mix(lightCol, vec3(0.5, 0.2, 1.0), treble * 0.4);
    col += lightCol * (core * 2.2 + halo * 0.6);
  }

  col = col / (1.0 + col);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
