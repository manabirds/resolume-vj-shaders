/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoomWarp", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  float t = mod(TIME * speed * 0.785398, 6.2831853);
  vec2 tCirc = vec2(cos(t), sin(t));
  
  // Centered aspect corrected coordinates for kaleido calculation
  vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  // Audio bass zoom surge
  p *= (1.0 / (zoomWarp + audioBass * 0.35));
  
  // Kaleidoscopic polar folding
  float r = length(p);
  float phi = atan(p.y, p.x);
  float sector = 6.2831853 / kaleidoSegments;
  phi = abs(mod(phi + tCirc.x * 0.2, sector) - sector * 0.5);
  vec2 foldedP = vec2(cos(phi), sin(phi)) * r;
  
  // Remap back to 0..1 normalized texture UV
  vec2 sampleUV = foldedP * (min(RENDERSIZE.x, RENDERSIZE.y) / RENDERSIZE.xy) + 0.5;
  
  // Scanline slice glitch displacement
  float glitchLine = floor(sampleUV.y * 30.0 + tCirc.y * 8.0);
  float glitchRand = sin(glitchLine * 43758.5453);
  if (fract(glitchRand * 13.0) < glitchIntensity * 0.35) {
    sampleUV.x += (fract(glitchRand * 31.0) - 0.5) * 0.08 * (1.0 + audioHigh);
  }
  
  // RGB Chromatic Aberration Dispersion Split
  float split = chromaSplit * (1.0 + audioMed * 0.8);
  vec2 dir = normalize(sampleUV - 0.5 + 0.0001);
  
  float rCh = IMG_NORM_PIXEL(inputImage, clamp(sampleUV + dir * split, 0.0, 1.0)).r;
  float gCh = IMG_NORM_PIXEL(inputImage, clamp(sampleUV, 0.0, 1.0)).g;
  float bCh = IMG_NORM_PIXEL(inputImage, clamp(sampleUV - dir * split, 0.0, 1.0)).b;
  
  vec3 col = vec3(rCh, gCh, bCh);
  
  // Optional Hue Shift on filtered feed
  if (hueShift > 0.01) {
    float a = hueShift * 6.2831853;
    mat3 rot = mat3(0.299, 0.587, 0.114, 0.299, 0.587, 0.114, 0.299, 0.587, 0.114) +
      cos(a) * mat3(0.701, -0.587, -0.114, -0.299, 0.413, -0.114, -0.300, -0.588, 0.886) +
      sin(a) * mat3(-0.168, -0.330, 0.497, -0.328, 0.035, 0.292, 1.250, -1.050, -0.203);
    col = clamp(rot * col, 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, 1.0);
}
