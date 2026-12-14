/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "warpScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "distortion", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "colorFlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "brightness", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));
  
  vec2 p = uv * warpScale;
  float bass = (0.2 + 0.8 * audioBass) * pow(0.5 + 0.5 * cos(phase * 6.2831853), 2.0);
  
  vec2 q = vec2(
    sin(p.x + tCircle.x + sin(p.y * 1.5 + tCircle.y)),
    cos(p.y + tCircle.y + cos(p.x * 1.5 + tCircle.x))
  );
  
  vec2 r = vec2(
    sin(q.x * 2.1 + tCircle.y * 1.3 + distortion * p.y),
    cos(q.y * 2.1 + tCircle.x * 1.3 + distortion * p.x)
  );
  
  float f = 0.5 + 0.5 * sin(dot(p + r * distortion, vec2(1.2, 0.9)) + t);
  float waves = sin(length(r) * 4.0 - t * 2.0 + bass * 1.5);
  
  float hue = fract(hueShift + f * 0.4 + waves * 0.15 + tCircle.x * 0.08 * colorFlow);
  float sat = clamp(0.75 + 0.25 * sin(p.x * 2.0), 0.6, 1.0);
  float val = clamp((f * 0.7 + (waves * 0.5 + 0.5) * 0.5) * brightness, 0.1, 1.0);
  
  vec3 col = hsv2rgb(vec3(hue, sat, val));
  vec3 neonEdge = vec3(0.0, 0.9, 1.0) * pow(clamp(waves, 0.0, 1.0), 3.0) * 0.8;
  col += neonEdge;
  col = col / (1.0 + col * 0.25);
  
  gl_FragColor = vec4(col, 1.0);
}
