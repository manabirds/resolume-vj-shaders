/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Tech Polar Radar Sweep [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "uSweepFade", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uBlipCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 0.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash11(float p) {
  return fract(sin(p * 127.1) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float sweepAng = loopProgress * 6.2831853;
  float hiKick = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  vec3 col = vec3(0.0);
  float maxR = 0.45;

  if (r < maxR) {
    float ringFrac = abs(fract(r * uRings / maxR) - 0.5) * 2.0;
    float ringLine = smoothstep(0.08, 0.0, 1.0 - ringFrac);
    col += vec3(0.0, 0.4, 0.6) * ringLine * 0.4;

    float chX = smoothstep(0.002, 0.0, abs(uv.x));
    float chY = smoothstep(0.002, 0.0, abs(uv.y));
    col += vec3(0.0, 0.6, 0.8) * (chX + chY) * 0.4;

    float angDiff = mod(sweepAng - theta, 6.2831853);
    float sweepTrail = exp(-angDiff * uSweepFade) * 0.65;
    float beam = smoothstep(0.03, 0.0, angDiff);
    col += vec3(0.0, 0.95, 1.0) * (sweepTrail + beam * 1.5);

    int blips = int(uBlipCount);
    for (int i = 0; i < 8; i++) {
      if (i >= blips) break;
      float fi = float(i);
      float bDist = (0.15 + hash11(fi * 3.1) * 0.28);
      float bAng = hash11(fi * 7.7) * 6.2831853;
      vec2 bPos = vec2(cos(bAng), sin(bAng)) * bDist;

      float dBlip = length(uv - bPos);
      float diff = mod(sweepAng - bAng, 6.2831853);
      float intensity = exp(-diff * 3.5) * (1.0 + hiKick * 2.5);
      float bDot = smoothstep(0.012, 0.0, dBlip);
      float bRing = smoothstep(0.004, 0.0, abs(dBlip - 0.018));
      col += vec3(1.0, 0.9, 0.3) * (bDot * 2.0 + bRing) * intensity;
    }
  }

  float bound = abs(r - maxR);
  col += vec3(0.0, 0.8, 1.0) * smoothstep(0.004, 0.0, bound);
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
