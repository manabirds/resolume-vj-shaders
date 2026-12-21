/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sacred Mandala Tunnel",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0,
      "MAX": 3
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0,
      "MAX": 1
    },
    {
      "NAME": "symmetry",
      "TYPE": "float",
      "DEFAULT": 8,
      "MIN": 3,
      "MAX": 16
    },
    {
      "NAME": "complexity",
      "TYPE": "float",
      "DEFAULT": 3,
      "MIN": 1,
      "MAX": 6
    },
    {
      "NAME": "glow",
      "TYPE": "float",
      "DEFAULT": 0.02,
      "MIN": 0.005,
      "MAX": 0.05
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 6.2831853);
  float audioPulse = pow(clamp(audioHigh, 0.0, 1.0), 2.5);
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float N = floor(symmetry);
  float sector = 6.2831853 / N;
  a = mod(a, sector) - sector * 0.5;
  a = abs(a);
  
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  float z = log(r + 0.0001) - t * 0.5;
  vec2 st = vec2(a * complexity, z * 2.0);
  
  float d = 100.0;
  for (int i = 0; i < 3; i++) {
    st = abs(st - floor(st + 0.5));
    d = min(d, length(st) - 0.15);
    st *= 1.8;
  }
  
  float line = abs(d) / max(fwidth(d), 0.001);
  float intensity = glow / (abs(d) + 0.01 + (1.0 - audioPulse) * 0.01);
  
  vec3 baseColor = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + t + hueShift * 6.28318);
  vec3 col = baseColor * intensity;
  
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
