/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Majestic volumetric crepuscular god rays pierce downward through swirling FBM atmospheric smoke haze, casting glowing shafts of amber light across the frame.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uRayDensity",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 3.0,
      "MAX": 24.0
    },
    {
      "NAME": "uAngle",
      "TYPE": "float",
      "DEFAULT": -0.4,
      "MIN": -1.0,
      "MAX": 1.0
    },
    {
      "NAME": "uHaze",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.2,
      "MAX": 1.8
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  vec2 lightPos = vec2(uAngle, 0.8);
  vec2 dir = uv - lightPos;
  float r = length(dir);
  float theta = atan(dir.y, dir.x);
  
  float rays = 0.0;
  float freq = 1.0;
  for (int i = 0; i < 3; i++) {
    rays += sin(theta * uRayDensity * freq + t * float(i + 1)) * 0.5 + 0.5;
    freq *= 2.0;
  }
  rays /= 3.0;
  
  float haze = sin(uv.x * 4.0 + t) * cos(uv.y * 4.0 - t) * 0.5 + 0.5;
  float intensity = rays * (1.0 - smoothstep(0.0, 1.2, r)) * (haze * uHaze + 0.5);
  intensity *= (1.0 + audio * 1.5);
  
  vec3 col = vec3(0.0);
  vec3 cIndigo = vec3(0.05, 0.05, 0.2);
  vec3 cCyan = vec3(0.0, 0.7, 0.9);
  vec3 cAmber = vec3(1.0, 0.8, 0.3);
  
  col += mix(cIndigo, cCyan, intensity);
  col += cAmber * pow(intensity, 2.0) * 1.5;
  
  gl_FragColor = vec4(col, 1.0);
}
