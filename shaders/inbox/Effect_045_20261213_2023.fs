/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Chromatic Aberration and Kaleidoscope Mirror Video Filter",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "splitAmount", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "kaleidoSegments", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 0.4 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "scanlines", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.8 }
  ]
}*/
void main() {
  vec2 normUv = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = normUv - 0.5;
  uv.x *= RENDERSIZE.x / RENDERSIZE.y;
  
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.5 + 0.5 * audioBass);
  float loopAngle = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  
  // Kaleidoscopic mirror folding if enabled
  if (kaleidoSegments > 1.5) {
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    float seg = 6.2831853 / kaleidoSegments;
    a = mod(a, seg) - 0.5 * seg;
    a = abs(a);
    uv = vec2(cos(a), sin(a)) * r;
  }
  
  // Beat-reactive zoom pulse
  float zoom = 1.0 - (zoomPulse * beatPulse) + 0.05 * sin(loopAngle);
  uv *= zoom;
  
  // Return to normalized texture coordinates
  uv.x *= RENDERSIZE.y / RENDERSIZE.x;
  vec2 baseUv = uv + 0.5;
  
  // Directional RGB displacement
  vec2 dir = vec2(cos(loopAngle), sin(loopAngle)) * (splitAmount + 0.02 * beatPulse);
  
  float r = IMG_NORM_PIXEL(inputImage, clamp(baseUv + dir, 0.0, 1.0)).r;
  float g = IMG_NORM_PIXEL(inputImage, clamp(baseUv, 0.0, 1.0)).g;
  float b = IMG_NORM_PIXEL(inputImage, clamp(baseUv - dir, 0.0, 1.0)).b;
  
  vec3 col = vec3(r, g, b);
  
  // Subtle CRT scanlines synced with phase
  float scan = sin(gl_FragCoord.y * 1.5 + phase * 6.2831853) * 0.5 + 0.5;
  col *= (1.0 - scanlines * scan * 0.3);
  
  if (hueShift > 0.001) {
    col = mix(col, col.gbr, hueShift);
  }
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
