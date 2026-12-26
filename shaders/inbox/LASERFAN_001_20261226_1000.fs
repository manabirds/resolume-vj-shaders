/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric upward laser beam fans project from bottom-edge emitters, spreading fan-shaped luminous light fluxes into open upper negative space.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uEmitterCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uFanSpread", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uBeamDensity", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5);
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec3 col = vec3(0.0);
    vec2 p = uv;
    p.y += 0.5;
    float highFlash = shapeAudio(uAudioHigh);
    for(int i = 0; i < 4; i++) {
        if(float(i) * 2.0 >= uEmitterCount) continue;
        float emitX = (float(i) + 0.5) * 0.15;
        float swing = sin(t * 0.7 + float(i)) * 0.2 * uFanSpread;
        vec2 emitPos = vec2(emitX, 0.0);
        vec2 dir = normalize(vec2(p.x - emitPos.x - swing, p.y - emitPos.y));
        float ang = atan(dir.x, dir.y);
        float beamPattern = pow(0.5 + 0.5 * cos(ang * uBeamDensity + t * 2.0), 8.0);
        float atten = 1.0 / (1.0 + length(p - emitPos) * 2.0);
        vec3 beamCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.1, 1.0, 0.4), float(i) / 4.0);
        col += beamCol * beamPattern * atten * (1.0 + highFlash * 3.0);
        emitPos.x = -emitX;
        dir = normalize(vec2(p.x - emitPos.x + swing, p.y - emitPos.y));
        ang = atan(dir.x, dir.y);
        beamPattern = pow(0.5 + 0.5 * cos(ang * uBeamDensity - t * 2.0), 8.0);
        atten = 1.0 / (1.0 + length(p - emitPos) * 2.0);
        col += beamCol * beamPattern * atten * (1.0 + highFlash * 3.0);
    }
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
