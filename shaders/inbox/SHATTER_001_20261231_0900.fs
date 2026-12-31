/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-sharp luminous fracture veins radiate outward along crisp Voronoi cell seams while every enclosed glass shard stays completely pitch-black and transparent.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.5, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "uCrackWidth", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.01, "MAX": 0.09 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float voronoiEdgeField(vec2 p, float t) {
  vec2 n = floor(p);
  vec2 f = fract(p);
  float d1 = 8.0, d2 = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = fract(sin(vec2(dot(n + g, vec2(127.1, 311.7)), dot(n + g, vec2(269.5, 183.3)))) * 43758.5453);
      o = 0.5 + 0.4 * sin(t + 6.2831853 * o);
      float d = length(g + o - f);
      if (d < d1) {
        d2 = d1;
        d1 = d;
      } else if (d < d2) {
        d2 = d;
      }
    }
  }
  return d2 - d1;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);

  float bass = pow(clamp(max(audioBass, 0.0), 0.0, 1.0), 2.5) * uAudioGain;
  float high = pow(clamp(max(audioHigh, 0.0), 0.0, 1.0), 2.5) * uAudioGain;

  vec2 warpUV = uv * (1.0 + 0.25 * log(max(r, 0.05)));
  float edge = voronoiEdgeField(warpUV * uScale, tLoop * 0.5);

  float shock = sin(r * 20.0 - tLoop * 4.0) * 0.5 + 0.5;
  float crack = smoothstep(uCrackWidth * (1.0 + bass * 0.5), 0.0, edge);
  float crackCore = smoothstep(uCrackWidth * 0.35, 0.0, edge);

  vec3 veinCol = 0.5 + 0.5 * cos(vec3(0.0, 0.3, 0.6) * 6.283 + r * 3.0 + hueShift * 6.283);
  vec3 col = (veinCol * crack * 1.8 + vec3(1.0) * crackCore * 2.5) * (0.8 + shock * 0.5 + bass * 0.8) * uGlow;
  col.r += high * crack * 0.4;

  col *= smoothstep(0.9, 0.55, r);
  col = acesApprox(col);

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
