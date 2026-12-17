/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uRings", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.2, 0.85, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = fract(TIME * speed / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float sym = floor(uSymmetry);
  float sector = 6.2831853 / sym;
  theta = abs(mod(theta, sector) - sector * 0.5);

  vec2 p = vec2(cos(theta), sin(theta)) * r;

  float zTunnel = mod(log(max(r, 0.001)) * 1.5 - tLoop * 2.0, 1.0);
  float ringPattern = abs(sin(zTunnel * 3.1415926 * uRings));
  float rayPattern = abs(sin(theta * sym * 2.0 + tLoop * 6.2831853));

  float wire = smoothstep(0.08, 0.01, ringPattern) + smoothstep(0.12, 0.01, rayPattern) * 0.6;
  float coreGlow = exp(-r * 3.5);

  vec3 col = primaryColor.rgb * wire * uGlow * (1.0 + beat * 0.8);
  col += vec3(0.9, 0.3, 0.9) * coreGlow * 1.2;
  col += vec3(1.0) * smoothstep(0.06, 0.0, r) * (1.5 + beat);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
