/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Geometry Kaleidoscopic Mandala Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "lineColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.8, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.2831853;
  float loopT = mod(TIME * speed, 8.0) / 8.0 * tau;
  float beat = pow(0.5 + 0.5 * cos(phase * tau), 4.0) * audioBass;
  
  float a = atan(uv.y, uv.x);
  float r = length(uv);
  
  float sector = tau / symmetry;
  a = mod(a, sector);
  a = abs(a - sector * 0.5);
  
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  float rings = sin(p.x * ringDensity - loopT + r * 5.0) * sin(p.y * ringDensity + beat);
  float line = 0.01 / (abs(rings) + 0.005);
  
  vec3 baseCol = hsv2rgb(vec3(fract(hueShift + r * 0.5), 0.8, 1.0)) * lineColor.rgb;
  vec3 col = baseCol * line * glowIntensity;
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
