/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A suspended vertical totem of motorized LED halo rings tilts sequentially in fluid wave-front choreography, flashing crisp DMX pixel blocks cleanly against pure black stage void.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uTiltAmp", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "uSegCount", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 48.0 },
    { "NAME": "uChaseSpeed", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= uScale;

  float beatKick = shapeAudio(uAudioLow) * 1.5;
  vec3 accumColor = vec3(0.0);
  const int NUM_RINGS = 7;

  for (int i = 0; i < NUM_RINGS; i++) {
    float fi = float(i);
    float yCenter = (fi - 3.0) * 0.16;
    float tiltWave = sin(TIME * uSpeed + fi * 0.6) * uTiltAmp;

    // Project 3D tilted ring coordinates to 2D
    vec2 pRing = uv - vec2(0.0, yCenter);
    pRing.y /= max(abs(tiltWave), 0.08);
    float r = length(pRing);
    float ang = atan(pRing.y, pRing.x);

    // Ellipse ring SDF
    float dRing = abs(r - 0.48);
    float ringLine = exp(-dRing * 50.0);

    // DMX Pixel segmentation helper
    float normAng = (ang + 3.14159265) / 6.2831853;
    float cellId = floor(normAng * uSegCount);
    float cellHash = fract(sin(cellId * 127.1 + fi * 31.7) * 43758.5453);
    float chase = fract(TIME * uChaseSpeed * 0.3 + fi * 0.15 + normAng);
    float dmxGating = step(0.4, fract(chase + cellHash * 0.2));

    // Depth brightness attenuation
    float depthFade = 0.7 + 0.3 * cos(ang);
    vec3 colCyan = vec3(0.08, 0.85, 1.0);
    vec3 colSapphire = vec3(0.2, 0.35, 1.0);
    vec3 colWhite = vec3(0.95, 0.98, 1.0);

    vec3 ringCol = mix(colSapphire, colCyan, dmxGating) * ringLine * depthFade;
    ringCol += colWhite * ringLine * dmxGating * beatKick * 0.8;
    accumColor += ringCol;
  }

  accumColor *= uGlow;
  accumColor = accumColor / (1.0 + accumColor);

  float luma = max(accumColor.r, max(accumColor.g, accumColor.b));
  accumColor *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(accumColor.r, max(accumColor.g, accumColor.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(accumColor, alpha);
}
