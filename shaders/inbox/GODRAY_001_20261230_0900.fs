/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Blinding volumetric god rays lance downward from an off-center vault aperture, cutting through swirling particulate haze to carve broad shifting columns of ethereal mist against pitch darkness.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uRayDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uAngle", "TYPE": "float", "DEFAULT": -0.4, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uHaze", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.8 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash21(vec2 p) {
  p = fract(p * vec2(234.34, 435.345));
  p += dot(p, p + 34.23);
  return fract(p.x * p.y);
}

float noise2d(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  float a = hash21(i);
  float b = hash21(i + vec2(1.0, 0.0));
  float c = hash21(i + vec2(0.0, 1.0));
  float d = hash21(i + vec2(1.0, 1.0));
  return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  vec2 lightPos = vec2(uAngle, 1.2);
  vec2 dir = uv - lightPos;
  float r = length(dir);
  float theta = atan(dir.y, dir.x);
  
  float rays = sin(theta * uRayDensity + t * 2.0) * 0.5 + 0.5;
  rays *= sin(theta * uRayDensity * 0.5 - t * 1.5) * 0.5 + 0.5;
  
  float hazeSample = noise2d(uv * 3.0 + vec2(t * 0.2, -t * 0.4)) * uHaze;
  float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  float falloff = 1.0 / (1.0 + r * r * 2.0);
  float intensity = rays * hazeSample * falloff * (1.0 + audioKick * 1.5);
  
  vec3 col = mix(vec3(0.02, 0.05, 0.15), vec3(0.0, 0.7, 0.9), intensity);
  col += vec3(0.9, 0.85, 0.7) * pow(intensity, 3.0);
  
  col = col / (1.0 + col);
  
  gl_FragColor = vec4(col, 1.0);
}
