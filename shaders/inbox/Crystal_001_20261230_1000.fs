/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Razor-edged polygonal crystal facets tilt slowly across the full frame, splitting grazing light beams through Cauchy dispersion into dazzling prismatic caustics and pinpoint diamond glints.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.5, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.005, "MAX": 0.12 },
    { "NAME": "uRoughness", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.9 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uLightAngle", "TYPE": "float", "DEFAULT": 0.78, "MIN": 0.0, "MAX": 6.2831853 }
  ]
}*/
vec3 voronoiNormal(vec2 p, float t) {
  vec2 n = floor(p), f = fract(p);
  vec2 mg, mr;
  float md = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = fract(sin(vec2(dot(n + g, vec2(127.1, 311.7)), dot(n + g, vec2(269.5, 183.3)))) * 43758.5453);
      o = 0.5 + 0.4 * sin(t + 6.2831853 * o);
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < md) {
        md = d;
        mr = r;
        mg = g;
      }
    }
  }
  return normalize(vec3(-mr.x, -mr.y, 0.4));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float highPulse = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5);
  vec2 p = uv * uScale;
  vec3 norm = voronoiNormal(p, t);
  vec3 lightDir = normalize(vec3(cos(uLightAngle + t * 0.3), sin(uLightAngle + t * 0.3), 0.65));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  float diff = max(dot(norm, lightDir), 0.0);
  vec3 col = vec3(0.0);
  float cauchy[3];
  cauchy[0] = -uDispersion;
  cauchy[1] = 0.0;
  cauchy[2] = uDispersion;
  for (int c = 0; c < 3; c++) {
    vec3 refr = refract(viewDir, norm, 0.7 + cauchy[c]);
    float caustic = pow(clamp(dot(refr, lightDir), 0.0, 1.0), 32.0);
    col[c] = caustic * 2.2 + diff * 0.4;
  }
  vec3 halfV = normalize(lightDir + viewDir);
  float spec = pow(max(dot(norm, halfV), 0.0), 64.0 / uRoughness);
  col += vec3(1.0, 0.95, 0.9) * (spec * (1.5 + highPulse * 2.0));
  vec3 gemTone = mix(vec3(0.05, 0.35, 0.8), vec3(0.5, 0.1, 0.7), sin(t + p.x) * 0.5 + 0.5);
  col = col * gemTone + col * 0.4;
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
