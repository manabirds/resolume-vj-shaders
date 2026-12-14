/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 5.0 },
    { "NAME": "warpStrength", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "swirlTwist", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.125) * 6.2831853;
  vec2 tCirc = vec2(cos(t), sin(t));
  
  float r = length(uv);
  float a = atan(uv.y, uv.x) + r * swirlTwist;
  vec2 p = vec2(cos(a), sin(a)) * r * zoom;
  
  float beatMod = 0.5 + 0.5 * cos(phase * 6.2831853);
  p += warpStrength * vec2(sin(p.y * 2.0 + tCirc.x * 2.0), cos(p.x * 2.0 + tCirc.y * 2.0));
  p += (warpStrength * 0.5) * vec2(cos(p.y * 3.5 - tCirc.y), sin(p.x * 3.5 - tCirc.x));

  float v = sin(p.x + p.y + tCirc.x) + cos(p.x * 1.5 - p.y * 1.2 + tCirc.y);
  v += (audioBass * 0.4) * sin(r * 8.0 - tCirc.x * 3.0);

  float colorIndex = fract(v * 0.25 + r * 0.3 + hueShift + beatMod * 0.1);
  vec3 col = hsv2rgb(vec3(colorIndex, 0.88, 0.95)) * glowIntensity;
  col += vec3(0.15, 0.4, 0.9) * (0.04 / (r + 0.15));
  col = col / (1.0 + col * 0.35);
  gl_FragColor = vec4(col, 1.0);
}
