/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Vibrant crepuscular light rays pierce through billowing volumetric smoke layers, casting sharp volumetric shadows across the deep space.",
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
float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audioFlash = shapeAudio(uAudioLow);
  
  vec2 lightPos = vec2(uAngle * 0.8, 1.2);
  vec2 dir = uv - lightPos;
  float r = length(dir);
  float theta = atan(dir.y, dir.x);
  
  float rays = sin(theta * uRayDensity + t * 2.0) * 0.5 + 0.5;
  rays *= sin(theta * (uRayDensity * 0.5) - t * 1.5) * 0.5 + 0.5;
  
  float smoke = sin(uv.x * 4.0 + t) * cos(uv.y * 4.0 - t * 0.8) * 0.5 + 0.5;
  smoke *= uHaze;
  
  float intensity = (rays / (r + 0.2)) * (0.5 + smoke * 0.5);
  intensity *= (1.0 + audioFlash * 2.0);
  
  vec3 deepIndigo = vec3(0.04, 0.02, 0.12);
  vec3 cyan = vec3(0.0, 0.7, 0.95);
  vec3 warmGold = vec3(1.0, 0.85, 0.5);
  
  vec3 col = mix(deepIndigo, cyan, clamp(intensity * 0.5, 0.0, 1.0));
  col += warmGold * intensity * 0.3;
  
  col = col / (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
