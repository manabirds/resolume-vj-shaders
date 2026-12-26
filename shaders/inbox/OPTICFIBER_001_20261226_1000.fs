/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial glowing optical fiber strands emanate outward from a clean pitch-black center circular logo safe zone, terminating in pinpoint scintillation sparks.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.8 },
    { "NAME": "uFiberCount", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 64.0 },
    { "NAME": "uTipCurl", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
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
    
    float loopP = mod(TIME * uSpeed * 0.2, 1.0);
    float t = loopP * 6.2831853;
    
    float angleId = floor(theta * uFiberCount / 6.2831853);
    float localTheta = mod(theta, 6.2831853 / uFiberCount) - 3.14159265 / uFiberCount;
    
    vec3 col = vec3(0.0);
    
    float fiberLine = smoothstep(0.02, 0.0, abs(localTheta * r));
    float pulse = sin(r * 10.0 - t * uPulseRate + angleId);
    
    col += vec3(0.0, 0.9, 0.8) * fiberLine * (0.5 + 0.5 * pulse) * uGlow;
    
    // Tip sparkles
    float tipDist = abs(r - 0.55);
    float tipSpark = exp(-tipDist * 30.0) * step(0.7, fract(angleId * 0.38 + t * 0.5));
    col += vec3(0.9, 1.0, 1.0) * tipSpark * 2.0;
    
    // Center safe zone
    float centerMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.05, r);
    col *= centerMask;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    col *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
