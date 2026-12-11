/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Futuristic Y2K Liquid Chrome & Mercury Ribbon Background",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "fluidScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "metalSmooth", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "iridescence", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.85, 0.95, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 pal(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.2831853 * (c * t + d));
}

float heightMap(vec2 p, float t) {
  float h = 0.0;
  vec2 q = p;
  for (int i = 1; i <= 3; i++) {
    float fi = float(i);
    h += (sin(q.x * 2.0 + t * fi * 0.4) + cos(q.y * 2.0 - t * fi * 0.3)) / fi;
    q = q * 1.6 + vec2(h * 0.4, -h * 0.3);
  }
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopTime = loopProg * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + 0.8 * audioBass);

  vec2 p = uv * fluidScale;
  float e = 0.015;
  float hC = heightMap(p, loopTime);
  float hR = heightMap(p + vec2(e, 0.0), loopTime);
  float hU = heightMap(p + vec2(0.0, e), loopTime);

  vec3 normal = normalize(vec3(-(hR - hC) / e, -(hU - hC) / e, metalSmooth));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 refl = reflect(-viewDir, normal);

  vec3 lightDir = normalize(vec3(cos(loopTime * 0.5), sin(loopTime * 0.5), 0.8));
  vec3 halfVec = normalize(lightDir + viewDir);
  float spec = pow(max(dot(normal, halfVec), 0.0), 40.0) * specularPower;
  float fresnel = pow(1.0 - max(dot(normal, viewDir), 0.0), 3.0);

  vec3 chromeEnv = vec3(0.5) + 0.5 * cos(refl * 3.14159265 + vec3(0.0, 1.0, 2.0));
  vec3 irisCol = pal(dot(refl, vec3(0.5)) + hueShift + beat * 0.2,
                     vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));

  vec3 baseChrome = mix(chromeEnv, irisCol, iridescence) * tintColor.rgb;
  vec3 col = baseChrome * 0.7 + spec * 1.2 + fresnel * irisCol * 0.8;
  col *= smoothstep(2.0, 0.2, length(uv));

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
