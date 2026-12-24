/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Volumetric crepuscular god rays piercing through atmospheric haze.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uRayDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uAngle", "TYPE": "float", "DEFAULT": -0.4, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uHaze", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.8 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float kick = shapeAudio(uAudioLow);
  
  vec2 lightPos = vec2(uAngle, 1.2);
  vec2 dir = uv - lightPos;
  float r = length(dir);
  float theta = atan(dir.y, dir.x);
  
  float rays = sin(theta * uRayDensity + t) * 0.5 + 0.5;
  float haze = sin(uv.x * 4.0 + uv.y * 4.0 - t * 0.5) * 0.5 + 0.5;
  
  float intensity = rays * (haze * uHaze) / (r + 0.2);
  intensity *= (1.0 + kick * 2.0);
  
  vec3 indigo = vec3(0.05, 0.0, 0.2);
  vec3 cyan = vec3(0.0, 0.7, 1.0);
  vec3 gold = vec3(1.0, 0.9, 0.7);
  
  vec3 col = mix(indigo, cyan, intensity);
  col += gold * pow(intensity, 2.0) * 0.3;
  
  gl_FragColor = vec4(col, 1.0);
}
