/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Futuristic Y2K Liquid Chrome & Mercury Slime Flow",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "flowScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "chromaIridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "specularGloss", "TYPE": "float", "DEFAULT": 32.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "fresnelRim", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.0 }
  ]
}*/
float waveHeight(vec2 p, float tLoop) {
  vec2 tCircle = vec2(cos(tLoop), sin(tLoop)) * 0.5;
  // Domain-warped sine flow for liquid surface
  vec2 q = vec2(sin(p.x + tCircle.x), cos(p.y + tCircle.y));
  vec2 r = vec2(sin(p.x * 2.1 + q.y * 1.5), cos(p.y * 2.1 + q.x * 1.5));
  return sin(p.x * 1.2 + r.x * 1.8 + tCircle.y) * cos(p.y * 1.2 + r.y * 1.8 + tCircle.x);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 p = uv * flowScale;

  // Analytical height gradient for 2.5D normal mapping
  float eps = 0.015;
  float hCenter = waveHeight(p, tLoop);
  float hX = waveHeight(p + vec2(eps, 0.0), tLoop);
  float hY = waveHeight(p + vec2(0.0, eps), tLoop);
  vec3 n = normalize(vec3((hCenter - hX) / eps, (hCenter - hY) / eps, 0.35));

  // Moving environment reflection vector
  vec3 view = vec3(0.0, 0.0, 1.0);
  vec3 ref = reflect(-view, n);

  // Iridescent thin-film interference sheen
  float fresnel = pow(1.0 - max(dot(n, view), 0.0), 3.0) * fresnelRim;
  vec3 iriColor = 0.5 + 0.5 * cos(6.2831853 * (n.xyx * 0.8 + vec3(0.0, 0.33, 0.67) + hueShift));

  // Spherical metallic studio highlight
  vec3 lightDir = normalize(vec3(cos(tLoop * 0.5), sin(tLoop * 0.5), 0.8));
  float spec = pow(max(dot(ref, lightDir), 0.0), specularGloss);

  // Liquid silver chrome base
  vec3 chrome = mix(vec3(0.04, 0.05, 0.07), vec3(0.85, 0.88, 0.95), clamp(ref.y * 0.5 + 0.5, 0.0, 1.0));
  chrome += spec * vec3(1.2, 1.2, 1.4);
  chrome += iriColor * chromaIridescence * (fresnel + 0.2);

  // Vignette for clean Layer 2 background seating
  float vig = 1.0 - smoothstep(0.7, 1.4, length(uv));
  chrome *= vig;

  gl_FragColor = vec4(clamp(chrome, 0.0, 1.0), 1.0);
}
