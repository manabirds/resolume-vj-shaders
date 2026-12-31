/*{
  "ISFVSN": "2.0",
  "TARGET": "FF_SOURCE",
  "DESCRIPTION": "High-contrast volumetric light rays pierce through dense atmospheric smoke particles from an upper source.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uRayDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uAngle", "TYPE": "float", "DEFAULT": -0.4, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uHaze", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.8 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float audioMod = shapeAudio(uAudioLow);

  vec2 lightPos = vec2(uAngle, 1.2);
  vec2 dir = uv - lightPos;
  float theta = atan(dir.y, dir.x);
  float dist = length(dir);

  float rays = sin(theta * uRayDensity + t * 2.0) * 0.5 + 0.5;
  rays *= sin(theta * (uRayDensity * 0.5) - t * 1.5) * 0.5 + 0.5;

  float smoke = sin(uv.x * 5.0 + t) * cos(uv.y * 5.0 - t) * 0.5 + 0.5;
  float volumetric = rays * smoke * uHaze / (dist * 1.2 + 0.2);

  vec3 col = mix(vec3(0.02, 0.05, 0.15), vec3(0.0, 0.6, 0.9), volumetric);
  col += vec3(1.0, 0.9, 0.7) * volumetric * audioMod;

  gl_FragColor = vec4(col, 1.0);
}
