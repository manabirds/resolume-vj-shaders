/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "A tilted sea of mirror-bright liquid mercury rolls beneath an oblique camera, wrapping shimmering rainbow Fresnel reflections around slow viscous swells etched with fine treble ripples.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "rippleDetail", "TYPE": "float", "DEFAULT": 1.6, "MIN": 0.5, "MAX": 3.5 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "specularBoost", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float mercuryHeight(vec2 p, float t, float fine) {
  vec2 q = p * 1.3;
  float h = sin(q.x * 2.1 + t) * cos(q.y * 1.8 - t * 0.8);
  h += sin(q.x * 3.7 - q.y * 2.3 + t * 1.2) * 0.5;
  // Treble fine ripples
  h += sin(p.x * 9.0 * fine + p.y * 7.0 + t * 2.5) * 0.15;
  h += cos(p.x * 14.0 * fine - p.y * 12.0 - t * 3.1) * 0.08;
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;

  // Perspective tilted horizon projection
  float horizonY = uv.y + 0.22;
  float depth = 1.0 / max(abs(horizonY) + 0.18, 0.05);
  vec2 p = vec2(uv.x * depth * 0.8, depth * 0.5);

  float treble = 1.0 + pow(clamp(audioHigh, 0.0, 1.0), 2.0) * rippleDetail;

  // Analytical 2.5D normal
  vec2 eps = vec2(0.015, 0.0);
  float hc = mercuryHeight(p, t, treble);
  float hx = mercuryHeight(p + eps.xy, t, treble) - hc;
  float hy = mercuryHeight(p + eps.yx, t, treble) - hc;
  vec3 norm = normalize(vec3(-hx * 4.0 * viscosity, -hy * 4.0 * viscosity, 1.0));

  // View vector & reflection
  vec3 viewDir = normalize(vec3(uv.x, uv.y, 1.2));
  vec3 refl = reflect(-viewDir, norm);

  // Spherical metallic matcap reflection
  float envX = refl.x * 0.5 + 0.5;
  float envY = refl.y * 0.5 + 0.5;
  vec3 chromeLuma = vec3(pow(abs(sin(envX * 12.0 + envY * 6.0)), 6.0)) * 0.7;
  chromeLuma += pow(max(dot(refl, normalize(vec3(0.5, 0.7, 0.4))), 0.0), 36.0) * specularBoost;

  // Thin film rainbow fringe
  float fresnel = pow(1.0 - max(dot(viewDir, norm), 0.0), 2.5);
  vec3 rainbow = 0.5 + 0.5 * cos(6.2831853 * (fresnel * 1.8 + vec3(0.0, 0.33, 0.67) + hueShift));

  vec3 liquidMetal = vec3(0.65, 0.72, 0.82) * (0.35 + chromeLuma);
  vec3 col = mix(liquidMetal, liquidMetal * rainbow * 1.6, iridescence * fresnel);
  col += vec3(pow(chromeLuma.r, 2.0)) * 0.8;

  // Soft horizon sky atmospheric falloff
  float fog = smoothstep(0.0, 0.4, horizonY + 0.45);
  col *= fog;
  col = col / (1.0 + col);

  gl_FragColor = vec4(col, 1.0);
}
