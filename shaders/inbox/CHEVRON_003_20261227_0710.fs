/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Bilateral mirrored V-shaped geometric chevron laser frames with stepped arches, vertical edge-sweep pulses, and center logo safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSlope", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.3, "MAX": 3.0 },
    { "NAME": "uSpacing", "TYPE": "float", "DEFAULT": 4.5, "MIN": 1.5, "MAX": 12.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.25, "MAX": 0.80 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float chevronBand(float coord, float width) {
  float d = abs(fract(coord + 0.5) - 0.5);
  float fw = max(fwidth(coord), 1e-4);
  float core = smoothstep(width + fw * 1.4, 0.0, d);
  float halo = exp(-d / max(width * 2.0, 0.025));
  return core * 1.1 + halo * 0.55;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float kick = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
  float mid = pow(clamp(max(audioMed, uAudioMid), 0.0, 1.0), 2.2);
  float high = pow(clamp(max(audioHigh, uAudioHigh), 0.0, 1.0), 2.2);

  float scroll = (TIME * 0.78539816339 + phase * 6.28318530718) * max(uSpeed, 0.0) * uDirection;
  vec2 fold = vec2(abs(uv.x), abs(uv.y)) * uScale;

  float diagCoord = (fold.x * uSlope + fold.y) * uSpacing - scroll;
  float archStep = floor(fold.y * uSpacing) / uSpacing;
  float archCoord = (fold.x * uSlope + mix(fold.y, archStep, 0.34)) * uSpacing * 0.5 - scroll * 0.5;

  float chevMain = chevronBand(diagCoord, 0.065);
  float chevArch = chevronBand(archCoord, 0.045);

  float railPos = uCenterGap + 0.34;
  float railDist = abs(abs(uv.x) - railPos);
  float railFw = max(fwidth(railDist), 1e-4);
  float sideRail = smoothstep(0.012 + railFw, 0.0, railDist) + 0.35 * exp(-railDist * 32.0);
  float edgeSweep = pow(max(0.0, sin(uv.y * 4.5 - scroll * 2.0)), 6.0) * smoothstep(0.09, 0.0, railDist);

  float safeMask = smoothstep(uCenterGap - 0.025, uCenterGap + 0.065, abs(uv.x));
  float outerFade = smoothstep(1.35, 0.45, length(uv));

  vec3 electricCyan = vec3(0.08, 0.90, 1.00);
  vec3 royalViolet = vec3(0.28, 0.36, 0.98);
  vec3 whiteCore = vec3(0.95, 0.98, 1.00);

  vec3 col = mix(royalViolet, electricCyan, smoothstep(0.2, 1.0, chevMain)) * chevMain * (0.65 + 0.85 * kick);
  col += mix(royalViolet, whiteCore, 0.4 + 0.6 * mid) * chevArch * (0.45 + 0.55 * mid);
  col += mix(electricCyan, whiteCore, edgeSweep) * (sideRail * (0.35 + 0.5 * high) + edgeSweep * (0.65 + 0.8 * kick));
  col *= safeMask * outerFade * (0.7 + 0.65 * uGlow);

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  alpha = mix(1.0, alpha, clamp(uAlphaMode, 0.0, 1.0));
  gl_FragColor = vec4(col, alpha);
}
