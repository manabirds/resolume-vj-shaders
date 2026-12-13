/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "wireWidth", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.01, "MAX": 0.1 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.2, 0.9, 0.7, 1.0] },
    { "NAME": "glowAmount", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 }
  ]
}*/
vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= scale;
  
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.4 + audioBass * 0.6);
  
  float a = atan(uv.y, uv.x);
  float sector = 6.2831853 / symmetry;
  a = mod(a + tLoop * 0.25, sector) - sector * 0.5;
  vec2 p = vec2(cos(a), sin(a)) * length(uv);
  
  vec3 col = vec3(0.0);
  for (float i = 1.0; i <= 5.0; i += 1.0) {
    float rot = tLoop * (mod(i, 2.0) == 0.0 ? 0.3 : -0.3);
    mat2 m = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
    vec2 q = m * p;
    
    float ringR = i * 0.16 + beat * 0.03;
    float dCircle = abs(length(q) - ringR);
    float dPoly = abs(max(abs(q.x) * 0.866025 + abs(q.y) * 0.5, abs(q.y)) - ringR * 0.8);
    float dStar = abs(min(abs(q.x), abs(q.y)) + max(abs(q.x), abs(q.y)) * 0.5 - ringR * 0.6);
    
    float d = min(min(dCircle, dPoly), dStar);
    vec3 c = palette(i * 0.18 + hueShift + sin(tLoop) * 0.1, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
    c *= accentColor.rgb;
    col += c * (wireWidth / (d + wireWidth * 0.4)) * glowAmount * (1.2 / i);
  }
  
  col += vec3(0.02 / (length(uv) + 0.03)) * accentColor.rgb * (1.0 + beat * 2.0);
  col = col / (1.0 + col * 0.3);
  gl_FragColor = vec4(col, 1.0);
}
