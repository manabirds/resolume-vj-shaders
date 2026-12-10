/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-saturation dynamic domain-warped neon plasma vortex and aurora flow",
  "CREDIT": "VJ Shader Expert",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "warpScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "plasmaColor1", "TYPE": "color", "DEFAULT": [0.05, 0.9, 0.8, 1.0] },
    { "NAME": "plasmaColor2", "TYPE": "color", "DEFAULT": [0.85, 0.0, 0.9, 1.0] },
    { "NAME": "plasmaColor3", "TYPE": "color", "DEFAULT": [1.0, 0.6, 0.0, 1.0] },
    { "NAME": "swirlPower", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float t = cycle * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.1 + 0.4 * audioBass);
  
  vec2 tCircle1 = vec2(cos(t), sin(t));
  vec2 tCircle2 = vec2(sin(t * 0.7), cos(t * 0.7));
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  uv += vec2(cos(a * swirlPower + t), sin(a * swirlPower - t)) * 0.15;
  
  vec2 q = vec2(0.0);
  q.x = sin(uv.x * warpScale + tCircle1.x) + cos(uv.y * warpScale + tCircle1.y);
  q.y = cos(uv.x * warpScale - tCircle2.y) + sin(uv.y * warpScale + tCircle2.x);
  
  vec2 rVec = vec2(0.0);
  rVec.x = sin(q.x * 2.0 + tCircle2.x + beat) + uv.y;
  rVec.y = cos(q.y * 2.0 + tCircle1.y) + uv.x;
  
  float f = sin(rVec.x * 3.0 + t) * cos(rVec.y * 3.0 - t);
  f = 0.5 + 0.5 * f;
  
  vec3 col = mix(plasmaColor1.rgb, plasmaColor2.rgb, clamp(f * 1.4, 0.0, 1.0));
  col = mix(col, plasmaColor3.rgb, clamp(length(q) * 0.35, 0.0, 1.0));
  
  col *= 0.6 + 0.4 * sin(r * 8.0 - t * 2.0);
  col += vec3(0.05, 0.1, 0.2) * (1.0 - smoothstep(0.0, 1.2, r));
  
  if (hueShift > 0.01) {
    col = hsv2rgb(vec3(fract(hueShift + f * 0.3), 0.9, length(col)));
  }
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
