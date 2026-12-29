/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Crisscrossing stage laser beams fired from symmetrical corner and side emitters generate glowing additive intersection points over pitch black.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uSweepAmp", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uBeamWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.05 }, { "NAME": "uEmitterSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec3 col = vec3(0.0);
    float low = shapeAudio(uAudioLow);
    float mid = shapeAudio(uAudioMid);
    for(int i = 0; i < 6; i++) {
        float fi = float(i);
        float ang1 = t * (0.5 + fi * 0.2) + fi * 1.0;
        float ang2 = -t * (0.4 + fi * 0.15) - fi * 0.8;
        vec2 p1 = vec2(sin(ang1), cos(ang1)) * uEmitterSpread;
        vec2 p2 = vec2(cos(ang2), sin(ang2)) * uEmitterSpread;
        vec2 pa = uv - p1, ba = p2 - p1;
        float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
        float d = length(pa - ba * h);
        float beam = smoothstep(uBeamWidth, 0.0, d);
        vec3 beamCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.8, 0.0, 1.0), fi / 6.0);
        col += beamCol * beam * (1.0 + low * 2.0);
    }
    col = (1.0 - exp(-col * 1.3));
    col = acesApprox(col * uGlow);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
