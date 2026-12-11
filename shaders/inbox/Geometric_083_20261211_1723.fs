/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "petals", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "rings", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "pulseDepth", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.8, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.125 + phase) * 6.2831853;
  float beatPulse = 1.0 + (audioBass * 0.4 + pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.25) * pulseDepth;

  float r = length(uv) * 2.0 / beatPulse;
  float a = atan(uv.y, uv.x);

  vec3 col = vec3(0.0);
  float sym = petals;
  float sector = 6.2831853 / sym;
  float modA = abs(mod(a + sin(t) * 0.3, sector) - 0.5 * sector);

  for (float i = 1.0; i <= 10.0; i += 1.0) {
    if (i > rings) break;
    float ringRad = i * 0.18;
    float wave = sin(modA * sym + t * 2.0 + i) * 0.035 * sin(t + i);
    float d = abs(r - (ringRad + wave));
    float beam = 0.0035 / (d + 0.0035);
    vec3 ringCol = mix(primaryColor.rgb, accentColor.rgb, fract(i * 0.25 + sin(t) * 0.2));
    col += ringCol * beam * glowIntensity;
  }

  float spokeDist = abs(sin(modA * (sym * 0.5) + cos(t) * 0.5) * r);
  col += primaryColor.rgb * (0.002 / (spokeDist + 0.005)) * glowIntensity * smoothstep(1.5, 0.2, r);

  vec3 hsv = vec3(fract(hueShift + sin(t * 0.5) * 0.1), 0.85, 1.0);
  col = mix(col, hsv2rgb(vec3(fract(hueShift + atan(col.g, col.r) * 0.15), 0.8, length(col))), 0.4);
  col = col / (1.0 + col * 0.6);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
