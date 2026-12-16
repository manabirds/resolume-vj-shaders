/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Futuristic Y2K Liquid Chrome Mercury Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "fluidViscosity", "TYPE": "float", "DEFAULT": 2.8, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.02, "MAX": 0.6 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "reflectionColor", "TYPE": "color", "DEFAULT": [0.95, 0.98, 1.0, 1.0] }
  ]
}*/
vec3 palette(float t) {
  return 0.5 + 0.5 * cos(6.2831853 * (vec3(1.0, 1.0, 1.0) * t + vec3(0.0, 0.33, 0.67)));
}

float fluidHeight(vec2 p, vec2 tCircle, float beat) {
  vec2 q = p;
  for (int i = 1; i <= 3; i++) {
    float fi = float(i);
    q += vec2(
      sin(q.y * 2.2 + tCircle.x * 1.5 + fi) / fi,
      cos(q.x * 2.2 + tCircle.y * 1.5 + fi) / fi
    );
  }
  return sin(q.x * 2.0 + beat) * cos(q.y * 2.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.35 + audioBass * 0.35;
  float loopProg = mod(TIME * speed * 0.5, 4.0) / 4.0;
  float t = loopProg * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));
  
  vec2 p = uv * fluidViscosity;
  
  // Analytical Normal from Heightfield
  float eps = 0.01;
  float hCenter = fluidHeight(p, tCircle, beat);
  float hRight = fluidHeight(p + vec2(eps, 0.0), tCircle, beat);
  float hUp = fluidHeight(p + vec2(0.0, eps), tCircle, beat);
  
  vec3 normal = normalize(vec3(-(hRight - hCenter) / eps, -(hUp - hCenter) / eps, 1.0));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 refl = reflect(-viewDir, normal);
  
  float fresnel = pow(1.0 - max(dot(viewDir, normal), 0.0), 3.0);
  
  // Studio reflection sphere map
  vec3 envLight = palette(refl.y * 0.5 + refl.x * 0.3 + hueShift);
  vec3 baseChrome = reflectionColor.rgb * (refl.z * 0.5 + 0.5);
  
  vec3 rainbowSheen = palette(dot(refl, vec3(0.5, 0.8, 0.3)) + t * 0.1);
  vec3 finalCol = mix(baseChrome, rainbowSheen, iridescence * fresnel);
  
  // Sharp specular glint
  vec3 lightDir = normalize(vec3(tCircle.x * 0.7, tCircle.y * 0.7, 0.8));
  float spec = pow(max(dot(refl, lightDir), 0.0), 1.0 / max(metallicRoughness, 0.02));
  finalCol += vec3(spec * 1.2);
  
  finalCol = finalCol / (finalCol + vec3(1.0)) * 1.35;
  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
