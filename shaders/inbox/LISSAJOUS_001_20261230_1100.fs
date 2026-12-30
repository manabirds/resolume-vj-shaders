/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A sleek luminous figure-eight Lissajous filament traces a floating virtual drum in pure black space, trailing delicately tiered multi-phase phosphor echoes behind its razor-bright leading nib.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 },
    { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float sdSeg(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  return length(pa - ba * h);
}

vec2 lissajous(float theta, float delta) {
  return vec2(sin(uFreqA * theta + delta) * 0.42, sin(uFreqB * theta) * 0.42);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
  float aMid = shapeAudio(uAudioMid);
  
  vec3 col = vec3(0.0);
  const int SEGMENTS = 48;
  
  for (int pass = 0; pass < 3; pass++) {
    float fPass = float(pass);
    float delta = t * 0.5 - fPass * 0.08;
    float minD = 10.0;
    
    vec2 prev = lissajous(0.0, delta);
    for (int i = 1; i <= SEGMENTS; i++) {
      float th = float(i) * (6.2831853 / float(SEGMENTS));
      vec2 cur = lissajous(th, delta);
      minD = min(minD, sdSeg(uv, prev, cur));
      prev = cur;
    }
    
    float glowThick = uGlow * (1.0 + aMid * 0.8);
    float core = smoothstep(0.003, 0.0, minD) * (1.0 - fPass * 0.3);
    float aura = (glowThick / (minD + 0.003)) * (1.0 - fPass * 0.25);
    
    vec3 passCol = mix(vec3(0.1, 0.9, 1.0), vec3(0.2, 1.0, 0.5), fPass * 0.4);
    col += (vec3(1.0) * core * 1.5 + passCol * aura);
  }
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
