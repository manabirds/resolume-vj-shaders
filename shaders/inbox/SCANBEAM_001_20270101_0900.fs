/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ], "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Staggered off-screen slit projectors whip razor-sharp laser planes obliquely through pitch blackness, flashing pin-bright beam spines that trail elongated horizontal atmospheric streaks." }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    vec3 col = vec3(0.0);
    for (int i = 0; i < 16; i++) {
        if (float(i) >= uBeamCount) continue;
        float fi = float(i);
        float angle = uSpread * (fi - uBeamCount * 0.5) + 0.2 * sin(t + fi);
        vec2 dir = vec2(cos(angle), sin(angle));
        
        float d = abs(dot(uv, vec2(-dir.y, dir.x)));
        float beam = pow(max(0.0, 1.0 - d * uSharpness), 4.0);
        
        vec3 beamCol = mix(vec3(0.1, 0.9, 1.0), vec3(0.8, 0.2, 1.0), fract(fi * 0.3));
        col += beam * beamCol * (1.0 + 2.0 * pow(clamp(uAudioLow, 0.0, 1.0), 2.5));
    }
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
