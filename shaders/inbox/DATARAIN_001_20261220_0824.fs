/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Procedural Digital Data Rain",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uColumns", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 96.0 },
    { "NAME": "uTailLength", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define PI 3.14159265359

float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv.y = -uv.y;

  float colIndex = floor(uv.x * uColumns);
  float colRand = hash11(colIndex);
  vec3 col = vec3(0.0);

  if (colRand < uDensity) {
    float colSpeed = (0.7 + 0.6 * hash11(colIndex + 37.1)) * uSpeed;
    float t = mod(TIME * colSpeed + colRand * 8.0, 8.0) * (2.0 * PI / 8.0);
    float streamY = uv.y + (t / (2.0 * PI)) * 3.0;
    
    float drop = fract(streamY * 0.5 + colRand);
    float tail = smoothstep(uTailLength, 0.0, drop);
    float head = smoothstep(0.04, 0.0, drop);
    
    float dotGrid = sin(uv.y * 120.0 + colIndex);
    float cellMask = step(0.0, dotGrid);
    
    float audioFlash = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5) * 1.5;
    float brightness = (tail * 0.6 + head * 1.8) * cellMask * (1.0 + audioFlash);
    
    vec3 baseCol = hsv2rgb(vec3(fract(0.48 + hueShift), 0.85, 1.0));
    col = mix(baseCol * tail, vec3(1.0, 1.0, 1.0), head) * brightness;
  }

  col *= smoothstep(0.02, 0.08, max(col.r, max(col.g, col.b)));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
