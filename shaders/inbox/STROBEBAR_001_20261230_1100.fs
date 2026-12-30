/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Precision-machined symmetric trusses hold crisp rows of individually addressed blinder lens cells that ignite in razor-sharp architectural chase patterns and decay instantaneously into total blackness.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uBarAngle", "TYPE": "float", "DEFAULT": 0.35, "MIN": -0.8, "MAX": 0.8 },
    { "NAME": "uDotDensity", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "uStrobeDuty", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.05, "MAX": 0.45 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float sdSegment(vec2 p, vec2 a, vec2 b, out float proj) {
  vec2 pa = p - a, ba = b - a;
  proj = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  return length(pa - ba * proj);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
  float aLow = shapeAudio(uAudioLow);
  float aHigh = shapeAudio(uAudioHigh);
  
  vec2 p = vec2(abs(uv.x), uv.y);
  vec3 col = vec3(0.0);
  const int NUM_BARS = 8;
  
  for (int i = 0; i < NUM_BARS; i++) {
    float fi = float(i);
    float yBase = -0.42 + fi * 0.12 * uScale;
    vec2 a = vec2(0.08, yBase);
    vec2 b = vec2(0.85 * uScale, yBase + 0.77 * uScale * sin(uBarAngle));
    
    float h;
    float d = sdSegment(p, a, b, h);
    
    float cellId = floor(h * uDotDensity);
    float cellCoord = fract(h * uDotDensity) - 0.5;
    float cellHash = fract(sin(cellId * 127.1 + fi * 311.7) * 43758.5453);
    
    float chase = fract(t * 1.5 - fi * 0.25 - cellId * 0.08);
    float gate = step(1.0 - uStrobeDuty, chase) * (0.8 + aHigh * 1.5);
    gate += aLow * step(0.8, fract(cellHash + t * 0.5)) * 1.2;
    
    float dCell = length(vec2(cellCoord * (1.0 / uDotDensity), d));
    float core = smoothstep(0.007, 0.001, dCell) * gate;
    float glow = exp(-dCell * 55.0) * gate * uGlow;
    
    vec3 lightCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.4, 0.1, 1.0), fi / float(NUM_BARS));
    col += (vec3(1.0) * core * 2.2 + lightCol * glow * 1.4);
  }
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
