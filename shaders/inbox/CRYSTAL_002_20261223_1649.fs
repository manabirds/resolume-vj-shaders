/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Faceted crystal refraction with prismatic diamond sparkles and chromatic dispersion.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash2(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }

vec3 facetNormal(vec2 p, float t) {
  vec2 id = floor(p);
  vec2 f = fract(p) - 0.5;
  float h1 = hash2(id);
  float h2 = hash2(id + vec2(13.0, 7.0));
  float ang = h1 * 6.2831853 + t * (h2 - 0.5) * 2.0;
  vec2 n2 = vec2(cos(ang), sin(ang)) * length(f);
  return normalize(vec3(n2, 0.4));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float highReact = shapeAudio(uAudioHigh) * 2.2 + pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4;

  mat2 rot = mat2(cos(loopT * 0.2), -sin(loopT * 0.2), sin(loopT * 0.2), cos(loopT * 0.2));
  vec2 p = rot * uv * uScale;
  p = abs(fract(p * 0.5) * 2.0 - 1.0) * uScale;

  vec3 lightDir = normalize(vec3(cos(loopT), sin(loopT), 1.2));
  vec3 nR = facetNormal(p + vec2(uDispersion, 0.0), loopT);
  vec3 nG = facetNormal(p, loopT);
  vec3 nB = facetNormal(p - vec2(uDispersion, 0.0), loopT);

  float diffR = max(dot(nR, lightDir), 0.0);
  float diffG = max(dot(nG, lightDir), 0.0);
  float diffB = max(dot(nB, lightDir), 0.0);

  float specR = pow(diffR, 24.0);
  float specG = pow(diffG, 24.0);
  float specB = pow(diffB, 24.0);

  vec3 colBase = mix(vec3(0.05, 0.12, 0.35), vec3(0.8, 0.1, 0.6), uv.y + 0.5);
  vec3 col = colBase * 0.5 + vec3(diffR * 0.2, diffG * 0.3, diffB * 0.4);

  vec3 sparkleCol = vec3(specR, specG, specB) * uSparkle * (2.0 + highReact * 2.5);
  col += sparkleCol;
  col += vec3(1.0) * pow(min(specR, min(specG, specB)), 2.0) * (1.5 + highReact);

  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
