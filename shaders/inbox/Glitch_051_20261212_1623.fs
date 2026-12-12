/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "density", "TYPE": "float", "DEFAULT": 35.0, "MIN": 10.0, "MAX": 70.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "streamColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.65, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.5, 1.0] }
  ]
}*/
float hash12(vec2 p) {
  vec3 p3 = fract(vec3(p.xyx) * 0.1031);
  p3 += dot(p3, p3.yzx + 33.33);
  return fract((p3.x + p3.y) * p3.z);
}

vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float streamLine(vec2 uv, float offset) {
  float loopTime = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 gridUV = vec2(uv.x + offset, uv.y);
  float colIndex = floor(gridUV.x * density);
  float h = hash12(vec2(colIndex, 12.34));
  float streamSpeed = 1.0 + h * 2.0;
  float yPos = fract(gridUV.y - (loopTime / 6.2831853) * streamSpeed * 2.0 + h);
  float block = step(0.65, yPos) * (1.0 - step(0.98, yPos));
  float edge = smoothstep(0.0, 0.08, fract(gridUV.x * density)) * smoothstep(1.0, 0.92, fract(gridUV.x * density));
  return block * edge;
}

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  float loopAngle = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Horizontal displacement glitch bands
  float band = floor(uv.y * 18.0);
  float bandNoise = sin(band * 8.3 + loopAngle * 2.0);
  float bandShift = step(0.75 - beat * 0.2, bandNoise) * sin(band * 32.1) * 0.06;
  uv.x += bandShift;

  // Sample streams with RGB split
  float split = chromaSplit * (1.0 + beat * 0.8);
  float rVal = streamLine(uv, split);
  float gVal = streamLine(uv, 0.0);
  float bVal = streamLine(uv, -split);

  vec3 cA = streamColor.rgb;
  vec3 cB = accentColor.rgb;
  if (hueShift > 0.0) {
    vec3 hA = rgb2hsv(cA); hA.x = fract(hA.x + hueShift); cA = hsv2rgb(hA);
    vec3 hB = rgb2hsv(cB); hB.x = fract(hB.x + hueShift); cB = hsv2rgb(hB);
  }

  vec3 col = cA * vec3(rVal * 1.2, gVal, bVal * 0.4) + cB * vec3(rVal * 0.2, 0.0, bVal * 1.3);
  col += vec3(gVal) * 0.4;
  col *= glowIntensity * (1.0 + beat * 0.5);

  col = col / (1.0 + col * 0.35);
  gl_FragColor = vec4(col, 1.0);
}
