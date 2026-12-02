/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic RGB chromatic split cyber data-streams with slice displacement.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "splitAmount", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "sliceDistort", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }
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
  float sliceId = floor(uv.y * 20.0);
  float sliceShift = (random(vec2(sliceId, 1.1)) - 0.5) * sliceDistort;
  uv.x += step(0.5, random(vec2(sliceId, floor(t * 8.0)))) * sliceShift;
  
  vec2 grid = vec2(streamDensity, 40.0);
  vec2 st = uv * grid;
  vec2 id = floor(st);
  
  float speedOffset = random(id.xx) * 2.0 + 1.0;
  float yPos = st.y + t * 15.0 * speedOffset;
  float cellId = floor(yPos);
  
  float n = random(vec2(id.x, cellId));
  float block = step(0.6, n);
  
  float wave = sin(uv.y * 6.0 + t * 4.0 + id.x) * 0.5 + 0.5;
  float beam = smoothstep(0.02, 0.0, abs(fract(st.x) - 0.5));
  
  return block * beam * (wave + 0.3);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * speed;
  
  vec2 offset = vec2(splitAmount * (sin(t * 3.0 + uv.y * 10.0)), 0.0);
  
  float r = dataPattern(uv + offset, t);
  float g = dataPattern(uv, t);
  float b = dataPattern(uv - offset, t);
  
  vec3 baseColor = vec3(r, g, b);
  
  vec3 hsv = vec3(fract(0.5 + hueShift + uv.y * 0.2), 0.8, 1.0);
  vec3 accent = hsv2rgb(hsv);
  
  vec3 finalColor = baseColor * accent * glowIntensity * 1.5;
  
  float bgGrid = smoothstep(0.02, 0.0, abs(fract(uv.y * 10.0) - 0.5)) * 0.05;
  finalColor += vec3(0.0, bgGrid * 0.5, bgGrid);
  
  finalColor = finalColor / (1.0 + finalColor * 0.2);
  
  gl_FragColor = vec4(finalColor, 1.0);
}