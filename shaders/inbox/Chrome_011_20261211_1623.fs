/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "liquidDistort", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 4.0 },
    { "NAME": "reflectionGloss", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "rimPower", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }
  ]
}*/
vec3 rainbow(float t) {
  return 0.5 + 0.5 * cos(6.2831853 * (vec3(1.0, 1.0, 1.0) * t + vec3(0.0, 0.33, 0.67)));
}

float heightMap(vec2 p, vec2 tCirc) {
  float h = sin(p.x * 3.0 + tCirc.x) * cos(p.y * 3.0 + tCirc.y);
  vec2 w = vec2(sin(p.y * 4.0 - tCirc.y), cos(p.x * 4.0 + tCirc.x));
  h += 0.5 * sin((p.x + w.x) * 5.0) * cos((p.y + w.y) * 5.0);
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + 0.8 * audioBass);
  
  vec2 tCirc = vec2(cos(t), sin(t)) * liquidDistort;
  vec2 p = uv * (3.0 + beat * 0.4);
  
  // Analytical 2.5D surface normal from finite height differences
  vec2 eps = vec2(0.005, 0.0);
  float hC = heightMap(p, tCirc);
  float hR = heightMap(p + eps.xy, tCirc);
  float hU = heightMap(p + eps.yx, tCirc);
  vec3 N = normalize(vec3(-(hR - hC) / eps.x, -(hU - hC) / eps.x, 0.45));
  
  vec3 V = vec3(0.0, 0.0, 1.0);
  vec3 R = reflect(-V, N);
  
  // Spherical Chrome Studio Environment Reflection
  vec2 envUV = R.xy * 0.5 + 0.5;
  float stripes = sin(envUV.y * 18.0 + envUV.x * 8.0);
  vec3 chrome = vec3(smoothstep(-0.2, 0.8, stripes) * 0.7 + 0.3);
  
  // Fresnel & Rainbow Iridescence (thin-film interference)
  float fresnel = pow(1.0 - max(dot(N, V), 0.0), rimPower);
  vec3 irisCol = rainbow(dot(N, vec3(0.707, 0.707, 0.0)) * 1.5 + hueShift);
  
  vec3 col = chrome * reflectionGloss;
  col = mix(col, irisCol, fresnel * iridescence);
  col += vec3(1.0) * pow(fresnel, 3.0) * 1.2; // Specular rim
  
  // Contrast & vignette
  col = col * smoothstep(1.3, 0.25, length(uv));
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
