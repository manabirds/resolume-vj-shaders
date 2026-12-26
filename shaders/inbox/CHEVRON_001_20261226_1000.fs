/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stacked symmetrical V-shaped geometric chevron laser frames flank a clean pitch-black center logo safe zone with bidirectional energy sweeps.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uSlope", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "uSpacing", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.2, "MAX": 0.8 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#ifdef GL_ES
precision mediump float;
#endif

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float loopP = mod(TIME * uSpeed * 0.25 * sign(uDirection + 0.001), 1.0);
    float t = loopP * 6.2831853;
    
    vec2 folded = vec2(abs(uv.x), uv.y);
    float chevronDist = folded.y - folded.x * uSlope;
    float chevronWave = fract(chevronDist * uSpacing - t);
    
    vec3 col = vec3(0.0);
    float line = smoothstep(0.0, 0.06, abs(chevronWave - 0.5));
    float wire = (1.0 - line) * uGlow;
    
    col += vec3(0.0, 0.85, 1.0) * wire;
    col += vec3(0.5, 0.2, 1.0) * wire * 0.5;
    
    // Center logo gap
    float centerMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.05, abs(uv.y));
    col *= centerMask;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    col *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
