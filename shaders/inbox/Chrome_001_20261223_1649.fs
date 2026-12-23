/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Futuristic Y2K liquid chrome and mercury ribbon background",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uGloss", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float heightField(vec2 p, vec2 tCirc) {
  float h = sin(p.x * 1.3 + tCirc.x) * cos(p.y * 1.3 + tCirc.y);
  vec2 warp = vec2(sin(p.y * 2.0 + tCirc.y), cos(p.x * 2.0 + tCirc.x));
  p += warp * 0.45;
  h += sin(p.x * 2.5 - tCirc.y * 1.5) * sin(p.y * 2.5 + tCirc.x * 1.5) * 0.5;
  return h;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  vec2 tCirc = vec2(cos(t), sin(t));
  vec2 p = uv * uScale;

  float eps = 0.008;
  float hC = heightField(p, tCirc);
  float hR = heightField(p + vec2(eps, 0.0), tCirc);
  float hU = heightField(p + vec2(0.0, eps), tCirc);

  vec3 norm = normalize(vec3((hC - hR) / eps, (hC - hU) / eps, 0.35));
  vec3 view = vec3(0.0, 0.0, 1.0);
  vec3 ref = reflect(-view, norm);

  float fresnel = pow(1.0 - max(dot(norm, view), 0.0), 3.0);
  float pulse = shapeAudio(uAudioLow) * 0.8;

  vec3 envLight = 0.5 + 0.5 * cos(ref.xyx * 3.5 + vec3(0.0, 2.0, 4.0) + tCirc.x * 0.5);
  vec3 rainbow = 0.5 + 0.5 * cos(fresnel * 12.0 + vec3(0.0, 1.5, 3.0));

  vec3 col = mix(envLight, rainbow, uIridescence * 0.6) * uGloss;
  col += vec3(pow(max(ref.z, 0.0), 24.0)) * 1.4;
  col *= smoothstep(-0.85, 0.4, hC + pulse);
  col = col / (col + vec3(0.8));

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
