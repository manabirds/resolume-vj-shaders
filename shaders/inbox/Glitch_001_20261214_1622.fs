/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-contrast Glitch RGB Split Stream",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "splitAmount", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "density", "TYPE": "float", "DEFAULT": 20.0, "MIN": 5.0, "MAX": 50.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
float hash(float n) { return fract(sin(n) * 43758.5453123); }
float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f*f*(3.0-2.0*f);
  float n = i.x + i.y*57.0;
  return mix(mix(hash(n+0.0), hash(n+1.0), f.x), mix(hash(n+57.0), hash(n+58.0), f.x), f.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float tau = 6.2831853;
  vec2 tCircle = vec2(cos(loopProgress * tau), sin(loopProgress * tau)) * 2.0;
  
  float slice = floor((uv.y + tCircle.y * 0.1) * density);
  float sliceNoise = hash(slice + floor(loopProgress * 16.0));
  
  float shift = (sliceNoise - 0.5) * 0.15 * splitAmount;
  if (hash(slice * 13.0) > 0.6) shift *= 2.5;
  
  vec2 uvR = uv + vec2(shift, 0.0);
  vec2 uvG = uv;
  vec2 uvB = uv - vec2(shift, 0.0);
  
  float patternR = smoothstep(0.4, 0.5, noise(uvR * vec2(density, 2.0) + tCircle));
  float patternG = smoothstep(0.4, 0.5, noise(uvG * vec2(density, 2.0) + tCircle * 1.2));
  float patternB = smoothstep(0.4, 0.5, noise(uvB * vec2(density, 2.0) + tCircle * 0.8));
  
  vec3 col = vec3(patternR, patternG, patternB) * glowIntensity;
  float centerMask = smoothstep(0.9, 0.2, length(uv));
  col *= centerMask;
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
