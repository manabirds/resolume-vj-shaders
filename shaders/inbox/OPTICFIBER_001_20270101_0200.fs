/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Fibers of laser light radiate outward, preserving a dark center zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uFiberCount", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 64.0 }, { "NAME": "uTipCurl", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.1, "MAX": 4.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float bass = shapeAudio(audioBass + uAudioLow);
    
    float angleId = floor(theta / (6.2831853 / uFiberCount));
    float strandPhase = fract(sin(angleId * 12.9898) * 43758.5453);
    
    float warpedTheta = theta + uTipCurl * sin(r * 4.0 - t + strandPhase * 6.28);
    float strand = abs(fract(warpedTheta * uFiberCount / 6.2831853 + 0.5) - 0.5);
    
    float pulse = fract(r * uScale - t * uPulseRate + strandPhase);
    float pulseSpark = smoothstep(0.4, 0.0, abs(pulse - 0.5)) * (1.0 + 2.0 * bass);
    
    float fiberIntensity = smoothstep(0.08, 0.0, strand) * (0.5 / (r + 0.1)) * (1.0 + pulseSpark);
    
    vec3 col = vec3(0.0);
    vec3 cCyan = vec3(0.1, 0.8, 1.0);
    vec3 cEmerald = vec3(0.0, 1.0, 0.6);
    vec3 cWhite = vec3(1.0);
    
    col += cCyan * fiberIntensity * (0.5 + 0.5 * strandPhase);
    col += cEmerald * fiberIntensity * pulseSpark;
    col += cWhite * fiberIntensity * smoothstep(0.6, 0.8, pulseSpark);
    
    col *= smoothstep(uCenterGap, uCenterGap + 0.08, r);
    col = col / (1.0 + col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col * uGlow, alpha);
}
