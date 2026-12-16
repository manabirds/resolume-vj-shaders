/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "rgbShiftSize", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.2 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "strobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.8, 1.0] }
  ]
}*/
float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

float hash21(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  vec3 col = vec3(0.0);
  
  // Quantized Horizontal Slice Bands
  float numBands = 18.0 * streamDensity;
  float bandId = floor(uv.y * numBands);
  float bandHash = hash11(bandId + floor(tLoop * 4.0));
  
  // Horizontal Displacement
  float sliceShift = 0.0;
  if (bandHash > 0.65) {
    sliceShift = (sin(tLoop * 6.0 + bandId) * 0.12 + 0.08 * (bandHash - 0.5)) * (1.0 + 1.5 * beatPulse);
  }
  
  vec2 shiftedUv = uv + vec2(sliceShift, 0.0);
  
  // Data Packet Blocks Pattern
  vec2 grid = vec2(shiftedUv.x * 24.0, shiftedUv.y * numBands);
  vec2 cellId = floor(grid);
  float blockHash = hash21(cellId + floor(tLoop * 5.0));
  
  if (blockHash > 0.72) {
    vec2 cellUv = fract(grid) - 0.5;
    float dBox = max(abs(cellUv.x) - 0.42, abs(cellUv.y) - 0.38);
    float block = smoothstep(0.04, -0.04, dBox);
    
    // RGB Separation
    float split = rgbShiftSize * (0.6 + 0.4 * sin(tLoop * 3.0 + bandId));
    float rBlock = smoothstep(0.04, -0.04, dBox + split);
    float bBlock = smoothstep(0.04, -0.04, dBox - split);
    
    vec3 bCol = vec3(rBlock, block, bBlock) * primaryColor.rgb;
    col += bCol * glowIntensity * (1.2 + 0.8 * beatPulse);
  }
  
  // Fast Scrolling Cyber Laser Scanlines
  float scanY = mod(uv.y - tLoop * 0.8, 0.25) - 0.125;
  float scanBeam = exp(-abs(scanY) * 60.0) * smoothstep(0.85, 0.2, abs(uv.x));
  col += vec3(0.3, 0.9, 1.0) * scanBeam * 0.7 * glowIntensity;
  
  // Center Crosshair Reticle Flare
  float dCross = min(abs(uv.x), abs(uv.y));
  float flare = exp(-dCross * 80.0) * exp(-length(uv) * 4.0) * beatPulse;
  col += vec3(1.0, 0.4, 0.8) * flare * 0.9;
  
  col = clamp(col, 0.0, 1.0);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
