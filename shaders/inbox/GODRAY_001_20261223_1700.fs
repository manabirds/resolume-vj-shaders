/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Volumetric crepuscular god rays piercing through atmospheric haze.",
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
  float t = mod(TIME * uSpeed, 10.0);
  vec2 lightPos = vec2(uAngle * 1.5, 1.2);
  vec2 dir = uv - lightPos;
  float r = length(dir);
  float theta = atan(dir.y, dir.x);
  
  float rays = sin(theta * uRayDensity + t * 2.0) * 0.5 + 0.5;
  rays *= sin(theta * (uRayDensity * 0.5) - t * 1.5) * 0.5 + 0.5;
  
  float haze = sin(uv.x * 4.0 + uv.y * 3.0 + t) * 0.5 + 0.5;
  haze *= uHaze;
  
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float falloff = 1.0 / (1.0 + r * r * 1.5);
  
  vec3 col = mix(vec3(0.05, 0.1, 0.3), vec3(0.0, 0.7, 1.0), rays * falloff);
  col += vec3(0.9, 0.9, 1.0) * rays * haze * falloff * (0.5 + audioBoost);
  
  gl_FragColor = vec4(col, 1.0);
}
