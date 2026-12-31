/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Gliding through interconnected hollow chambers carved by a triply periodic gyroid shell, grazing rim illumination outlines thin curving walls suspended cleanly over deep black space.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 1.0, "MAX": 4.5 },
    { "NAME": "uThickness", "TYPE": "float", "DEFAULT": 0.12, "MIN": 0.04, "MAX": 0.32 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 0.65 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float gyroidSDF(vec3 p, float th) {
  return abs(dot(sin(p), cos(p.yzx))) - th;
}

vec3 calcNorm(vec3 p, float th) {
  vec2 e = vec2(0.003, 0.0);
  return normalize(vec3(
    gyroidSDF(p + e.xyy, th) - gyroidSDF(p - e.xyy, th),
    gyroidSDF(p + e.yxy, th) - gyroidSDF(p - e.yxy, th),
    gyroidSDF(p + e.yyx, th) - gyroidSDF(p - e.yyx, th)
  ));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float rCenter = length(uv);
  float mask = smoothstep(uCenterGap, uCenterGap + 0.12, rCenter);

  float bass = pow(clamp(max(audioBass, 0.0), 0.0, 1.0), 2.5) * uAudioGain;
  float med = pow(clamp(max(audioMed, 0.0), 0.0, 1.0), 2.5) * uAudioGain;
  float high = pow(clamp(max(audioHigh, 0.0), 0.0, 1.0), 2.5) * uAudioGain;

  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  vec3 ro = vec3(sin(tLoop) * 0.7, cos(tLoop * 0.5) * 0.5, tLoop * 1.5);
  vec3 rd = normalize(vec3(uv, 1.1 + sin(tLoop * 0.5) * 0.1));

  float th = (uThickness + bass * 0.05) * (0.8 + 0.2 * sin(tLoop * 2.0));
  float t = 0.0;
  float glowAccum = 0.0;
  vec3 hitP = vec3(0.0);
  bool hit = false;

  const int MAX_STEPS = 52;
  for (int i = 0; i < MAX_STEPS; i++) {
    vec3 p = (ro + rd * t) * uScale;
    p.xy += vec2(sin(p.z * 0.3 + med), cos(p.z * 0.3));
    float d = gyroidSDF(p, th) / uScale;
    glowAccum += exp(-d * 22.0) * (0.015 + high * 0.01);
    if (d < 0.002) {
      hit = true;
      hitP = p;
      break;
    }
    t += d * 0.65;
    if (t > 7.0) break;
  }

  vec3 col = vec3(0.0);
  if (hit) {
    vec3 N = calcNorm(hitP, th);
    float fresnel = pow(1.0 - abs(dot(rd, N)), 2.5);
    vec3 rimCol = 0.5 + 0.5 * cos(vec3(0.1, 0.55, 0.9) * 6.283 + hitP.z * 0.2 + hueShift * 6.283);
    col = rimCol * fresnel * 2.2 + rimCol * glowAccum * uGlow;
    col *= exp(-t * 0.35);
  } else {
    vec3 rimCol = 0.5 + 0.5 * cos(vec3(0.1, 0.55, 0.9) * 6.283 + tLoop + hueShift * 6.283);
    col = rimCol * glowAccum * uGlow * 0.8;
  }

  col *= mask;
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
