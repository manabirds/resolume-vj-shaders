/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 cosPalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 6.2831853);
  float audioFactor = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 0.2;
  
  float cellIndex = floor(uv.x * uRibs);
  float localX = fract(uv.x * uRibs) - 0.5;
  
  float normalX = sin(localX * 3.14159265);
  vec2 offset = vec2(normalX * (uRefraction + audioFactor), 0.0);
  
  vec2 p = uv + offset;
  float liquid = sin(p.y * 3.0 + t) + cos(p.x * 4.0 - t * 0.7);
  
  vec3 color = cosPalette(liquid * 0.25 * uIridescence + cellIndex * 0.05, 
                          vec3(0.5, 0.5, 0.5), 
                          vec3(0.5, 0.5, 0.5), 
                          vec3(1.0, 1.0, 1.0), 
                          vec3(0.0, 0.33, 0.67));
                          
  float highlight = pow(max(0.0, 1.0 - abs(localX * 2.0)), 8.0);
  color += vec3(highlight * 0.4);
  
  gl_FragColor = vec4(color, 1.0);
}
