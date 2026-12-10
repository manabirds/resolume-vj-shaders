/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic RGB split glitch waves and fast-scrolling cyber data streams",
  "CREDIT": "VJ Shader Expert",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 30.0, "MIN": 10.0, "MAX": 60.0 },
    { "NAME": "scanlines", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonColor1", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.8, 1.0] },
    { "NAME": "neonColor2", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.6, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

float hash21(vec2 p) {
  vec3 p3 = fract(vec3(p.xyx) * 0.1031);
  p3 += dot(p3, p3.yzx + 33.33);
  return fract((p3.x + p3.y) * p3.z);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float pattern(vec2 p, float t) {
  vec2 grid = floor(vec2(p.x * streamDensity, p.y * (streamDensity * 0.5)));
  float n = hash21(grid);
  float stream = fract(grid.y * 0.1 - t * 4.0 + n);
  float charBlock = step(0.65, hash21(grid + floor(stream * 8.0)));
  return charBlock * smoothstep(0.0, 0.3, stream);
}

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float t = cycle * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + 0.5 * audioBass);
  
  float sliceY = floor(uv.y * 24.0);
  float sliceTrigger = step(0.75, sin(sliceY * 13.0 + t * 5.0));
  float glitchOffset = (hash11(sliceY + floor(t * 3.0)) - 0.5) * glitchIntensity * 0.2 * sliceTrigger;
  glitchOffset += sin(uv.y * 10.0 + t * 4.0) * 0.02 * (glitchIntensity + beat);
  
  vec2 uvGlitch = uv + vec2(glitchOffset, 0.0);
  float split = rgbSplit * (1.0 + beat * 1.5);
  
  float r = pattern(uvGlitch + vec2(split, 0.0), t);
  float g = pattern(uvGlitch, t);
  float b = pattern(uvGlitch - vec2(split, 0.0), t);
  
  vec3 col = r * neonColor2.rgb + g * neonColor1.rgb + b * vec3(0.2, 0.4, 1.0);
  
  float bgGradient = (1.0 - uv.y) * 0.25 + 0.05;
  col += vec3(bgGradient * 0.2, bgGradient * 0.3, bgGradient * 0.5);
  
  float scanline = sin(gl_FragCoord.y * 1.5) * 0.5 + 0.5;
  col *= 1.0 - scanline * scanlines * 0.4;
  
  vec3 hsv = vec3(fract(hueShift), 1.0, 1.0);
  col = mix(col, hsv2rgb(hsv) * length(col), hueShift > 0.01 ? 0.4 : 0.0);
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
