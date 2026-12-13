/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Futuristic Y2K Liquid Chrome & Mercury Slime visual",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "waveScale", "TYPE": "float", "DEFAULT": 2.8, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "fresnelPower", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.00, 0.33, 0.67);
  return a + b * cos(6.2831853 * (c * t + d));
}

float chromeHeight(vec2 p, vec2 tCircle, float beat) {
  vec2 q = p * waveScale;
  // Domain warped continuous trigonometric layers mapped to circle
  float f = sin(q.x + tCircle.x) * cos(q.y + tCircle.y);
  q += vec2(f, -f) * (0.8 * viscosity);
  float g = sin(q.y * 1.5 - tCircle.y * 1.2) * cos(q.x * 1.5 + tCircle.x * 1.2);
  q += vec2(g, f) * 0.5;
  float h = sin(q.x * 2.0 + tCircle.x * 1.5 + beat) * cos(q.y * 2.0 + tCircle.y * 1.5);
  return (f + g + h) * 0.333;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loop = mod(TIME * speed, 8.0) / 8.0;
  float t = loop * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + audioBass * 0.4);
  
  // Analytical 2.5D normal from height gradient
  float eps = 0.008;
  float hC = chromeHeight(uv, tCircle, beat);
  float hR = chromeHeight(uv + vec2(eps, 0.0), tCircle, beat);
  float hU = chromeHeight(uv + vec2(0.0, eps), tCircle, beat);
  
  vec3 n = normalize(vec3((hR - hC) / eps, (hU - hC) / eps, 0.35));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  
  // Environment reflection vector
  vec3 refVec = reflect(-viewDir, n);
  
  // Spherical Studio Lighting environment
  float studioLight = pow(clamp(dot(refVec, normalize(vec3(0.5, 0.8, 0.7))), 0.0, 1.0), 32.0);
  float rimLight = pow(clamp(dot(refVec, normalize(vec3(-0.7, -0.4, 0.5))), 0.0, 1.0), 16.0);
  
  // Fresnel term
  float fresnel = pow(1.0 - max(dot(n, viewDir), 0.0), fresnelPower);
  
  // Thin-film iridescent rainbow sheen
  float iriParam = fract(n.z * 1.8 + hC * 0.8 + hueShift + TIME * 0.05);
  vec3 rainbow = palette(iriParam) * iridescence;
  
  // Pure liquid silver base
  vec3 silver = vec3(0.78, 0.82, 0.88) * (refVec.y * 0.4 + 0.6);
  
  vec3 col = silver + rainbow * 0.6;
  col += vec3(1.0, 0.98, 0.95) * studioLight * 1.8;
  col += vec3(0.6, 0.85, 1.0) * rimLight * 1.2;
  col += fresnel * vec3(0.9, 0.95, 1.0) * 0.8;
  
  // Edge vignette & deep depth
  col *= smoothstep(1.3, 0.2, length(uv));
  col = col / (1.0 + col * 0.3);
  
  gl_FragColor = vec4(col, 1.0);
}
