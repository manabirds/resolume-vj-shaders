/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.005, "MAX": 0.12 },
    { "NAME": "uCausticSharp", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "uAudioMed", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 voronoi(vec2 x, float t) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  vec2 mg, mr;
  float md = 8.0;
  for(int j = -1; j <= 1; j++) {
    for(int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      o = 0.5 + 0.4 * sin(t + 6.2831853 * o);
      vec2 r = g + o - f;
      float d = dot(r, r);
      if(d < md) {
        md = d;
        mr = r;
        mg = g;
      }
    }
  }
  return vec3(sqrt(md), mr);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = fract(TIME * uSpeed / 8.0) * 6.2831853;
  float med = pow(clamp(max(uAudioMed, audioMed), 0.0, 1.0), 2.0);

  vec2 st = uv * uScale;
  vec3 v = voronoi(st, tLoop);
  vec3 norm = normalize(vec3(-v.yz, 0.4));

  vec3 col = vec3(0.0);
  vec3 lightDir = normalize(vec3(cos(tLoop), sin(tLoop), 0.8));

  for(int c = 0; c < 3; c++) {
    float shift = (float(c) - 1.0) * uDispersion;
    vec3 vC = voronoi(st + norm.xy * shift, tLoop);
    float edge = smoothstep(0.02, 0.09, abs(vC.x - 0.5));
    float caustic = pow(1.0 - clamp(abs(vC.x - 0.25), 0.0, 1.0), uCausticSharp);
    col[c] = caustic * 1.5 + (1.0 - edge) * 0.8;
  }

  float spec = pow(max(dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0)), 0.0), 32.0);
  col += vec3(spec * 2.2) * (1.0 + med * 1.5);

  float vignette = smoothstep(1.2, 0.25, length(uv));
  col *= vignette;

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
