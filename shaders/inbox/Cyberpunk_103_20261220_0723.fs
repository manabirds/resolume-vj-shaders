/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] EDM Stage Neon Gate & Concert Lasers",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uLaserWidth", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.08 },
    { "NAME": "uGlowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "uAudioKick", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdHex(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float beat = pow(clamp(uAudioKick + audioBass, 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);
  float zTravel = loopProg * 4.0;

  for (int i = 0; i < 8; i++) {
    float fi = float(i);
    float z = mod(fi * 0.5 - zTravel, 4.0) + 0.15;
    float pScale = 1.0 / z;
    vec2 p2d = uv * pScale;
    float d = abs(sdHex(p2d, 0.95)) - uLaserWidth * pScale;
    float beam = exp(-max(d, 0.0) * 22.0) * (0.8 / (z * 0.7 + 0.3));
    vec3 gateCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.05, 0.55), fract(fi * 0.25 + hueShift));
    col += gateCol * beam;
  }

  vec2 absUV = vec2(abs(uv.x), uv.y);
  for (int j = 0; j < 4; j++) {
    float fj = float(j);
    float slope = 0.4 + fj * 0.3;
    float lDist = abs(absUV.y - absUV.x * slope - sin(loopProg * 6.283 + fj) * 0.15);
    float fan = exp(-lDist * 35.0) * (0.4 + beat * 0.5);
    col += vec3(0.1, 0.7, 1.0) * fan;
  }

  col *= uGlowIntensity * (1.0 + beat * 0.8);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.07, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
