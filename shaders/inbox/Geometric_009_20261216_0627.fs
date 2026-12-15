/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Sacred Geometry Mandala Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.1, 0.85, 1.0, 1.0] },
    { "NAME": "fringeColor", "TYPE": "color", "DEFAULT": [0.95, 0.2, 0.7, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float loopTheta = cycle * 6.2831853;
  float pulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + 0.5 * audioBass);

  float r = length(uv) + 0.0001;
  float a = atan(uv.y, uv.x);

  float z = (1.0 / (r * tunnelDepth)) - cycle * 4.0;
  float seg = 6.2831853 / floor(symmetry);
  float modA = abs(mod(a + loopTheta * 0.5, seg) - 0.5 * seg);
  vec2 polar = vec2(modA * r * 4.0, fract(z));

  float rings = abs(sin(polar.y * 3.1415926));
  float spokes = abs(sin(modA * symmetry * 1.5 + polar.y * 6.2831853));
  float lattice = min(rings, spokes);
  float pattern = smoothstep(0.12, 0.01, lattice);

  float centerFade = smoothstep(0.04, 0.25, r);
  float edgeFade = smoothstep(1.3, 0.4, r);
  float vignette = centerFade * edgeFade;

  vec3 colA = coreColor.rgb;
  vec3 colB = fringeColor.rgb;
  vec3 neon = mix(colA, colB, 0.5 + 0.5 * sin(polar.y * 12.56637 + loopTheta));
  neon *= (pattern * 1.2 + 0.25 * rings) * glowIntensity * (1.0 + pulse);

  vec3 finalColor = neon * vignette;
  finalColor = hsv2rgb(vec3(fract(hueShift + 0.6), 0.7, 1.0)) * finalColor.g * 0.2 + finalColor * 0.85;

  gl_FragColor = vec4(clamp(finalColor, 0.0, 1.0), 1.0);
}
