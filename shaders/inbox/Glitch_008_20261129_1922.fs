/*{
  "DESCRIPTION": "Controlled digital glitch streams and grid blocks with CRT scanlines and chromatic aberration.",
  "CREDIT": "VJ Shader Specialist",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "blockDensity", "TYPE": "float", "DEFAULT": 14.0, "MIN": 4.0, "MAX": 30.0 },
    { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "scanlineIntensity", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "chromaticAberration", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "audioPulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float hash21(vec2 p) {
  p = fract(p * vec2(234.34, 435.345));
  p += dot(p, p + 34.23);
  return fract(p.x * p.y);
}

float generatePattern(vec2 uv, float t, float shift) {
  uv.x += shift;
  vec2 grid = floor(uv * blockDensity);
  vec2 subUV = fract(uv * blockDensity) - 0.5;
  
  float rnd = hash21(grid + floor(t * 4.0));
  float noiseVal = hash21(grid);
  
  float pulse = audioPulse * 0.35;
  
  float box = max(abs(subUV.x), abs(subUV.y));
  float border = smoothstep(0.48, 0.40, box);
  
  float lineStream = sin(grid.y * 0.5 + t * 3.5 + rnd * 6.28) * 0.5 + 0.5;
  float activeBlock = step(0.35 - pulse, rnd) * lineStream;
  
  return border * activeBlock * (0.4 + 0.6 * noiseVal);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * speed;
  
  float band = floor(uv.y * (blockDensity * 0.5));
  float glitchNoise = hash21(vec2(band, floor(t * 6.0)));
  float shift = step(1.0 - glitchAmount * 0.5, glitchNoise) * (glitchNoise - 0.5) * 0.15;
  
  float ca = chromaticAberration * 0.02 * (1.0 + audioPulse * 0.5);
  float r = generatePattern(uv, t, shift + ca);
  float g = generatePattern(uv, t, shift);
  float b = generatePattern(uv, t, shift - ca);
  
  vec3 col = vec3(r, g, b);
  
  vec3 baseHue = hsv2rgb(vec3(hueShift + uv.y * 0.2 + t * 0.03, 0.85, 1.0));
  col *= baseHue * (1.2 + audioPulse * 0.6);
  
  float scanline = sin(gl_FragCoord.y * 1.5) * 0.5 + 0.5;
  col = mix(col, col * scanline, scanlineIntensity);
  
  vec2 normUV = gl_FragCoord.xy / RENDERSIZE.xy;
  float vig = 16.0 * normUV.x * normUV.y * (1.0 - normUV.x) * (1.0 - normUV.y);
  col *= clamp(pow(vig, 0.25), 0.2, 1.0);
  
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  gl_FragColor = vec4(col, clamp(luma * 1.6, 0.0, 1.0));
}