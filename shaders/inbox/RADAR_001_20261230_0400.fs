/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A polar radar sweep beam rotates across concentric distance rings, illuminating faint target blips. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uSweepFade", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uBlipCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 0.0, "MAX": 8.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float rings = abs(sin(r * uRings * 6.2831853));
    float ringLine = smoothstep(0.05, 0.0, rings);
    float sweepAngle = mod(theta - t, 6.2831853);
    float sweep = exp(-uSweepFade * sweepAngle);
    vec3 col = vec3(0.0, 0.9, 0.6) * ringLine * 0.5 + vec3(0.1, 1.0, 0.8) * sweep;
    const int MAX_BLIPS = 8;
    for (int i = 0; i < MAX_BLIPS; i++) {
        if (float(i) >= uBlipCount) continue;
        float fi = float(i);
        float blipAngle = fi * 0.785398 + 1.0;
        float blipDist = 0.2 + 0.1 * fi;
        vec2 blipPos = vec2(cos(blipAngle), sin(blipAngle)) * blipDist;
        float d = length(uv - blipPos);
        float flash = smoothstep(0.03, 0.0, d) * (1.0 + uAudioHigh * 2.0);
        col += vec3(1.0, 1.0, 1.0) * flash;
    }
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) * smoothstep(0.02, 0.08, luma) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
