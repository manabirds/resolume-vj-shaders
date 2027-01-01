/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Golden shafts of volumetric light pierce through shifting atmospheric haze layers across the full frame.",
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
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));
  
  vec2 shiftedUv = uv + vec2(uAngle, 1.0);
  float r = length(shiftedUv);
  float theta = atan(shiftedUv.y, shiftedUv.x);
  
  float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  float rays = 0.0;
  for (int i = 1; i <= 6; i++) {
    float fi = float(i);
    float freq = uRayDensity * fi * 0.5;
    rays += sin(theta * freq + t * (0.2 + fi * 0.1) + tCircle.x * 0.5) / fi;
  }
  
  float hazeNoise = sin(uv.x * 4.0 - t * 0.5) * cos(uv.y * 4.0 + t * 0.3) * uHaze;
  float volumetric = (rays * 0.5 + 0.5) * max(0.0, 1.0 - r * 0.6) * (1.0 + hazeNoise);
  volumetric *= (1.0 + audioMod * 1.5);
  
  vec3 deepIndigo = vec3(0.02, 0.04, 0.12);
  vec3 cyan = vec3(0.05, 0.5, 0.9);
  vec3 gold = vec3(1.0, 0.8, 0.3);
  
  vec3 col = mix(deepIndigo, cyan, clamp(volumetric * 0.5, 0.0, 1.0));
  col += gold * pow(volumetric, 2.5) * 0.8;
  
  col = col / (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
