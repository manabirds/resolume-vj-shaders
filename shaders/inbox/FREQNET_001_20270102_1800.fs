/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An interconnected web of glowing frequency nodes transmits bright light pulses along analytical trajectory links across a dark sphere.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uLinkDist", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.8 }, { "NAME": "uPulseSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProg = mod(TIME * uSpeed * 0.1, 1.0);
    float t = loopProg * 6.2831853;
    
    vec3 col = vec3(0.0);
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    for(int i = 0; i < 8; i++) {
        float fi = float(i);
        vec2 nodePos = vec2(sin(t + fi * 0.8), cos(t * 0.9 + fi * 1.2)) * 0.4;
        float d = length(uv - nodePos);
        float nodeGlow = smoothstep(0.05, 0.005, d) * (1.0 + audioMod);
        col += vec3(0.2, 0.8, 1.0) * nodeGlow * uGlow;
        
        if(i < 7) {
            vec2 nextPos = vec2(sin(t + (fi + 1.0) * 0.8), cos(t * 0.9 + (fi + 1.0) * 1.2)) * 0.4;
            float segDist = length(uv - mix(nodePos, nextPos, 0.5));
            if(segDist < uLinkDist) {
                col += vec3(0.9, 0.2, 1.0) * (0.02 / segDist) * uGlow;
            }
        }
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
