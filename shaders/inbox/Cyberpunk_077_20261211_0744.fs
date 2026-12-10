/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Mainstage EDM Festival Neon Hex Gate Tunnel overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "tunnelZCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 20.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "bloomWidth", "TYPE": "float", "DEFAULT": 0.018, "MIN": 0.006, "MAX": 0.05 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonCyan", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.9, 1.0] },
    { "NAME": "neonMagenta", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.7, 1.0] }
  ]
}*/
float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  if (r < 0.001) {
    gl_FragColor = vec4(0.0);
    return;
  }

  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float bassKick = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.25 + audioBass * 0.3;

  vec3 col = vec3(0.0);

  for(int i = 1; i <= 14; i++) {
    float fi = float(i);
    float z = fract(fi / tunnelZCount - tLoop);
    float size = mix(0.03, 1.6, pow(z, 2.2));
    float alphaFade = smoothstep(0.0, 0.15, z) * smoothstep(1.0, 0.7, z);

    float rot = z * 1.5707963;
    float cR = cos(rot);
    float sR = sin(rot);
    vec2 pRot = mat2(cR, -sR, sR, cR) * uv;

    float d = abs(sdHexagon(pRot, size + bassKick * 0.08)) - 0.003;
    float beamGlow = bloomWidth / (d + bloomWidth);

    vec3 ringCol = mix(neonCyan.rgb, neonMagenta.rgb, fract(fi * 0.25 + hueShift));
    col += ringCol * beamGlow * alphaFade * 0.45;
  }

  vec2 laserUV = abs(uv);
  float laserFan = abs(laserUV.y - laserUV.x * 0.6);
  col += neonMagenta.rgb * (0.004 / (laserFan + 0.008)) * smoothstep(0.1, 0.8, r);

  col *= glowIntensity;
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
