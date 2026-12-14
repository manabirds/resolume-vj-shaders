/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetryFold", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "ringCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "lineWidth", "TYPE": "float", "DEFAULT": 0.004, "MIN": 0.001, "MAX": 0.015 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.2, 0.85, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  // N-fold polar symmetry folding
  float foldAngle = 6.2831853 / symmetryFold;
  a = mod(a + tLoop * 0.25, foldAngle);
  a = abs(a - foldAngle * 0.5);
  vec2 p = vec2(cos(a), sin(a)) * r;

  // Multi-layered geometric petals & sacred nodes
  float rings = abs(sin(r * ringCount * 3.14159 - tLoop));
  float dRings = smoothstep(lineWidth * 3.0, 0.0, rings);

  float petal = abs(p.y - 0.15 * sin(p.x * 12.0 + tLoop));
  float dPetal = smoothstep(lineWidth * 2.0, 0.0, petal) * smoothstep(0.5, 0.0, r);

  // Central geometric flower nodes
  float nodeDist = abs(r - (0.2 + 0.04 * beat));
  float dNode = smoothstep(lineWidth * 2.5, 0.0, nodeDist);

  vec3 tint = hsv2rgb(vec3(hueShift + r * 0.3, 0.8, 1.0));
  vec3 col = (dRings * 0.7 + dPetal * 1.0 + dNode * 1.2) * tint;
  col += exp(-r * 6.0) * primaryColor.rgb * (0.8 + beat * 0.6);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
