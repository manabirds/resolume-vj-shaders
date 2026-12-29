/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric laser fan overlay", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uEmitterCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uFanSpread", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uBeamDensity", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv.y += 0.5;
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec3 col = vec3(0.0);
    float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    for(int i=0; i<8; i++) {
        if(float(i) * 2.0 >= uEmitterCount) continue;
        float xOffset = (float(i) - uEmitterCount * 0.25) * 0.3;
        vec2 pos = uv - vec2(xOffset, 0.0);
        float r = length(pos);
        float a = atan(pos.y, pos.x);
        float beam = pow(0.5 + 0.5 * cos(a * uBeamDensity + t + float(i)), 20.0);
        beam *= smoothstep(uFanSpread, 0.0, abs(pos.x));
        col += vec3(0.0, 1.0, 0.9) * beam * (1.0 + audioBoost * 2.0);
    }
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
