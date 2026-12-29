/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "POINCARE: Hyperbolic Poincare disk tessellation projected in 3D perspective with circle-inversion folding, depth-attenuated luminous rails, vertex dwell hotspots, and center-safe logo mask. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.08 },
    { "NAME": "uRimFade", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.02, "MAX": 0.4 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.68 }
  ]
}*/
float shapedFft(float v) {
  return pow(clamp(v, 0.0, 1.0), 2.5);
}

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

vec2 invertCircle(vec2 p, vec2 c, float r2, inout float scaleAcc) {
  vec2 d = p - c;
  float dd = max(dot(d, d), 1e-5);
  float k = r2 / dd;
  scaleAcc *= k;
  return c + d * k;
}

float layer3Alpha(inout vec3 col) {
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  return clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loop8 = TIME * 0.78539816339;
  float tMotion = TIME * uSpeed;

  float bass = shapedFft(audioBass) * uAudioGain;
  float med = shapedFft(audioMed) * uAudioGain;
  float high = shapedFft(audioHigh) * uAudioGain;

  float gap = max(uCenterGap, 0.35);
  float centerMask = smoothstep(gap - 0.025, gap + 0.06, length(uv));

  vec3 ray = normalize(vec3(uv, 1.35));
  float tilt = 0.34 * sin(loop8) + 0.12 * bass;
  float yaw = loop8 * 0.5 + tMotion * 0.25 + med * 0.35;
  ray.yz = rot2(tilt) * ray.yz;
  ray.xy = rot2(yaw) * ray.xy;

  float tPlane = 1.35 / max(ray.z, 0.32);
  vec2 pPlane = ray.xy * tPlane;
  float depthAtten = clamp(1.25 - 0.28 * (tPlane - 1.0), 0.35, 1.15);

  vec2 z = pPlane / max(uScale * (1.0 + 0.08 * bass), 0.1);
  float diskR = length(z);
  float diskMask = smoothstep(1.0, 1.0 - max(uRimFade, 0.02), diskR);

  vec2 n1 = vec2(0.0, 1.0);
  float wedgeAng = 3.14159265359 / 7.0;
  vec2 n2 = vec2(sin(wedgeAng), -cos(wedgeAng));
  vec2 cCircle = vec2(1.26, 0.0);
  float r2Circle = 0.5876;

  float scaleAcc = 1.0;
  float folds = 0.0;
  const int FOLD_ITERS = 20;

  for (int i = 0; i < FOLD_ITERS; i++) {
    z.y = abs(z.y);
    float dN2 = dot(z, n2);
    if (dN2 < 0.0) {
      z -= 2.0 * dN2 * n2;
      folds += 1.0;
    }
    vec2 dc = z - cCircle;
    if (dot(dc, dc) < r2Circle) {
      z = invertCircle(z, cCircle, r2Circle, scaleAcc);
      folds += 1.0;
    }
  }

  float dEdgeA = abs(length(z - cCircle) - sqrt(r2Circle)) / max(scaleAcc, 1e-3);
  float dEdgeB = abs(z.y) / max(scaleAcc, 1e-3);
  float dEdgeC = abs(dot(z, n2)) / max(scaleAcc, 1e-3);
  float dGeo = min(dEdgeA, min(dEdgeB, dEdgeC));

  float aa = max(fwidth(dGeo), 0.0014);
  float lineCore = smoothstep(uLineWidth * 0.5 + aa, 0.0, dGeo);
  float lineHalo = exp(-dGeo / max(uLineWidth * 1.4, 0.004)) * 0.4 * uGlow;

  float dVertex = length(z - vec2(0.5, 0.0)) / max(scaleAcc, 1e-3);
  float vertexHot = exp(-dVertex * 45.0) * (0.45 + 1.2 * high);

  float pulseWave = pow(max(0.5 + 0.5 * cos(folds * 0.9 - loop8 * 4.0 - tMotion * 2.0 - med * 3.0), 0.0), 3.0);
  float rimShimmer = smoothstep(1.0 - uRimFade * 1.2, 1.0 - uRimFade * 0.35, diskR) * (0.35 + 0.9 * high);

  vec3 colA = vec3(0.08, 0.85, 0.95);
  vec3 colB = vec3(0.45, 0.25, 1.0);
  vec3 colC = vec3(1.0, 0.65, 0.25);
  vec3 geoCol = mix(colA, colB, clamp(folds * 0.07, 0.0, 1.0));
  geoCol = mix(geoCol, colC, pulseWave * 0.75);

  vec3 col = geoCol * (lineCore + lineHalo) * (0.45 + 0.85 * pulseWave) * depthAtten;
  col += vec3(0.85, 0.95, 1.0) * vertexHot * depthAtten;
  col += vec3(0.35, 0.75, 1.0) * rimShimmer * (0.3 + 0.6 * lineCore);
  col *= diskMask * centerMask;

  col = (1.0 - exp(-col * 1.3));
  float alpha = layer3Alpha(col);
  gl_FragColor = vec4(col, alpha);
}
