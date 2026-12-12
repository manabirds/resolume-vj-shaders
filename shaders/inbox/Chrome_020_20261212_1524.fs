/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Y2K Liquid Mercury Chrome Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "fluidScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "specularGloss", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
// Seamless time circular mapping helper
vec2 timeLoop(float t) {
  return vec2(cos(t), sin(t));
}

// Fast analytical domain warped noise heightfield
float heightField(vec2 p, vec2 tCirc) {
  vec2 q = vec2(sin(p.x * 1.5 + tCirc.x * 2.0), cos(p.y * 1.5 + tCirc.y * 2.0));
  vec2 r = vec2(cos(p.x + q.y * 2.0 + tCirc.y), sin(p.y + q.x * 2.0 + tCirc.x));
  float f = 0.5 * sin(dot(p + r * 1.4, vec2(1.2, 0.9))) +
            0.25 * cos(dot(p - q * 1.2, vec2(-0.8, 1.4))) +
            0.25 * sin(length(p + r * 0.5) * 3.0 + tCirc.x * 3.0);
  return f;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  // Perfectly seamless 8.0-second time loop
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;
  vec2 tCirc = timeLoop(t);

  vec2 p = uv * fluidScale;
  p += vec2(sin(t), cos(t)) * 0.25;

  // Audio responsiveness
  float hCenter = heightField(p, tCirc) * (1.0 + audioBass * 0.35);
  
  // Analytical 2.5D surface normal from height gradient
  float eps = 0.02;
  float hX = heightField(p + vec2(eps, 0.0), tCirc);
  float hY = heightField(p + vec2(0.0, eps), tCirc);
  vec3 n = normalize(vec3(-(hX - hCenter) / eps, -(hY - hCenter) / eps, 0.35 / (viscosity + 0.01)));

  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 refl = reflect(-viewDir, n);

  // Fresnel term
  float fresnel = pow(1.0 - max(dot(n, viewDir), 0.0), 3.5);

  // Studio HDR light reflections
  vec3 lightDir1 = normalize(vec3(cos(t), sin(t), 0.8));
  vec3 lightDir2 = normalize(vec3(-sin(t * 0.5), -cos(t * 0.5), 0.6));
  float spec1 = pow(max(dot(refl, lightDir1), 0.0), 64.0 * specularGloss);
  float spec2 = pow(max(dot(refl, lightDir2), 0.0), 32.0 * specularGloss);

  // Thin-film Iridescent sheen mapping
  float iriPhase = (dot(n.xy, vec2(1.0, 1.3)) * 2.5 + fresnel * 3.0 + loopProg * 6.2831853 + hueShift * 6.2831853);
  vec3 rainbow = 0.5 + 0.5 * cos(iriPhase + vec3(0.0, 2.094, 4.188));

  // Mercury base chrome gradient
  vec3 chrome = vec3(0.12, 0.14, 0.18);
  chrome += vec3(0.85, 0.90, 0.98) * spec1 * 1.5;
  chrome += vec3(0.70, 0.75, 0.82) * spec2 * 0.8;
  chrome = mix(chrome, rainbow, iridescence * (fresnel * 0.8 + 0.2));
  chrome += rainbow * fresnel * 0.9;

  // Vignette
  chrome *= smoothstep(1.3, 0.3, length(uv));

  gl_FragColor = vec4(clamp(chrome, 0.0, 1.0), 1.0);
}
