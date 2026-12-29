/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric shockwave rings, symmetric rotating beams, and bright star core.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uRingFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 2.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uBeamTightness", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 120.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const float TWO_PI = 6.28318530718;

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    if (theta < 0.0) theta += TWO_PI;

    float loopT = mod(TIME * uSpeed, 8.0) / 8.0;
    float rot = loopT * TWO_PI;

    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

    float sWave = sin(r * uRingFreq - loopT * TWO_PI * 2.0);
    float rings = pow(max(sWave, 0.0), 8.0) * smoothstep(0.5, 0.0, r);

    float beamAngle = (theta - rot) * uBeamCount;
    float beams = pow(abs(cos(beamAngle)), uBeamTightness) * smoothstep(0.6, 0.0, r);

    float core = 0.02 / (r + 0.01) * (0.5 + 0.5 * audioBoost);

    vec3 col = vec3(0.0);
    col += vec3(0.0, 0.7, 1.0) * rings * (1.0 + audioBoost * 2.0);
    col += vec3(0.4, 0.9, 1.0) * beams * 1.5;
    col += vec3(1.0, 1.0, 1.0) * core;

    col = (1.0 - exp(-col * 1.3));

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }

    gl_FragColor = vec4(col, alpha);
}
