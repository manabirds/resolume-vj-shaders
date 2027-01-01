/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uTubeCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uSegLen", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.2, "MAX": 0.6 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ], "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Twin symmetrical walls of slender architectural LED light tubes flank a wide dark center gap while luminous filament waves glide smoothly out of phase down inner and outer tiers." }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed * uDirection, 8.0) * 0.78539816;
    
    vec3 col = vec3(0.0);
    if (abs(uv.x) > uCenterGap) {
        float cellWidth = 2.0 / uTubeCount;
        float tubeId = floor((uv.x + 1.0) / cellWidth);
        float localX = abs(fract((uv.x + 1.0) / cellWidth) - 0.5);
        float tubeMask = smoothstep(0.12, 0.02, localX);
        
        float wave = sin(uv.y * 3.0 + t + tubeId * 0.5);
        float segMask = smoothstep(1.0 - uSegLen, 1.0, wave);
        
        vec3 tubeCol = mix(vec3(0.1, 0.8, 1.0), vec3(0.9, 0.3, 0.9), fract(tubeId * 0.2));
        col += tubeMask * segMask * tubeCol * uGlow * (1.0 + 2.0 * pow(clamp(uAudioLow, 0.0, 1.0), 2.5));
    }
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
