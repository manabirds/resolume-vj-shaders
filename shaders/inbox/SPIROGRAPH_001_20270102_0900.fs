/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested epitrochoid and hypotrochoid looping trajectories orbit an empty pitch-black central medallion while differential gear ratios precess their delicate luminous lobes with gleaming thin-film shifts at every curve intersection.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "centerGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.75 }, { "NAME": "harmonicRatio", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 11.0 }, { "NAME": "audioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
vec3 thinFilmSpectrum(float pathDiff) { return 0.5 + 0.5 * cos(6.2831853 * (pathDiff * vec3(1.0, 1.18, 1.42) + vec3(0.0, 0.15, 0.32))); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float th = atan(uv.y, uv.x);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float bass = clamp(audioBass * audioGain, 0.0, 1.0);
    float med = clamp(audioMed * audioGain, 0.0, 1.0);
    float high = clamp(audioHigh * audioGain, 0.0, 1.0);
    float breath = 1.0 + 0.12 * sin(t) * bass;
    float effectiveGap = max(centerGap, 0.35);
    float safeMask = smoothstep(effectiveGap - 0.05, effectiveGap + 0.05, r);
    float acc = 0.0;
    vec3 col = vec3(0.0);
    for (int i = 0; i < 4; i++) {
        float fi = float(i);
        float phase = t + fi * 1.5707963;
        float R = 0.4 * scale * breath;
        float r_inner = R * (0.3 + 0.1 * sin(phase * 0.5));
        float d = harmonicRatio;
        float angle = th * d + phase + med * 2.0;
        float px = (R - r_inner) * cos(angle) + r_inner * cos((R - r_inner) * angle / r_inner);
        float py = (R - r_inner) * sin(angle) - r_inner * sin((R - r_inner) * angle / r_inner);
        vec2 p = vec2(px, py);
        float dist = abs(length(uv - p) - 0.18);
        float lineThick = 0.003 + 0.002 * high;
        float w = smoothstep(lineThick, 0.0, dist);
        vec3 spec = thinFilmSpectrum(r * 5.0 + phase + float(i) * 0.5);
        col += spec * w * glow;
    }
    col = acesApprox(col);
    col *= safeMask;
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = smoothstep(0.02, 0.08, lum) * safeMask;
    gl_FragColor = vec4(col, alpha);
}
