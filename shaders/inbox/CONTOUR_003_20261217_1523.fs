/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Topographic Elevation Contour Lines for Layer 3 LED Overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uLevels", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), u.x),
             mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

float fbm(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  mat2 rot = mat2(0.8, 0.6, -0.6, 0.8);
  for (int i = 0; i < 4; i++) {
    v += a * noise(p);
    p = rot * p * 2.0;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv.y /= (1.0 - uv.y * uTilt);

  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float tLoop = loopProgress * 6.2831853;
  vec2 tCircle = vec2(cos(tLoop), sin(tLoop));

  vec2 st = uv * uScale + tCircle * 0.7;
  float h = fbm(st);
  h += 0.25 * fbm(st * 2.0 - tCircle.yx);

  float audioBoost = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);
  h += audioBoost * 0.15 * sin(length(uv) * 12.0 - tLoop * 2.0);

  float v = h * uLevels;
  float distToLine = abs(fract(v) - 0.5) / max(fwidth(v), 0.0001);
  float lineIntensity = clamp(1.0 - distToLine * 0.8, 0.0, 1.0);

  vec3 colLow = vec3(0.05, 0.8, 0.95);
  vec3 colHigh = vec3(1.0, 0.78, 0.25);
  vec3 col = mix(colLow, colHigh, smoothstep(0.3, 0.8, h));
  col *= (lineIntensity * 1.4 + exp(-distToLine * 0.2) * 0.3);

  col += vec3(1.0, 0.9, 0.6) * pow(clamp(h, 0.0, 1.0), 3.0) * audioBoost * 2.0;

  if (hueShift > 0.001) {
    float a = hueShift * 6.2831853;
    mat2 hrot = mat2(cos(a), -sin(a), sin(a), cos(a));
    col.rg = hrot * col.rg;
    col = abs(col);
  }

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
