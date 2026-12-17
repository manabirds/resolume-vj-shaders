/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Chladni 2D Standing Wave Filaments for Layer 3 LED Overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define PI 3.14159265359

float chladni(vec2 p, float n, float m, float a, float b) {
  float term1 = a * sin(n * PI * p.x) * sin(m * PI * p.y);
  float term2 = b * sin(m * PI * p.x) * sin(n * PI * p.y);
  return term1 + term2;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;

  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float tLoop = loopProgress * 6.2831853;

  float a = cos(tLoop);
  float b = sin(tLoop);
  float n = uModeN + 0.3 * sin(tLoop * 2.0);
  float m = uModeM + 0.3 * cos(tLoop * 2.0);

  float eps = 0.002;
  float f0 = chladni(uv, n, m, a, b);
  float fx = chladni(uv + vec2(eps, 0.0), n, m, a, b);
  float fy = chladni(uv + vec2(0.0, eps), n, m, a, b);
  vec2 grad = vec2(fx - f0, fy - f0) / eps;
  float gradLen = max(length(grad), 0.0001);

  float dist = abs(f0) / gradLen;
  float audioBoost = pow(clamp(max(uAudioSub, audioBass), 0.0, 1.0), 2.5);
  float width = uLineWidth * (1.0 + audioBoost * 0.8);

  float beam = smoothstep(width, 0.0, dist);
  float glow = exp(-dist * 18.0 / width) * 0.75;
  float intensity = clamp(beam + glow, 0.0, 1.0);

  float plateMask = smoothstep(1.3 * uScale, 1.25 * uScale, length(uv));
  intensity *= plateMask;

  vec3 colA = vec3(0.08, 0.75, 1.0);
  vec3 colB = vec3(0.95, 0.35, 0.85);
  vec3 col = mix(colA, colB, 0.5 + 0.5 * sin(uv.x * 3.0 + tLoop)) * intensity;

  if (hueShift > 0.001) {
    float angle = hueShift * 6.2831853;
    mat3 rotMat = mat3(
      0.299, 0.587, 0.114,
      0.299, 0.587, 0.114,
      0.299, 0.587, 0.114
    ) + cos(angle) * mat3(
      0.701, -0.587, -0.114,
      -0.299, 0.413, -0.114,
      -0.300, -0.588, 0.886
    ) + sin(angle) * mat3(
      0.168, 0.330, -0.497,
      -0.328, 0.035, 0.292,
      1.250, -1.050, -0.203
    );
    col = clamp(rotMat * col, 0.0, 1.0);
  }

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(luma * 1.3, 0.0, 1.0);

  gl_FragColor = vec4(col, alpha);
}
