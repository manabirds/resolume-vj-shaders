/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "metalReflect", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "strobePulse", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.05, 1.0] }
  ]
}*/
float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  vec2 tc = vec2(cos(t), sin(t));

  // Sliding heavy blast gates sync with BPM
  float gateSlide = abs(tc.x) * gateWidth;
  vec2 symUV = vec2(abs(uv.x) - gateSlide - 0.2, uv.y);

  float dMonolith = sdBox(symUV, vec2(0.2, 0.85));
  float dRibs = abs(sin(uv.y * 24.0 + tc.y * 2.0)) - 0.3;

  // 2.5D normal & industrial brushed metal lighting
  vec2 eps = vec2(0.006, 0.0);
  vec3 N = normalize(vec3(sdBox(symUV + eps.xy, vec2(0.2, 0.85)) - dMonolith, sdBox(symUV + eps.yx, vec2(0.2, 0.85)) - dMonolith, 0.08));
  vec3 L = normalize(vec3(tc.x * 0.8, tc.y * 0.8, 0.9));
  vec3 V = vec3(0.0, 0.0, 1.0);
  float spec = pow(max(dot(reflect(-L, N), V), 0.0), 18.0) * metalReflect;
  float rim = pow(1.0 - max(dot(N, V), 0.0), 3.0);

  float gateMask = smoothstep(0.02, -0.02, dMonolith);
  vec3 gunmetal = mix(vec3(0.12, 0.14, 0.16), vec3(0.7, 0.72, 0.75), spec + rim * 0.5);

  // Industrial laser slit accents
  float laserSlit = smoothstep(0.015, 0.0, abs(uv.x) - 0.02) * (1.0 + audioBass * 0.5);
  float hazardEdges = smoothstep(0.02, 0.0, abs(dMonolith)) * (0.6 + 0.4 * dRibs);

  vec3 laserCol = mix(accentColor.rgb, vec3(0.0, 0.9, 1.0), hueShift);
  vec3 col = gunmetal * gateMask;
  col += laserCol * (hazardEdges * 1.5 + laserSlit * 2.5);
  col *= (1.0 + strobePulse * sin(TIME * 30.0) * 0.25);

  col = col / (1.0 + col * 0.3);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
