/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic chromatic aberration kaleidoscope video filter for club performances.",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "splitDistort", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.0, "MAX": 0.12 },
    { "NAME": "kaleidoSlices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "waveFrequency", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "audioBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 p = uv - 0.5;
  p.x *= RENDERSIZE.x / RENDERSIZE.y;
  
  float loopAngle = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float bass = shapeAudio(audioBass) * audioBoost;
  
  float r = length(p);
  float a = atan(p.y, p.x) + sin(loopAngle) * 0.4;
  
  if (kaleidoSlices > 1.5) {
    float seg = 6.2831853 / floor(kaleidoSlices);
    a = abs(mod(a, seg) - seg * 0.5);
  }
  
  vec2 warpedP = vec2(cos(a), sin(a)) * r;
  warpedP.x *= RENDERSIZE.y / RENDERSIZE.x;
  vec2 baseUV = warpedP + 0.5;
  
  float ripple = sin(r * waveFrequency - loopAngle * 2.0) * (0.008 + 0.025 * bass);
  vec2 dir = normalize(p + 1e-5);
  
  float shift = splitDistort * (1.0 + 2.0 * bass);
  vec2 uvR = clamp(baseUV + dir * (ripple + shift), 0.0, 1.0);
  vec2 uvG = clamp(baseUV + dir * ripple, 0.0, 1.0);
  vec2 uvB = clamp(baseUV + dir * (ripple - shift), 0.0, 1.0);
  
  float red = IMG_NORM_PIXEL(inputImage, uvR).r;
  float grn = IMG_NORM_PIXEL(inputImage, uvG).g;
  float blu = IMG_NORM_PIXEL(inputImage, uvB).b;
  
  vec3 col = vec3(red, grn, blu);
  gl_FragColor = vec4(col, 1.0);
}
