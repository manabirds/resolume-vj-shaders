/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "A kaleidoscopic sacred geometry mandala tunnel folds infinitely inward with rich depth and symmetric wireframe traceries.",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0},
    {"NAME": "uSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0},
    {"NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0}
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float kick = shapeAudio(uAudioLow);
  
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float segAngle = 6.2831853 / uSegments;
  theta = mod(theta, segAngle) - segAngle * 0.5;
  vec2 p = vec2(cos(theta), sin(theta)) * r;
  
  float z = 0.2 / (r + 0.01) + t;
  vec2 tunnelP = fract(p * z) - 0.5;
  float d = length(tunnelP);
  
  float intensity = smoothstep(0.1 + kick * 0.1, 0.0, abs(d - 0.2));
  vec3 col = 0.5 + 0.5 * cos(6.2831853 * (vec3(0.0, 0.33, 0.67) + z * 0.1 + t * 0.05));
  col *= intensity * (1.0 + kick * 2.0);
  
  gl_FragColor = vec4(col, 1.0);
}
