/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A towering vertical column of tilted LED halo rings oscillates in smooth phase-lagged waves while segmented DMX light arcs chase briskly around each rim. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uTiltAmp", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uSegCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 }, { "NAME": "uChaseSpeed", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.1, "MAX": 6.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.785398, 8.0);
    float audioL = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 7; i++) {
        float fi = float(i) - 3.0;
        float yOffset = fi * 0.22 + uTiltAmp * sin(t * 1.5 + fi * 0.5);
        vec2 ringCenter = vec2(0.0, yOffset);
        vec2 p = uv - ringCenter;
        p.y /= (0.3 + 0.1 * cos(t + fi));
        
        float r = length(p);
        float ringDist = abs(r - 0.4 * uScale);
        float rim = smoothstep(0.025, 0.0, ringDist);
        
        float theta = atan(p.y, p.x);
        float segId = floor((theta + 3.14159) / 6.28318 * uSegCount);
        float segHash = fract(sin(segId + fi * 12.9898) * 43758.5453);
        float chase = step(0.6, fract(segHash + t * uChaseSpeed * 0.2));
        
        vec3 ringCol = mix(vec3(0.8, 0.9, 1.0), vec3(0.0, 0.7, 1.0), segHash);
        ringCol *= (1.0 + 1.5 * audioL);
        
        col += ringCol * rim * chase * uGlow * (1.0 / (1.0 + abs(fi) * 0.2));
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
