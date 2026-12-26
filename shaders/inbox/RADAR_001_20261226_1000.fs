/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A polar radar sweep with concentric range rings and fading target blips rotates continuously across a pure pitch-black display.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uSweepFade", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uBlipCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 0.0, "MAX": 8.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec3 col = vec3(0.0);
    float r = length(uv) * 2.0;
    if(r <= 1.0) {
        float theta = atan(uv.y, uv.x);
        if(theta < 0.0) theta += 6.2831853;
        float ringDist = abs(fract(r * uRings) - 0.5);
        float rings = smoothstep(0.04, 0.01, ringDist);
        float crosshair = step(abs(uv.x), 0.003) + step(abs(uv.y), 0.003);
        float sweepAngle = mod(-t, 6.2831853);
        float angleDiff = mod(theta - sweepAngle, 6.2831853);
        float sweep = exp(-uSweepFade * angleDiff);
        col += vec3(0.0, 0.8, 0.4) * rings * 0.5;
        col += vec3(0.0, 0.6, 0.3) * crosshair * 0.3;
        col += vec3(0.1, 1.0, 0.5) * sweep;
        float highFlash = shapeAudio(uAudioHigh);
        for(int i = 0; i < 8; i++) {
            if(float(i) >= uBlipCount) continue;
            float fi = float(i);
            float blipAngle = fract(sin(fi * 123.4) * 4375.4) * 6.2831853;
            float blipDist = 0.2 + 0.6 * fract(cos(fi * 56.7) * 2134.1);
            vec2 blipPos = vec2(cos(blipAngle), sin(blipAngle)) * blipDist;
            float dBlip = length(uv - blipPos);
            float blipFade = exp(-abs(mod(sweepAngle - blipAngle, 6.2831853)) * 3.0);
            col += vec3(1.0, 1.0, 1.0) * smoothstep(0.03, 0.005, dBlip) * blipFade * (1.0 + highFlash * 3.0);
        }
    }
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
