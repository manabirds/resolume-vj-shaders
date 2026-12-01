/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic RGB chromatic split waves and cyber data-streams with slice displacement.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "waveFrequency", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "sliceDistort", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 25.0, "MIN": 5.0, "MAX": 50.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.4 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float random(vec2 st) {
  return fract(sin(dot(st.xy, vec2(12.9898, 78.233))) * 43758.5453123);
}

float dataPattern(vec2 uv, float t) {
  vec2 grid = floor(uv * vec2(streamDensity, streamDensity * 0.5));
  float rnd = random(grid);
  float stream = step(0.6, sin(uv.y * 10.0 + t * 5.0 + rnd * 6.28) * 0.5 + 0.5);
  float line = smoothstep(0.02, 0.0, abs(fract(uv.x * streamDensity) - 0.5) - 0.4);
  return stream * line * step(0.3, rnd);
}

float sceneChannel(vec2 uv, float t, float offset) {
  uv.x += offset;
  
  // Horizontal slice glitch displacement
  float sliceY = floor((uv.y + t * 0.1) * 15.0);
  float sliceRnd = random(vec2(sliceY, 1.3));
  if (sliceRnd > (1.0 - sliceDistort * 0.6)) {
    uv.x += (random(vec2(sliceY, 2.1)) - 0.5) * sliceDistort * 0.3;
  }
  
  // Dynamic sine waves
  float wave = sin(uv.y * waveFrequency + t * 3.0 + offset * 10.0) * 0.1;
  wave += cos(uv.y * waveFrequency * 2.5 - t * 2.0) * 0.05;
  uv.x += wave;
  
  // Data stream pattern
  float pattern = dataPattern(uv, t);
  
  // Bold bright wave lines
  float waveLine = 0.015 / abs(uv.x - 0.5 + wave);
  
  return clamp(pattern + waveLine * 0.6, 0.0, 2.0);
}

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  float t = TIME * speed;
  
  // Chromatic Aberration Split
  float r = sceneChannel(uv, t, chromaSplit);
  float g = sceneChannel(uv, t, 0.0);
  float b = sceneChannel(uv, t, -chromaSplit);
  
  vec3 col = vec3(r, g, b);
  
  // Color shifting & glow
  vec3 baseHsv = vec3(fract(hueShift + uv.y * 0.3 + t * 0.1), 0.85, 1.0);
  col *= hsv2rgb(baseHsv);
  col *= glowIntensity;
  
  // High contrast tone mapping & dark background enforcement
  col = pow(col, vec3(1.2));
  col = mix(vec3(0.0), col, smoothstep(0.02, 0.1, length(col)));
  col = clamp(col, 0.0, 1.0);
  
  gl_FragColor = vec4(col, 1.0);
}