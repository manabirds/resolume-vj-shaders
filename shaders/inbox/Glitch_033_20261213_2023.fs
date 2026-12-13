/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Contrast Cyber Data Stream & RGB Slice Glitch",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 48.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.9, 1.0] },
    { "NAME": "glitchColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.4, 1.0] }
  ]
}*/
float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.4 + 0.6 * audioHigh);
  
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = loopProgress * 6.2831853;
  
  // Horizontal slice banding
  float row = floor((uv.y + 1.0) * sliceDensity);
  float randSeed = hash11(row + floor(loopProgress * 16.0));
  
  // Displace X per slice trigger
  float isGlitched = step(0.65 - 0.2 * beatPulse, randSeed);
  float xShift = isGlitched * (sin(randSeed * 6.2831853 + loopAngle) * 0.15) * glitchIntensity;
  
  vec2 suv = uv + vec2(xShift, 0.0);
  
  // Vertical Neon Data Ribbons
  float stream1 = 0.005 / (abs(suv.x - sin(suv.y * 4.0 + loopAngle) * 0.3) + 0.005);
  float stream2 = 0.005 / (abs(suv.x + cos(suv.y * 3.0 + loopAngle) * 0.3) + 0.005);
  
  // Digital block pulses
  float block = step(0.7, sin(suv.x * 20.0 + suv.y * 30.0 + loopAngle * 2.0));
  
  vec3 col = vec3(0.0);
  col += primaryColor.rgb * stream1 * (0.8 + 0.5 * beatPulse);
  col += glitchColor.rgb * stream2 * isGlitched * 1.5;
  col += mix(primaryColor.rgb, glitchColor.rgb, randSeed) * block * isGlitched * 0.8;
  
  // RGB Split aberration on Glitched slices
  if (isGlitched > 0.5) {
    col.r += 0.5 * glitchIntensity;
    col.b += 0.7 * glitchIntensity;
  }
  
  if (hueShift > 0.001) {
    col = mix(col, col.brg, hueShift);
  }
  
  col = clamp(col, 0.0, 1.2);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
