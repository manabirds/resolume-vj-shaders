/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Audio-reactive Glitch Kaleidoscopic Refraction Filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "segments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoomWarp", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 normUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.2831853;
  float loopT = mod(TIME * speed, 8.0) / 8.0 * tau;
  float audioBoost = 1.0 + audioBass * 0.8;
  
  float angle = atan(uv.y, uv.x);
  float radius = length(uv);
  
  float segAngle = tau / segments;
  angle = mod(angle, segAngle);
  angle = abs(angle - segAngle * 0.5);
  
  vec2 kaleidoUV = vec2(cos(angle), sin(angle)) * radius;
  kaleidoUV *= 1.0 - zoomWarp * sin(loopT + radius * 5.0) * audioBoost;
  
  float scanline = sin(normUV.y * 100.0 + loopT * 10.0);
  float glitch = step(0.95 - glitchIntensity * 0.2, sin(normUV.y * 20.0 + loopT * 20.0));
  vec2 offset = vec2(glitch * 0.05 * sin(loopT * 15.0), 0.0);
  
  vec2 sampleUV = kaleidoUV + 0.5 + offset;
  float split = chromaSplit * (1.0 + audioHigh);
  
  vec4 rCol = IMG_NORM_PIXEL(inputImage, clamp(sampleUV + vec2(split, 0.0), 0.0, 1.0));
  vec4 gCol = IMG_NORM_PIXEL(inputImage, clamp(sampleUV, 0.0, 1.0));
  vec4 bCol = IMG_NORM_PIXEL(inputImage, clamp(sampleUV - vec2(split, 0.0), 0.0, 1.0));
  
  vec3 col = vec3(rCol.r, gCol.g, bCol.b);
  col += scanline * 0.05 * glitchIntensity;
  
  gl_FragColor = vec4(col, 1.0);
}
