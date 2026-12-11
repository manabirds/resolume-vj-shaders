/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Geometry Infinite Polygonal Tunnel Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "ringCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "coreGlow", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [0.2, 0.8, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float polygonSDF(vec2 p, float n) {
  float a = atan(p.x, p.y) + 3.14159265;
  float r = 6.2831853 / n;
  return cos(floor(0.5 + a / r) * r - a) * length(p);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = loopProg * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float r = length(uv);
  vec3 col = vec3(0.0);

  if (r > 0.001) {
    float logR = -log(r) * 1.8 + loopAngle + beatPulse * 0.4;
    float angle = atan(uv.y, uv.x);
    float symAngle = mod(angle + loopAngle * 0.2, 6.2831853 / symmetry) - 3.14159265 / symmetry;
    vec2 symP = vec2(cos(symAngle), sin(symAngle)) * r;

    float rings = fract(logR);
    float ringLine = smoothstep(0.08, 0.0, abs(rings - 0.5));

    float poly = polygonSDF(symP * exp(rings * 0.5), symmetry);
    float polyLine = smoothstep(0.015, 0.0, abs(fract(poly * ringCount) - 0.5) * 0.1);

    float mandalaPattern = sin(angle * symmetry * 2.0 + logR * 3.0) * 0.5 + 0.5;
    float beam = smoothstep(0.7, 1.0, mandalaPattern);

    vec3 baseCol = hsv2rgb(vec3(hueShift + rings * 0.4 + loopProg, 0.8, 1.0));
    baseCol = mix(laserColor.rgb, baseCol, 0.5);

    float intensity = (ringLine * 0.8 + polyLine * 1.2 + beam * 0.7) * (1.0 / (r * 0.8 + 0.4));
    col += baseCol * intensity * glowIntensity;
  }

  float centerCore = smoothstep(0.12, 0.0, r) * coreGlow * (1.0 + beatPulse);
  col += vec3(0.9, 0.95, 1.0) * centerCore;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
