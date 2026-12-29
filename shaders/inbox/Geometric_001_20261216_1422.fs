/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Geometry Mandala Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "layerCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.2, "MIN": -3.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulseAmp", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * pulseAmp * (1.0 + audioBass * 0.8);

  float n = floor(symmetry);
  float sector = 6.2831853 / n;
  float ma = mod(a + tLoop * 0.25, sector) - sector * 0.5;
  vec2 p = vec2(cos(ma), sin(ma)) * r;

  vec3 col = vec3(0.0);
  float zTunnel = 1.0 / (r + 0.08) + sin(tLoop) * 0.5 + beatPulse * 0.3;

  for (float i = 1.0; i <= 10.0; i += 1.0) {
    if (i > layerCount) break;
    float ringRad = i * 0.12 * (1.0 + beatPulse * 0.15);
    float polyDist = abs(p.x * cos(twist * ringRad + tLoop) + p.y * sin(twist * ringRad + tLoop) - ringRad);
    float circleDist = abs(r - ringRad);
    float wire = min(polyDist, circleDist);
    float glow = 0.0035 / (wire * wire + 0.0008);

    float h = fract(hueShift + i * 0.09 + tLoop * 0.05 + r * 0.4);
    vec3 ringCol = hsv2rgb(vec3(h, 0.85, 1.0));
    col += ringCol * glow * glowIntensity;
  }

  // Central sacred blossom
  float starDist = abs(sin(a * n * 0.5 + tLoop) * 0.12 + 0.1 - r);
  col += hsv2rgb(vec3(fract(hueShift + 0.5), 0.9, 1.0)) * (0.004 / (starDist * starDist + 0.001)) * glowIntensity;

  // Deep vignette & highlight compression
  col *= smoothstep(1.3, 0.2, r);
  col = (1.0 - exp(-col * 1.3));
  gl_FragColor = vec4(col, 1.0);
}
