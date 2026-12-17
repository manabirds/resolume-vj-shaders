/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale * 2.0;
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  float n = uModeN + sin(t) * 0.5;
  float m = uModeM + cos(t) * 0.5;
  float a = cos(t * 0.5);
  float b = sin(t * 0.5);
  
  float pi = 3.14159265;
  float f = a * sin(n * pi * uv.x) * sin(m * pi * uv.y) + b * sin(m * pi * uv.x) * sin(n * pi * uv.y);
  vec2 grad = vec2(dFdx(f), dFdy(f)) / max(fwidth(uv.x), 0.0001);
  float normDist = abs(f) / max(length(grad) * 0.02, 0.0001);
  
  float sub = pow(clamp(uAudioSub + audioBass, 0.0, 1.0), 2.5);
  float beam = smoothstep(uLineWidth * (1.0 + sub), 0.0, normDist);
  
  vec3 col = vec3(0.1, 0.9, 0.7) * beam + vec3(0.7, 0.2, 1.0) * pow(beam, 3.0);
  col *= (1.0 + sub * 2.0);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
