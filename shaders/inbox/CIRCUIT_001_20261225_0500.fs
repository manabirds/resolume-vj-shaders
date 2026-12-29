/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Procedural PCB circuit trace network with synchronized data packets.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uTraceDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uPacketRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.6 },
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
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;

  vec2 gv = abs(uv);
  vec2 id = floor(gv * uTraceDensity);
  vec2 fv = fract(gv * uTraceDensity) - 0.5;

  float cellHash = fract(sin(id.x * 12.9898 + id.y * 78.233) * 43758.5453);
  float traceH = smoothstep(0.08, 0.0, abs(fv.y));
  float traceV = smoothstep(0.08, 0.0, abs(fv.x));
  float trace = max(traceH, traceV) * step(uCenterDim, length(uv));

  float bass = shapeAudio(uAudioLow);
  float packet = smoothstep(0.1, 0.0, abs(fv.x - sin(t * uPacketRate + cellHash * 6.28)));

  vec3 col = vec3(0.0);
  col += vec3(0.0, 0.7, 1.0) * trace * uGlow;
  col += vec3(1.0, 0.1, 0.8) * packet * (1.0 + bass * 3.0);

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
