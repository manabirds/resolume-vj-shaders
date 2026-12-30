/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Futuristic concentric glowing HUD chronograph dial rings frame a clean pitch-black center circle logo safe zone with precision ticks.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uRingCount", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 6.0 }, { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 36.0, "MIN": 12.0, "MAX": 72.0 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed * uDirection, 8.0) / 8.0 * 6.2831853;
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    for(int i = 0; i < 6; i++) {
        float fi = float(i);
        if (fi >= uRingCount) continue;
        float rTarget = uCenterGap + fi * 0.08;
        float ringDist = abs(r - rTarget);
        
        float ticks = step(0.85, abs(sin((theta + t * (mod(fi, 2.0) == 0.0 ? 1.0 : -1.0)) * uTickDensity)));
        float arc = (mod(fi, 2.0) == 0.0) ? 1.0 : ticks;
        
        float intensity = (0.002 / max(ringDist, 0.0005)) * arc;
        vec3 ringCol = mix(vec3(0.8, 0.9, 1.0), vec3(0.0, 0.7, 1.0), fi / 5.0);
        col += ringCol * intensity * uGlow * (1.0 + audio * 0.5);
    }
    
    col *= smoothstep(uCenterGap - 0.02, uCenterGap + 0.02, r);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
