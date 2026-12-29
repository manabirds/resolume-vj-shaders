/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Pulsar Shockwave Rings and Symmetric Beams for Layer 3/4", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uRingFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 1.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uBeamTightness", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 120.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.28318530718;
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

    float r = length(uv);
    float theta = atan(uv.y, uv.x);

    float ringWave = sin(r * uRingFreq - t * 4.0);
    float rings = pow(max(ringWave, 0.0), 8.0) * (1.0 + audioBoost * 2.0);

    float beamRot = t * 0.5;
    float beam = pow(abs(cos((theta - beamRot) * uBeamCount)), uBeamTightness);

    float core = 0.01 / (r * r + 1e-4) * (1.0 + audioBoost * 3.0);

    vec3 col = vec3(0.0);
    col += vec3(0.0, 0.8, 1.0) * rings;
    col += vec3(0.8, 0.9, 1.0) * beam * (0.5 + rings);
    col += vec3(1.0, 1.0, 1.0) * core;

    col = (1.0 - exp(-col * 1.3));

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }

    gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
