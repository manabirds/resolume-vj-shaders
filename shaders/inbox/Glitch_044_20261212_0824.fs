/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "streamSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.85, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float hash(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float dataBlock(vec2 p, float t) {
  vec2 grid = floor(p * vec2(40.0, sliceDensity));
  float rnd = hash(grid + vec2(floor(t * 8.0), 0.0));
  return step(0.65, rnd);
}

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  float loopTime = mod(TIME * speed, 8.0) / 8.0;
  float loopTheta = loopTime * 6.2831853;
  
  float sliceId = floor(uv.y * sliceDensity);
  float sliceRnd = hash(vec2(sliceId, floor(loopTime * 16.0)));
  float beatGlitch = pow(0.5 + 0.5 * cos(loopTheta * 4.0), 4.0) * glitchIntensity + audioBass * 0.6;
  
  float displace = (sliceRnd - 0.5) * 0.15 * beatGlitch * step(0.6, sliceRnd);
  
  vec2 uvR = uv + vec2(displace + rgbSplit * beatGlitch, 0.0);
  vec2 uvG = uv + vec2(displace, 0.0);
  vec2 uvB = uv + vec2(displace - rgbSplit * beatGlitch, 0.0);
  
  float flowT = mod(loopTime * streamSpeed * 8.0, 8.0);
  float streamR = dataBlock(uvR, flowT);
  float streamG = dataBlock(uvG, flowT);
  float streamB = dataBlock(uvB, flowT);
  
  float scanline = sin(uv.y * RENDERSIZE.y * 0.5) * 0.15;
  
  vec3 col = vec3(streamR, streamG, streamB);
  vec3 neon = hsv2rgb(vec3(fract(tintColor.r + hueShift), 0.9, 1.0));
  col *= neon * 1.5;
  col -= scanline;
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
