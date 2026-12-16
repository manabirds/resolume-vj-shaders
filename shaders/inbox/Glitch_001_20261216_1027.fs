/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "sliceFrequency", "TYPE": "float", "DEFAULT": 24.0, "MIN": 6.0, "MAX": 60.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.0, "MAX": 0.25 },
    { "NAME": "glowPower", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "audioTrigger", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash1(float n) {
  return fract(sin(n) * 43758.5453123);
}

float dataBlock(vec2 p, float t) {
  vec2 id = floor(p);
  float h = hash1(id.x * 37.0 + id.y * 113.0 + floor(t * 12.0));
  return step(0.72, h) * abs(sin(p.y * 12.0));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioTrigger * (0.3 + 0.7 * audioBass);
  float tLoop = mod(TIME * speed, 8.0) * 0.78539816;

  // Step quantized glitch jitter timing
  float glitchStep = floor(tLoop * 8.0);
  float slice = step(0.65, hash1(floor(uv.y * sliceFrequency) + glitchStep));
  float displacement = (hash1(glitchStep * 17.1) - 0.5) * slice * (0.2 + beat * 0.3);

  vec2 p = uv;
  p.x += displacement;

  // Neon chromatic data streams
  vec2 grid = vec2(p.x * 14.0, p.y * 22.0 - tLoop * 10.0);
  float split = chromaSplit * (0.6 + 0.4 * beat);
  
  float rVal = dataBlock(grid + vec2(split * 12.0, 0.0), tLoop);
  float gVal = dataBlock(grid, tLoop);
  float bVal = dataBlock(grid - vec2(split * 12.0, 0.0), tLoop);

  // Glitch scanline horizontal bars
  float bar = step(0.92, sin(uv.y * 8.0 + tLoop * 5.0)) * (0.5 + 0.5 * sin(uv.x * 20.0));
  
  vec3 col = vec3(rVal, gVal, bVal) * glowPower;
  col += vec3(0.0, 0.8, 1.0) * bar * (0.8 + beat * 0.8);
  
  // Frame vignette for clean center presentation
  col *= smoothstep(1.3, 0.3, length(uv));
  col = mix(col, col.brg, hueShift);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
