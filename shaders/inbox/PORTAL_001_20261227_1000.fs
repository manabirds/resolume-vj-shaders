/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Concentric polygonal neon frames twist progressively deeper into a centered infinite-mirror aperture floating cleanly inside wide pitch-black margins. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 }, { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float sdPolygon(vec2 p, float r, float sides) {
    float a = atan(p.x, p.y) + 3.14159265;
    float sector = 6.2831853 / sides;
    a = mod(a, sector) - sector * 0.5;
    return length(p) * cos(a) - r;
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.3, 8.0);
    vec3 col = vec3(0.0);
    for (int i = 0; i < 10; i++) {
        float fi = float(i);
        float scale = exp(-fract(fi / 10.0 - t) * 2.0);
        float ang = fi * uTwist + t;
        mat2 rot = mat2(cos(ang), sin(ang), -sin(ang), cos(ang));
        vec2 p = rot * uv * scale;
        float d = abs(sdPolygon(p, 0.4, uSides));
        float line = smoothstep(uFrameWidth, 0.0, d) * scale;
        col += vec3(0.0, 0.7, 1.0) * line;
    }
    col = col / (col + vec3(1.0));
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    col *= (1.0 + audioMod * 2.0);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
