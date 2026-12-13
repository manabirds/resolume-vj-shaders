/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 2.8, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "fresnelPower", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.5, "MAX": 6.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "specularBoost", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.6 },
    { "NAME": "chromeTint", "TYPE": "color", "DEFAULT": [0.85, 0.92, 1.0, 1.0] }
  ]
}*/
float liquidHeight(vec2 p, vec2 tCircle) {
  float h = 0.0;
  h += sin(p.x * 2.0 + tCircle.x * 1.5) * 0.5;
  h += cos(p.y * 2.2 + tCircle.y * 1.5) * 0.5;
  h += sin((p.x + p.y) * 3.0 + tCircle.x) * 0.25;
  h += cos(length(p) * 4.0 - tCircle.y * 2.0) * 0.2;
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  vec2 tCircle = vec2(cos(tLoop), sin(tLoop));
  
  vec2 p = uv * viscosity;
  float eps = 0.015;
  float hC = liquidHeight(p, tCircle);
  float hR = liquidHeight(p + vec2(eps, 0.0), tCircle);
  float hU = liquidHeight(p + vec2(0.0, eps), tCircle);
  
  vec3 n = normalize(vec3((hC - hR) / eps, (hC - hU) / eps, 1.0));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 ref = reflect(-viewDir, n);
  
  float fresnel = pow(1.0 - max(dot(n, viewDir), 0.0), fresnelPower);
  vec3 env = 0.5 + 0.5 * cos(6.2831 * (ref.y * 1.5 + hueShift + vec3(0.0, 0.33, 0.67)));
  
  vec3 lDir = normalize(vec3(tCircle, 0.8));
  float spec = pow(max(dot(reflect(-lDir, n), viewDir), 0.0), 32.0) * specularBoost;
  
  vec3 col = mix(vec3(0.08), env * chromeTint.rgb * 1.6, fresnel * 0.8 + 0.2);
  col += vec3(spec * 1.4);
  col *= smoothstep(1.3, 0.3, length(uv));
  
  col = col / (1.0 + col * 0.3);
  gl_FragColor = vec4(col, 1.0);
}
