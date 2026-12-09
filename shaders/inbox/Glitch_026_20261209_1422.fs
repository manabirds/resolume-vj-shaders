/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic RGB Chromatic Split Waves & Cyber Data Streams",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "waveScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "sliceAmount", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "color1", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "color2", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.5, 1.0] }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float hash(float n) {
  return fract(sin(n) * 43758.5453123);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  float n = i.x + i.y * 57.0;
  return mix(mix(hash(n + 0.0), hash(n + 1.0), f.x),
             mix(hash(n + 57.0), hash(n + 58.0), f.y), f.y);
}

float dataPattern(vec2 uv, float t) {
  float audioPulse = 1.0 + audioBass * 0.8;
  vec2 st = uv * waveScale;
  float slice = floor(st.y * 8.0);
  float sliceShift = (hash(slice + floor(t * 4.0)) - 0.5) * sliceAmount;
  st.x += t * 3.0 * speed + sliceShift;
  
  float n = noise(st);
  float line = smoothstep(0.4, 0.45, sin(st.y * 3.14159 + t * 2.0));
  float stream = pow(smoothstep(0.3, 0.8, n), 3.0);
  
  return (stream + line * 0.4) * audioPulse;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * speed;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
  
  vec2 offset = vec2(chromaSplit * (1.0 + audioHigh * 0.5 + beat * 0.3), 0.0);
  
  float r = dataPattern(uv + offset, t);
  float g = dataPattern(uv, t * 1.05);
  float b = dataPattern(uv - offset, t * 0.95);
  
  vec3 c1 = color1.rgb;
  vec3 c2 = color2.rgb;
  
  vec3 colR = mix(c1, vec3(1.0, 0.2, 0.2), 0.5) * r;
  vec3 colG = mix(c1, c2, 0.5) * g;
  vec3 colB = mix(c2, vec3(0.2, 0.4, 1.0), 0.5) * b;
  
  vec3 finalColor = colR + colG + colB;
  
  float centerGlow = 1.0 - length(uv * 0.8);
  finalColor += mix(c1, c2, sin(t) * 0.5 + 0.5) * pow(clamp(centerGlow, 0.0, 1.0), 2.0) * 0.3;
  
  finalColor *= glowIntensity;
  
  vec3 hsv = vec3(fract(hueShift + t * 0.05), 0.8, 1.0);
  finalColor = mix(finalColor, finalColor * hsv2rgb(hsv), 0.5);
  
  finalColor = vec3(1.0) - exp(-finalColor * 1.2);
  
  gl_FragColor = vec4(finalColor, 1.0);
}