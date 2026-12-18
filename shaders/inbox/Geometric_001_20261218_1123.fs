/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "sectors", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "ringScale", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "pulseAmp", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsl2rgb(float h, float s, float l) {
  vec3 rgb = clamp(abs(mod(h * 6.0 + vec3(0.0, 4.0, 2.0), 6.0) - 3.0) - 1.0, 0.0, 1.0);
  return l + s * (rgb - 0.5) * (1.0 - abs(2.0 * l - 1.0));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed * 0.125, 1.0) * 6.2831853;
  float pulse = (audioBass * 0.6 + pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4) * pulseAmp;

  float r = length(uv) * ringScale;
  float a = atan(uv.y, uv.x) + tLoop * 0.3;
  
  float sectorAngle = 6.2831853 / sectors;
  a = abs(mod(a, sectorAngle) - 0.5 * sectorAngle);
  vec2 p = vec2(cos(a), sin(a)) * r;

  float d1 = abs(p.y - 0.05 * sin(p.x * 12.0 + tLoop));
  float d2 = abs(r - 0.35 - pulse * 0.1);
  float d3 = abs(r - 0.65 + pulse * 0.05);
  float d4 = abs(length(p - vec2(0.5, 0.0)) - 0.25);

  float line1 = 0.003 / max(d1, 0.001);
  float line2 = 0.003 / max(d2, 0.001);
  float line3 = 0.003 / max(d3, 0.001);
  float line4 = 0.003 / max(d4, 0.001);
  float lines = line1 + line2 + line3 + line4;

  vec3 col = hsl2rgb(fract(hueShift + r * 0.4 + tLoop * 0.1), 0.95, 0.6) * lines * glowIntensity;
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.04, 0.12, luma);
  col = col / (1.0 + col * 0.4);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
