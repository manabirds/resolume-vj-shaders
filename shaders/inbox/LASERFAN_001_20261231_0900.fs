/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Twin banks of stage-deck emitters project crisp symmetrical pyramids of tapered laser shafts skyward through pitch-black air, alternating tightly pinched columns with sweeping splayed fans.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uEmitterCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uFanSpread", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uBeamDensity", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    vec2 p = uv;
    p.y += 0.5; // Anchor at bottom
    float r = length(p);
    float theta = atan(p.x, p.y);
    
    float audioKick = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 8; i++) {
        if (float(i) * 2.0 >= uEmitterCount) break;
        float offset = (float(i) - uEmitterCount * 0.25) * 0.15;
        float fanAngle = theta + offset * uFanSpread + sin(t + float(i)) * 0.1;
        float beam = pow(abs(sin(fanAngle * uBeamDensity)), 40.0) / max(r, 0.05);
        
        vec3 beamCol = mix(vec3(0.0, 1.0, 0.8), vec3(0.2, 0.5, 1.0), float(i) / 8.0);
        col += beamCol * beam * (1.5 + audioKick * 3.0) * exp(-r * 1.5);
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
