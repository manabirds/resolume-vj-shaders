/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A gossamer horizontal ribbon of razor-fine platinum, ice-cyan, and sapphire silk filaments glides smoothly across stark blackness, separating momentarily at rolling harmonic knots before reconverging cleanly.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.02, "MAX": 0.45 },
    { "NAME": "uPhaseSpread", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 3.2, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float aspect = RENDERSIZE.x / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816339; // 8-second seamless loop
  
  float aLow = shapeAudio(uAudioLow);
  float aMid = shapeAudio(uAudioMid);
  float amp = (uWaveAmp + aLow * 0.15) * uScale;
  
  vec3 col = vec3(0.0);
  const int NUM_THREADS = 16;
  
  for (int i = 0; i < NUM_THREADS; i++) {
    float fi = float(i);
    float pOffset = fi * uPhaseSpread;
    float node = sin(uv.x * 2.5 + t * 0.5 + fi * 0.2);
    float yCurve = sin(uv.x * uTwist + t + pOffset) * amp * (0.6 + 0.4 * node);
    yCurve += cos(uv.x * (uTwist * 1.6) - t * 0.8 + pOffset * 0.5) * (amp * 0.35);
    
    float d = abs(uv.y - yCurve);
    float aaWidth = max(fwidth(d), 0.001);
    float core = smoothstep(aaWidth * 1.5, 0.0, d);
    float glow = exp(-d * (50.0 / uScale)) * uGlow;
    
    vec3 threadCol = mix(vec3(0.15, 0.45, 1.0), vec3(0.65, 0.95, 1.0), float(i % 3) * 0.5);
    if (i % 4 == 0) threadCol = vec3(0.95, 0.98, 1.0); // platinum
    
    col += (threadCol * core * 1.8 + threadCol * glow * 0.8) * (1.0 + aMid * 1.2);
  }
  
  float sideFade = smoothstep(aspect * 0.5, aspect * 0.5 - 0.2, abs(uv.x));
  col *= sideFade;
  col = col / (1.0 + col); // soft tonemap
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
