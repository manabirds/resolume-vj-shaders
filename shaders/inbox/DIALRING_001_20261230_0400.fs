/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Fine-toothed digital gauge rings rotate counter-currently around an immaculate black logo zone.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.35, "MAX": 0.8 },
    { "NAME": "uRingCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 36.0, "MIN": 12.0, "MAX": 72.0 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  if (r < uCenterGap) {
    gl_FragColor = vec4(0.0);
    return;
  }

  float t = mod(TIME * speed * 0.2, 8.0) / 8.0 * 6.2831853 * uDirection;
  float bass = shapeAudio(audioBass + uAudioLow);
  float high = shapeAudio(audioHigh + uAudioHigh);

  vec3 col = vec3(0.0);
  float ringTotal = floor(uRingCount);

  for (int i = 0; i < 12; i++) {
    if (float(i) >= ringTotal) continue;
    float fi = float(i);
    float radius = uCenterGap + 0.06 + fi * 0.05;
    float dist = abs(r - radius);
    
    float dir = (mod(fi, 2.0) == 0.0) ? 1.0 : -1.0;
    float rotTheta = theta + t * dir * (1.0 + fi * 0.1) + bass * 0.2;
    float tick = abs(fract(rotTheta * uTickDensity / 6.2831853 + 0.5) - 0.5);
    float tickMask = smoothstep(0.05, 0.15, tick);
    
    float ringIntensity = smoothstep(0.012, 0.0, dist) * (0.5 + 0.5 * tickMask);
    
    vec3 ringCol = mix(
      vec3(0.05, 0.6, 1.0),
      vec3(0.9, 0.95, 1.0),
      sin(fi + theta * 2.0 + t) * 0.5 + 0.5
    );
    
    col += ringCol * ringIntensity * (1.0 + high * 1.5);
  }

  col *= uGlow;
  col = col / (1.0 + col);

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
