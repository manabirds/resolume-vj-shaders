/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Vibrant Neon Plasma Vortex Background Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "swirlDensity", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.0 },
    { "NAME": "contrastBoost", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.8, "MAX": 2.0 },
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
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.25 + audioBass * 0.3;
  float loopProg = mod(TIME * speed * 0.5, 4.0) / 4.0;
  float t = loopProg * 6.2831853;
  
  vec2 tVec = vec2(cos(t), sin(t));
  float rad = length(uv);
  float ang = atan(uv.y, uv.x);
  
  vec2 p = uv * swirlDensity;
  for (float i = 1.0; i <= 4.0; i += 1.0) {
    p += vec2(
      sin(p.y * 1.4 + tVec.x * 1.5 + i) * 0.6,
      cos(p.x * 1.4 + tVec.y * 1.5 + i * 1.3) * 0.6
    );
  }
  
  float plasma1 = sin(p.x + tVec.x * 2.0 + beat);
  float plasma2 = cos(p.y + tVec.y * 2.0);
  float plasma3 = sin(dot(p, vec2(0.7, 0.7)) + rad * 3.0);
  
  float val = (plasma1 + plasma2 + plasma3) / 3.0;
  float hue = fract(val * 0.35 + ang * 0.1 + hueShift + t * 0.08);
  float sat = colorSaturation;
  float bright = smoothstep(-0.8, 0.9, val) * contrastBoost;
  
  vec3 col = hsv2rgb(vec3(hue, sat, bright));
  
  // Subtle central vignette so logo overlays stay crisp
  col *= 0.45 + 0.55 * smoothstep(0.0, 0.6, rad);
  col = col / (col + vec3(1.0)) * 1.3;
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
