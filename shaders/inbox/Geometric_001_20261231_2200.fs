/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] Multi-layered sacred geometry mandalas recede into an infinite recursive polygonal neon tunnel.",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6,
    "MIN": 0.0, "MAX": 3.0},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2,
    "MIN": 0.5, "MAX": 2.5},
    {"NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9,
    "MIN": 0.0, "MAX": 1.5},
    {"NAME": "uSides", "TYPE": "float", "DEFAULT": 6.0,
    "MIN": 3.0, "MAX": 12.0},
    {"NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.5,
    "MIN": 0.0, "MAX": 2.0}
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float tunnelZ = mod(t + 1.0 / (r + 0.1), 1.0);
  float angleSeg = 6.2831853 / uSides;
  float sector = mod(a, angleSeg) - angleSeg * 0.5;
  
  float mandala = cos(sector * uSides) * sin(r * 10.0 - t * 4.0);
  float wire = smoothstep(0.05, 0.0, abs(mandala));
  
  vec3 col = vec3(0.1, 0.8, 0.9) * wire * (1.0 / (r + 0.2)) * uGlow;
  col += vec3(0.9, 0.2, 0.6) * tunnelZ;
  col = acesApprox(col);
  
  gl_FragColor = vec4(col, 1.0);
}
