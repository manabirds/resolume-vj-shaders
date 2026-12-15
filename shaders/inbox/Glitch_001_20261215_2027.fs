/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic RGB Glitch Neon Cyber Streams",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "chromaShift", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "strobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float hash12(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.6 + 0.4 * audioBass);
  float loopTime = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = loopTime * 6.2831853;
  vec2 tVec = vec2(cos(loopAngle), sin(loopAngle));

  // Horizontal slice glitch
  float sliceY = floor(uv.y * streamDensity * 0.5);
  float sliceRnd = hash12(vec2(sliceY, floor(loopTime * 8.0)));
  float sliceOffset = sin(sliceY * 0.7 + tVec.x * 3.0) * step(0.65, sliceRnd) * glitchIntensity * 0.08;
  sliceOffset += (sliceRnd - 0.5) * beatPulse * glitchIntensity * 0.05;
  vec2 guv = uv + vec2(sliceOffset, 0.0);

  // Multi-band chromatic sample function
  vec3 col = vec3(0.0);
  float cOffset = (chromaShift + beatPulse * 0.03) * glitchIntensity;

  for (int i = 0; i < 3; i++) {
    float shift = (float(i) - 1.0) * cOffset;
    vec2 suv = guv + vec2(shift, 0.0);
    
    // Neon data stream grid
    float colIndex = floor(suv.x * streamDensity);
    float colHash = hash12(vec2(colIndex, 19.34));
    float streamSpeed = (0.5 + colHash) * 3.0;
    float streamY = fract(suv.y * 3.0 + (loopTime * streamSpeed) + colHash);
    
    float beam = exp(-abs(fract(suv.x * streamDensity) - 0.5) * 8.0);
    float block = step(0.4, fract(suv.y * 12.0 + tVec.y * 4.0 * colHash));
    float head = pow(streamY, 6.0) * 2.2;
    float signal = beam * (block * 0.4 + head) * (0.4 + 0.6 * colHash);

    // Diagonal glitch slashes
    float slash = abs(sin((suv.x + suv.y * 1.5) * 16.0 + tVec.x * 5.0));
    signal += pow(slash, 16.0) * 0.5 * glitchIntensity;

    if (i == 0) col.r += signal;
    if (i == 1) col.g += signal;
    if (i == 2) col.b += signal;
  }

  // Color remapping with hue shift
  vec3 baseNeon = hsv2rgb(vec3(fract(0.55 + hueShift + guv.y * 0.2), 0.85, 1.0));
  col *= baseNeon * glowIntensity * (1.0 + beatPulse * 0.5);
  col = col / (1.0 + col * 0.5);

  float strobeEffect = step(0.92, fract(TIME * 8.0)) * strobe * 0.5;
  col += vec3(strobeEffect);

  gl_FragColor = vec4(col, 1.0);
}
