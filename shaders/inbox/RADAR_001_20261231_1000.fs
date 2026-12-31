/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A razor-sharp rotating radar beam sweeps across faint concentric range rings in deep black space, igniting transient coordinate blips that linger in crisp decaying phosphor trails.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uSweepFade", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uBlipCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 0.0, "MAX": 8.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
precision mediump float;
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * uSpeed;
    float r = length(uv) * 2.0;
    float theta = atan(uv.y, uv.x);
    vec3 col = vec3(0.0);
    if (r <= 1.0) {
        float ringDist = abs(fract(r * uRings) - 0.5);
        float rings = smoothstep(0.45, 0.48, ringDist) * 0.3;
        float sweepAngle = mod(t * 1.5, 6.2831853);
        float angleDiff = mod(theta - sweepAngle, 6.2831853);
        float sweep = exp(-uSweepFade * angleDiff) * smoothstep(1.0, 0.0, r);
        vec3 beamCol = vec3(0.0, 1.0, 0.8);
        col += beamCol * (rings + sweep);
        float audioHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
        for (int i = 0; i < 8; i++) {
            if (float(i) >= uBlipCount) continue;
            float fi = float(i);
            float blipAngle = fi * 0.7853 + sin(t * 0.2 + fi) * 0.5;
            float blipRadius = 0.3 + 0.5 * fract(sin(fi * 45.1) * 43758.5);
            vec2 blipPos = vec2(cos(blipAngle), sin(blipAngle)) * blipRadius;
            float bDist = length(uv - blipPos);
            float bFlash = smoothstep(0.05, 0.0, bDist) * step(angleDiff, 0.3) * (1.0 + audioHigh * 2.0);
            col += vec3(1.0, 1.0, 1.0) * bFlash;
        }
    }
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
