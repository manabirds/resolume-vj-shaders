/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "sliceFrequency", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.2 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
float hash(float n) {
  return fract(sin(n) * 43758.5453123);
}

vec3 hsv(float h, float s, float v) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(vec3(h) + K.xyz) * 6.0 - K.www);
  return v * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), s);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float t = tLoop * 6.2831853;
  float audioHit = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.6 + 0.4 * audioBass);

  // Horizontal slice displacement (BPM-locked stepped noise)
  float sliceId = floor(uv.y * sliceFrequency);
  float sliceRand = hash(sliceId + floor(tLoop * 16.0));
  float shiftX = (sliceRand - 0.5) * 0.25 * glitchIntensity * step(0.65, sliceRand);
  uv.x += shiftX * (1.0 + audioHit);

  vec3 col = vec3(0.0);
  
  // RGB Split Laser Stream Lines
  for (int c = 0; c < 3; c++) {
    float chOffset = (float(c) - 1.0) * rgbSplit * (1.0 + audioHit);
    vec2 p = uv + vec2(chOffset, 0.0);
    
    // Vertical fast cyber data streams
    float streamX = floor(p.x * 20.0 * streamDensity);
    float streamSpeed = hash(streamX) * 4.0 + 2.0;
    float streamY = fract(p.y * 3.0 + tLoop * streamSpeed + hash(streamX * 1.3));
    float streamBeam = smoothstep(0.85, 1.0, streamY) * smoothstep(0.08, 0.0, abs(fract(p.x * 20.0 * streamDensity) - 0.5));
    
    // Center cross scanline
    float scanH = smoothstep(0.015, 0.0, abs(p.y - sin(t * 3.0) * 0.4));
    
    float totalSignal = streamBeam * 2.0 + scanH * 1.5;
    if (c == 0) col.r += totalSignal;
    if (c == 1) col.g += totalSignal;
    if (c == 2) col.b += totalSignal;
  }

  vec3 tint = hsv(0.55 + hueShift, 0.85, 1.0);
  col = col * tint;

  // Pure black negative space and max-channel alpha for Layer 3 Add/Screen blending
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
