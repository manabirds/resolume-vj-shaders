/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial glowing optical fiber strands with a pitch-black center logo safe zone and audio-reactive pulses.",
  "CREDIT": "Expert VJ Shader Programmer",
  "CATEGORIES": ["OPTICFIBER", "Overlay", "Audio"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.8 },
    { "NAME": "uFiberCount", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 64.0 },
    { "NAME": "uTipCurl", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float loopProgress = mod(TIME * uSpeed * 0.125, 1.0);
    float t = loopProgress * 6.2831853;
    
    float bass = shapeAudio(uAudioLow);
    float mid = shapeAudio(uAudioMid);
    float high = shapeAudio(uAudioHigh);
    
    // Center Gap Mask
    float centerMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.05, r);
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float angleId = floor((theta + 3.1415926) / (6.2831853 / uFiberCount));
    float localTheta = mod(theta + 3.1415926, 6.2831853 / uFiberCount) - (3.1415926 / uFiberCount);
    
    float fiber = smoothstep(0.02, 0.0, abs(localTheta * r));
    
    float pulse = sin(r * 20.0 - t * uPulseRate * 6.2831853 + bass * 4.0);
    float pulseMask = smoothstep(0.5, 1.0, 0.5 + 0.5 * pulse);
    
    vec3 col = vec3(0.0);
    vec3 fiberCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.2, 1.0, 0.6), fract(angleId * 0.1618));
    fiberCol += vec3(1.0, 1.0, 1.0) * high * 0.8;
    
    col += fiberCol * fiber * (0.5 + 0.5 * pulseMask) * uGlow * (1.0 / (r * 1.5));
    
    // Tips sparkling
    float tipSparkle = step(0.85, fract(r * uScale - t + angleId * 0.3));
    col += vec3(0.9, 1.0, 1.0) * tipSparkle * fiber * (1.0 + mid * 2.0);
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
        alpha *= centerMask;
    }
    
    gl_FragColor = vec4(col * centerMask, alpha);
}
