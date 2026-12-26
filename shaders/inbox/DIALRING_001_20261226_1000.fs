/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Futuristic concentric glowing HUD chronograph dial rings frame a clean pitch-black center circle logo safe zone with precise tick notches.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.8 },
    { "NAME": "uRingCount", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 36.0, "MIN": 12.0, "MAX": 72.0 },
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
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float loopP = mod(TIME * uSpeed * 0.2 * sign(uDirection + 0.001), 1.0);
    float t = loopP * 6.2831853;
    
    vec3 col = vec3(0.0);
    
    float ringIdx = floor(r * 5.0);
    float ringDist = abs(fract(r * 5.0) - 0.5);
    float tick = step(0.85, abs(sin(theta * uTickDensity + t)));
    
    float hudRing = (1.0 - smoothstep(0.0, 0.04, ringDist)) * tick;
    col += vec3(0.0, 0.9, 1.0) * hudRing * uGlow;
    
    // Center safe zone
    float centerMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.05, r);
    col *= centerMask;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    col *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
