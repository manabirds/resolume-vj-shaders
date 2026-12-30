/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Oversized eccentric chronograph bezels etched with logarithmic vernier graduations rotate with crisp quartz detent jerks around an untouched pitch-black center logo aperture. [Layer3 / Blend: Add or Screen]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.75 },
    { "NAME": "uRingCount", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 6.0 },
    { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 60.0, "MIN": 20.0, "MAX": 120.0 },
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
    uv /= max(uScale, 0.1);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
    float bass = shapeAudio(uAudioLow);
    float high = shapeAudio(uAudioHigh);
    
    // Detent indexing motion
    float dir = sign(uDirection + 0.001);
    float stepTime = floor(t * 4.0) + smoothstep(0.0, 0.3, fract(t * 4.0));
    
    vec3 col = vec3(0.0);
    
    // Constant loop for concentric & eccentric bezel rings
    for (int i = 0; i < 5; i++) {
        if (float(i) >= uRingCount) continue;
        float fi = float(i);
        vec2 centerOffset = vec2(sin(t * 0.5 + fi) * 0.03, cos(t * 0.7 + fi) * 0.02) * (fi + 1.0);
        vec2 p = uv - centerOffset;
        float r = length(p);
        float theta = atan(p.y, p.x);
        
        float baseR = uCenterGap + fi * 0.09 + bass * 0.02;
        float ringDist = abs(r - baseR);
        float ringWidth = 0.003;
        
        // Vernier tick marks
        float rotTheta = theta + (stepTime * 0.08 * (fi % 2.0 == 0.0 ? dir : -dir));
        float ticks = abs(fract(rotTheta * (uTickDensity + fi * 12.0) / 6.2831853) - 0.5);
        float tickMask = smoothstep(0.12, 0.04, ticks) * step(baseR - 0.015, r) * step(r, baseR + 0.015);
        
        // Segmented arc mask
        float arcMask = step(0.35, sin(rotTheta * (2.0 + fi) + t));
        
        float lineIntensity = smoothstep(ringWidth, 0.0, ringDist) * arcMask;
        float tickIntensity = tickMask * (1.0 + high * 1.5);
        
        vec3 ringCol = mix(vec3(0.05, 0.3, 0.9), vec3(0.1, 0.85, 1.0), fi / 4.0);
        if (i == 0) ringCol = vec3(0.9, 0.95, 1.0);
        
        col += (ringCol * lineIntensity + vec3(1.0) * tickIntensity) * (1.0 + bass * 0.5);
        col += ringCol * (uGlow * 0.003 / max(ringDist, 0.001));
    }
    
    // Logo protection circle mask
    col *= smoothstep(uCenterGap - 0.02, uCenterGap + 0.01, length(uv));
    
    // Tone and alpha handling
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    col = col / (1.0 + col);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
