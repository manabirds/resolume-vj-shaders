/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "LABEL": "Infinite Poly Portal",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Infinite polygonal mirror neon portal overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 },
    { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
vec2 rotate2D(vec2 p, float a) {
  float c = cos(a), s = sin(a);
  return vec2(c * p.x - s * p.y, s * p.x + c * p.y);
}

float sdRegularPolygon(vec2 p, float r, float n) {
  float an = 3.14159265 / n;
  float a = mod(atan(p.y, p.x) + an, 2.0 * an) - an;
  vec2 cp = length(p) * vec2(cos(a), sin(a));
  return cp.x - r * cos(an);
}

vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.55, 0.20, 0.85) + hueShift;
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beatPulse = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float loopT = mod(TIME * uSpeed, 8.0) / 8.0;
  vec3 col = vec3(0.0);

  for (int i = 0; i < 12; i++) {
    float fi = float(i) / 12.0;
    float phaseProg = fract(fi - loopT);
    float scale = exp(-phaseProg * 3.5);
    float rot = phaseProg * uTwist * 6.2831853 + TIME * 0.1;
    vec2 p = rotate2D(uv, rot) / (scale * (1.0 + beatPulse * 0.35));
    
    float d = abs(sdRegularPolygon(p, 0.75, floor(uSides + 0.5)));
    float glow = (uFrameWidth / (d + 0.002)) * smoothstep(0.0, 0.15, phaseProg);
    vec3 frameCol = palette(fi + phaseProg * 0.3);
    col += frameCol * glow * (1.0 + beatPulse * 0.8);
  }

  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
