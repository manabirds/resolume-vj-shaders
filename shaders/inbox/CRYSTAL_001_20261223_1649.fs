/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Prismatic faceted crystal gem refraction",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

vec2 triFold(vec2 p) {
  const vec2 k = vec2(0.8660254, 0.5);
  p.x = abs(p.x);
  p -= 2.0 * min(0.0, dot(p, k)) * k;
  return p;
}

float facetPattern(vec2 p, vec2 tCirc) {
  p = triFold(p);
  p += tCirc * 0.35;
  vec2 id = floor(p);
  vec2 gv = fract(p) - 0.5;
  float d1 = abs(gv.x) + abs(gv.y);
  float d2 = max(abs(gv.x), abs(gv.y));
  float h = fract(sin(dot(id, vec2(41.1, 78.9))) * 43758.5453);
  return mix(d1, d2, sin(h * 6.28 + tCirc.x) * 0.5 + 0.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  vec2 tCirc = vec2(cos(t), sin(t));

  mat2 rot = mat2(cos(t * 0.3), -sin(t * 0.3), sin(t * 0.3), cos(t * 0.3));
  vec2 p = rot * uv * uScale;

  float fR = facetPattern(p * (1.0 - uDispersion), tCirc);
  float fG = facetPattern(p, tCirc);
  float fB = facetPattern(p * (1.0 + uDispersion), tCirc);

  vec3 facet = vec3(fR, fG, fB);
  vec3 edges = 1.0 - smoothstep(0.42, 0.48, facet);

  vec3 norm = normalize(vec3(facet.x - 0.5, facet.y - 0.5, 0.35));
  vec3 lightDir = normalize(vec3(tCirc.x, tCirc.y, 0.8));
  float spec = pow(max(dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0)), 0.0), 32.0) * uSparkle;
  spec += shapeAudio(uAudioHigh) * 2.5;

  vec3 base = vec3(0.04, 0.12, 0.35) * (1.0 - length(uv) * 0.6);
  vec3 col = base + edges * vec3(0.1, 0.85, 1.0) * 0.8 + vec3(spec) * vec3(1.0, 0.8, 1.0);
  col += vec3(0.9, 0.2, 0.8) * pow(edges.y, 3.0) * 0.7;
  col = col / (col + vec3(1.0));

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
