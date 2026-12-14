/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 48.0 },
    { "NAME": "rgbShift", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "blockDisplace", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "streamColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.8, 1.0] }
  ]
}*/
float hash(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float dataBlock(vec2 uv, float t) {
  vec2 grid = vec2(floor(uv.x * streamDensity), floor(uv.y * 8.0));
  float rnd = hash(grid + floor(t));
  float flow = fract(uv.y * 3.0 + t * 2.0 + rnd);
  return step(0.6, flow) * step(0.4, rnd);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 6.0) + audioBass * 0.5;
  
  // Synchronized horizontal glitch blocks
  float blockY = floor(uv.y * 12.0);
  float glitchActive = step(0.7, fract(sin(blockY * 4.3 + t * 2.0) * 10.0));
  float shift = glitchActive * sin(blockY * 17.0 + t * 4.0) * blockDisplace * 0.1 * (0.8 + beat);
  
  vec2 uvR = uv + vec2(shift + rgbShift * (1.0 + beat), 0.0);
  vec2 uvG = uv + vec2(shift, 0.0);
  vec2 uvB = uv + vec2(shift - rgbShift * (1.0 + beat), 0.0);
  
  float r = dataBlock(uvR, t);
  float g = dataBlock(uvG, t);
  float b = dataBlock(uvB, t);
  
  vec3 col = vec3(r, g, b);
  col += streamColor.rgb * g * 0.8;
  
  // Sharp scanline raster
  col *= 0.85 + 0.15 * cos(gl_FragCoord.y * 2.5);
  col += vec3(0.01, 0.02, 0.04); // deep black background
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
