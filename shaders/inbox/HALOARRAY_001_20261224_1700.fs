/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Vertical stack of motorized LED kinetic halo rings", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uTiltAmp", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSegCount", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 48.0 }, { "NAME": "uChaseSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": -3.0, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    
    vec3 col = vec3(0.0);
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    const int NUM_RINGS = 7;
    for(int i = 0; i < NUM_RINGS; i++) {
        float fi = float(i) - 3.0;
        float radius = 0.15 + float(i) * 0.08 * uScale;
        float yOffset = fi * 0.1 + sin(t + fi) * uTiltAmp;
        vec2 ringUV = uv - vec2(0.0, yOffset);
        ringUV.y *= (1.0 + uTiltAmp * cos(t + fi));
        
        float r = length(ringUV);
        float d = abs(r - radius);
        float edge = fwidth(r);
        float ringShape = 1.0 - smoothstep(0.0, edge * 2.5 + 0.008, d);
        
        float theta = atan(ringUV.y, ringUV.x);
        float segId = floor((theta / 6.2831853 + 0.5) * uSegCount + t * uChaseSpeed);
        float segHash = fract(sin(segId * 12.9898 + float(i)) * 43758.5453);
        
        float intensity = ringShape * segHash * (1.0 + audioKick * 1.5);
        vec3 ringColor = mix(vec3(0.0, 0.8, 1.0), vec3(0.9, 0.9, 1.0), float(i) / float(NUM_RINGS));
        col += ringColor * intensity * uGlow * (1.5 - float(i) * 0.1);
    }
    
    float luma = max(col.r, max(col.g, col.b));
    col = (1.0 - exp(-col * 1.3));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
