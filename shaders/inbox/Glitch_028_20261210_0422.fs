/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic Full-screen RGB Chromatic Split Cyber Data-Streams",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0 },
    { "NAME": "sliceDisplacement", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "chromaticAberration", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.0, "MAX": 0.25 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "neonColor1", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "neonColor2", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.6, 1.0] }
  ]
}*/

#define PI 3.14159265359

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float hash(float n) { return fract(sin(n) * 43758.5453123); }

float streamPattern(vec2 uv, float t) {
  uv.x *= streamDensity;
  float id = floor(uv.x);
  float rnd = hash(id * 123.456);
  float scrollSpeed = (0.5 + rnd * 1.5) * (mod(id, 2.0) == 0.0 ? 1.0 : -1.2);
  
  float y = uv.y + t * scrollSpeed;
  float pattern = sin(y * (10.0 + rnd * 20.0)) * cos(y * 5.0);
  pattern = smoothstep(0.4, 0.9, pattern);
  
  float lineGlow = exp(-abs(fract(uv.x) - 0.5) * (8.0 + rnd * 8.0));
  return pattern * lineGlow;
}

void main() {
  vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * speed * 0.8 + phase * 6.28318;
  
  // Audio Reactivity & Beat Sync
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.5;
  float audioPulse = audioBass * 0.6 + audioVolume * 0.4 + beat;
  
  // Horizontal Glitch / Slice Displacement
  float sliceId = floor((st.y + TIME * 0.2) * 15.0);
  float sliceRnd = hash(sliceId * 91.17);
  if (sliceRnd > 0.6) {
    st.x += (hash(sliceId + floor(TIME * 8.0)) - 0.5) * sliceDisplacement * (0.3 + audioPulse);
  }
  
  // RGB Chromatic Split Calculation
  float splitOffset = chromaticAberration * (1.0 + audioPulse * 0.8);
  
  float patternR = streamPattern(st + vec2(splitOffset, 0.0), t);
  float patternG = streamPattern(st, t * 1.02);
  float patternB = streamPattern(st - vec2(splitOffset, 0.0), t * 0.98);
  
  // Base Dynamic Color Interpolation
  vec3 col1 = neonColor1.rgb;
  vec3 col2 = neonColor2.rgb;
  vec3 baseColor = mix(col1, col2, 0.5 + 0.5 * sin(st.y * 3.0 + t));
  
  // Combine RGB Channels for Chromatic Split Visuals
  vec3 finalColor = vec3(0.0);
  finalColor.r = patternR * (baseColor.r + 0.5);
  finalColor.g = patternG * (baseColor.g + 0.5);
  finalColor.b = patternB * (baseColor.b + 0.5);
  
  // Cyber Grid Lines (Depth Background)
  float grid = smoothstep(0.02, 0.0, abs(fract(st.y * 20.0) - 0.5));
  finalColor += grid * col1 * 0.15 * (1.0 - length(st));
  
  // Hue Shift Application
  if (hueShift > 0.001) {
    vec3 hsv = vec3(hueShift, 0.8, 1.0);
    finalColor *= hsv2rgb(hsv + vec3(st.x * 0.2, 0.0, 0.0));
  }
  
  // Brightness Boosting & Soft Compression
  finalColor *= glowIntensity * (1.2 + audioPulse * 0.5);
  finalColor = finalColor / (1.0 + finalColor * 0.2); // Tone mapping for vivid contrast
  
  // Dark Negative Space Background enforcement
  finalColor = max(finalColor - vec3(0.03), vec3(0.0));
  
  gl_FragColor = vec4(finalColor, 1.0);
}