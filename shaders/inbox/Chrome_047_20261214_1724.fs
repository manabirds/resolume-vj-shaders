/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Y2K Liquid Chrome Mercury Ribbon",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "fluidScale", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "distortion", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "rainbowSheen", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "specularBoost", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float waveField(vec2 p, float t) {
  vec2 sc = vec2(cos(t), sin(t));
  vec2 p1 = p * fluidScale + sc * 0.8;
  vec2 p2 = p * (fluidScale * 1.5) - sc.yx * 0.6;
  float v = sin(p1.x + sin(p1.y * 1.3 + distortion * sin(p2.x + t)));
  v += cos(p2.y + sin(p1.y + p2.x * 1.1) + audioBass * 0.4);
  v += sin(length(p) * 4.0 - t * 2.0) * 0.5;
  return v * 0.333;
}

vec3 rainbow(float t) {
  return 0.5 + 0.5 * cos(6.2831853 * (vec3(1.0, 0.7, 0.4) * t + vec3(0.0, 0.33, 0.67)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;

  vec2 eps = vec2(0.005, 0.0);
  float h0 = waveField(uv, t);
  float hx = waveField(uv + eps.xy, t);
  float hy = waveField(uv + eps.yx, t);
  vec3 n = normalize(vec3(-(hx - h0) / eps.x, -(hy - h0) / eps.x, 0.35));

  vec3 vDir = vec3(0.0, 0.0, 1.0);
  vec3 lDir = normalize(vec3(cos(t * 0.7), sin(t * 0.7), 0.8));
  vec3 refl = reflect(-vDir, n);

  float fresnel = pow(1.0 - max(dot(n, vDir), 0.0), 3.0);
  vec3 spec = vec3(1.0) * pow(max(dot(refl, lDir), 0.0), 40.0) * specularBoost;

  float envCoord = refl.y * 0.5 + 0.5;
  vec3 envCol = mix(vec3(0.03, 0.04, 0.07), vec3(0.9, 0.95, 1.0), smoothstep(0.3, 0.7, envCoord));
  vec3 irid = rainbow(refl.x * 1.5 + refl.y * 0.5 + hueShift) * rainbowSheen;

  vec3 finalCol = mix(envCol, irid, fresnel * 0.75) + spec + fresnel * 0.4;
  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
