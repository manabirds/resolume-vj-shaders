/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stacked razor-sharp geometric diamond wireframe outlines enclose a pristine black center safe zone while flashing at their acute vertices.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 1.0, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uAspectSkew", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uFlareGain", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * uDirection, 8.0) / 8.0 * 6.2831853;
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float dist = abs(uv.x) + abs(uv.y) * uAspectSkew;
    vec3 col = vec3(0.0);
    
    if (dist >= uCenterGap) {
        float pattern = fract(dist * uScale - t);
        float line = smoothstep(0.04, 0.0, abs(pattern - 0.5));
        
        float flareNode = step(0.95, abs(uv.x) * abs(uv.y) * 20.0);
        vec3 wireCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.2, 0.8), sin(dist * 5.0));
        
        col = wireCol * line * uGlow * (1.0 + 1.5 * audioBoost);
        col += vec3(1.0, 1.0, 1.2) * flareNode * uFlareGain * (1.0 + 2.0 * audioBoost);
    }
    
    col = col / (col + vec3(1.0));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
