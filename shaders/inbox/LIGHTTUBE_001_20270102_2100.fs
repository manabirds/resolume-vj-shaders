/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "A symmetrical wall of vertical architectural LED light tubes glides upward in sequence, leaving an intentional pitch-black sanctuary through the center of the stage. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.2 }, { "NAME": "uTubeCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uSegLen", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.6 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    if (abs(uv.x) < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float colId = floor((uv.x + 1.0) * uTubeCount * 0.5);
    float localX = fract((uv.x + 1.0) * uTubeCount * 0.5) - 0.5;
    
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float glide = uv.y + t * uDirection * (1.0 + mod(colId, 3.0) * 0.5);
    float seg = sin(glide * 6.28318 / uSegLen);
    
    float tube = smoothstep(uGlow, 0.0, abs(localX)) * smoothstep(0.0, 0.8, seg);
    tube *= (1.0 + 2.0 * audioMod);
    
    vec3 col = mix(vec3(0.6, 0.9, 1.0), vec3(0.2, 0.4, 1.0), fract(colId * 0.12));
    col *= tube;
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
